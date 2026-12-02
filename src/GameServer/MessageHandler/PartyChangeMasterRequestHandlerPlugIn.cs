// <copyright file="PartyChangeMasterRequestHandlerPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.MessageHandler;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handles C1 F5 0x10 from the party leader: transfer master to another member by party-list index.
/// </summary>
[PlugIn]
[Display(Name = "Party Change Master Request Handler", Description = "Lets the party leader hand leadership to another member.")]
[Guid("B7E2C9A4-1D5F-4E8B-9A3C-6F0D2E8B4C71")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
[BelongsToGroup(ChatCommandGroupHandlerPlugIn.GroupKey)]
internal class PartyChangeMasterRequestHandlerPlugIn : ISubPacketHandlerPlugIn
{
    /// <inheritdoc/>
    public bool IsEncryptionExpected => false;

    /// <inheritdoc/>
    public byte Key => 0x10;

    /// <inheritdoc/>
    public async ValueTask HandlePacketAsync(Player player, Memory<byte> packet)
    {
        if (packet.Length < 5)
        {
            return;
        }

        var party = player.Party;
        if (party is null || !Equals(party.PartyMaster, player))
        {
            return;
        }

        var index = packet.Span[4];
        if (index <= 0 || index >= party.PartyList.Count)
        {
            return;
        }

        var candidate = party.PartyList[index];
        if (candidate is not Player target || !target.IsConnected)
        {
            return;
        }

        await party.ChangeMasterAsync(target).ConfigureAwait(false);
    }
}
