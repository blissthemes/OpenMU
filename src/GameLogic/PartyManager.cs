// <copyright file="PartyManager.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic;

using System.Collections.Concurrent;
using System.Threading;
using MUnique.OpenMU.GameLogic.Views.Party;

/// <summary>
/// Manages party creation and tracks character-to-party membership for member reconnection.
/// </summary>
public sealed class PartyManager : IPartyManager
{
    private readonly ConcurrentDictionary<string, Party> _partyByCharacterName = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<Guid, CancellationTokenSource> _offlineSlotExpiryByCharacterId = new();
    private readonly ILogger<Party> _partyLogger;
    private readonly byte _maxPartySize;

    /// <summary>
    /// Initializes a new instance of the <see cref="PartyManager"/> class.
    /// </summary>
    /// <param name="maxPartySize">The maximum number of members per party.</param>
    /// <param name="partyLogger">The logger for party instances.</param>
    public PartyManager(byte maxPartySize, ILogger<Party> partyLogger)
    {
        this._maxPartySize = maxPartySize;
        this._partyLogger = partyLogger;
    }

    /// <inheritdoc />
    public Party CreateParty() => new(this, this._maxPartySize, this._partyLogger);

    /// <inheritdoc />
    public async ValueTask OnMemberReconnectedAsync(IPartyMember member)
    {
        var characterId = (member as Player)?.SelectedCharacter?.Id;
        Party? party = null;
        IPartyMember? snapshot = null;

        // Find the offline snapshot that was created when the member disconnected.
        if (this._partyByCharacterName.TryGetValue(member.Name, out var partyByName))
        {
            party = partyByName;
            snapshot = party.PartyList.FirstOrDefault(m => m.Name == member.Name && !m.IsConnected && IsSameCharacter(m, characterId));
        }

        // The character may have been renamed while it was offline (e.g. by the admin panel):
        // then the snapshot still carries the old name, so look for it by the character id.
        if (snapshot is null && characterId is { } id && id != Guid.Empty)
        {
            foreach (var candidate in this._partyByCharacterName.Values.Distinct())
            {
                snapshot = candidate.PartyList.FirstOrDefault(m => !m.IsConnected && m is OfflinePartyMember offline && offline.CharacterId == id);
                if (snapshot is not null)
                {
                    party = candidate;
                    break;
                }
            }
        }

        if (party is null || snapshot is null)
        {
            // Already replaced (e.g., duplicate reconnect event) or no party - nothing to do.
            return;
        }

        if (snapshot is OfflinePartyMember offlineSnapshot)
        {
            this.CancelOfflineSlotExpiry(offlineSnapshot);
        }

        // After /offlevel stop, reclaim hands leadership to the next online member.
        var transferMaster = snapshot is OfflinePartyMember { TransferMasterOnReclaim: true };

        await party.ReplaceMemberAsync(snapshot, member).ConfigureAwait(false);

        if (transferMaster)
        {
            var nextLeader = party.PartyList.FirstOrDefault(m => !ReferenceEquals(m, member) && m.IsConnected);
            if (nextLeader is not null)
            {
                await party.ChangeMasterAsync(nextLeader).ConfigureAwait(false);
            }
        }

        // Send the full party state to the rejoined player since they missed updates while offline.
        await member.InvokeViewPlugInAsync<IUpdatePartyListPlugIn>(p => p.UpdatePartyListAsync()).ConfigureAwait(false);
        await member.InvokeViewPlugInAsync<IPartyHealthViewPlugIn>(p => p.UpdatePartyHealthAsync()).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public void ScheduleOfflineSlotExpiry(OfflinePartyMember snapshot, TimeSpan gracePeriod)
    {
        if (snapshot.CharacterId == Guid.Empty || gracePeriod <= TimeSpan.Zero)
        {
            return;
        }

        var cts = new CancellationTokenSource();
        if (!this._offlineSlotExpiryByCharacterId.TryAdd(snapshot.CharacterId, cts))
        {
            if (this._offlineSlotExpiryByCharacterId.TryRemove(snapshot.CharacterId, out var previous))
            {
                previous.Cancel();
                previous.Dispose();
            }

            if (!this._offlineSlotExpiryByCharacterId.TryAdd(snapshot.CharacterId, cts))
            {
                cts.Dispose();
                return;
            }
        }

        _ = this.ExpireOfflineSlotAfterDelayAsync(snapshot, gracePeriod, cts);
    }

    /// <inheritdoc />
    void IPartyManager.TrackMembership(string characterName, Party party)
        => this._partyByCharacterName[characterName] = party;

    /// <inheritdoc />
    void IPartyManager.UntrackMembership(string characterName)
        => this._partyByCharacterName.TryRemove(characterName, out _);

    private void CancelOfflineSlotExpiry(OfflinePartyMember snapshot)
    {
        if (snapshot.CharacterId == Guid.Empty)
        {
            return;
        }

        if (this._offlineSlotExpiryByCharacterId.TryRemove(snapshot.CharacterId, out var cts))
        {
            cts.Cancel();
            cts.Dispose();
        }
    }

    private async Task ExpireOfflineSlotAfterDelayAsync(OfflinePartyMember snapshot, TimeSpan gracePeriod, CancellationTokenSource cts)
    {
        try
        {
            await Task.Delay(gracePeriod, cts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        finally
        {
            if (this._offlineSlotExpiryByCharacterId.TryRemove(snapshot.CharacterId, out var removed) && !ReferenceEquals(removed, cts))
            {
                // A newer timer replaced this one.
                removed.Dispose();
            }

            cts.Dispose();
        }

        if (cts.IsCancellationRequested || snapshot.Party is not { } party)
        {
            return;
        }

        // Still the reserved offline slot → player never entered that character in time.
        if (!party.PartyList.Contains(snapshot))
        {
            return;
        }

        this._partyLogger.LogInformation(
            "Removing offline party slot for {Name} after {Seconds}s without character enter.",
            snapshot.Name,
            gracePeriod.TotalSeconds);
        await party.KickMySelfAsync(snapshot).ConfigureAwait(false);
    }

    /// <summary>
    /// A snapshot with a known character id only belongs to that character, so another character
    /// which got the old name later does not take the reserved slot.
    /// </summary>
    private static bool IsSameCharacter(IPartyMember member, Guid? characterId)
        => member is not OfflinePartyMember offline
           || characterId is null
           || offline.CharacterId == Guid.Empty
           || offline.CharacterId == characterId;
}