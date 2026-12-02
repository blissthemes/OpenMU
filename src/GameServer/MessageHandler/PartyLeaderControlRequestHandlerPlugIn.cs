// <copyright file="PartyLeaderControlRequestHandlerPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.MessageHandler;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.Views;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handles C1 F5 0E from the party leader and relays C1 F5 0F to other party members.
/// Consent is enforced only on each member's client.
/// </summary>
[PlugIn]
[Display(Name = "Party Leader Control Request Handler", Description = "Relays party-leader Follow/Helper toggles to party members.")]
[Guid("A1D4E8F2-3B6C-4D9A-8E5F-7C2B1A0D9E33")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
[BelongsToGroup(ChatCommandGroupHandlerPlugIn.GroupKey)]
internal class PartyLeaderControlRequestHandlerPlugIn : ISubPacketHandlerPlugIn
{
    /// <summary>Follow toggle.</summary>
    public const byte ActionFollow = 1;

    /// <summary>MUHelper toggle.</summary>
    public const byte ActionHelper = 2;

    /// <inheritdoc/>
    public bool IsEncryptionExpected => false;

    /// <inheritdoc/>
    public byte Key => 0x0E;

    /// <inheritdoc/>
    public async ValueTask HandlePacketAsync(Player player, Memory<byte> packet)
    {
        if (packet.Length < 5)
        {
            return;
        }

        var action = packet.Span[4];
        if (action is not (ActionFollow or ActionHelper))
        {
            return;
        }

        var party = player.Party;
        if (party is null || !Equals(party.PartyMaster, player))
        {
            return;
        }

        foreach (var member in party.PartyList)
        {
            if (Equals(member, player) || member is not Player target || !target.IsConnected)
            {
                continue;
            }

            await target.InvokeViewPlugInAsync<IPartyLeaderControlViewPlugIn>(
                p => p.NotifyPartyLeaderControlAsync(action)).ConfigureAwait(false);
        }
    }
}
