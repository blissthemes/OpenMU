// <copyright file="PartyLeaderControlViewPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.RemoteView;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.Views;
using MUnique.OpenMU.Network;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Sends C1 F5 0F PartyLeaderControlNotify to the remote client.
/// </summary>
[PlugIn]
[Display(Name = "Party Leader Control View", Description = "Notifies a party member of a leader Follow/Helper toggle.")]
[Guid("6C2A9E1B-4F8D-4A71-9C3E-2B7D5A1E8F04")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
public class PartyLeaderControlViewPlugIn : IPartyLeaderControlViewPlugIn
{
    private readonly RemotePlayer _player;

    /// <summary>
    /// Initializes a new instance of the <see cref="PartyLeaderControlViewPlugIn"/> class.
    /// </summary>
    /// <param name="player">The player.</param>
    public PartyLeaderControlViewPlugIn(RemotePlayer player) => this._player = player;

    /// <inheritdoc />
    public async ValueTask NotifyPartyLeaderControlAsync(byte action)
    {
        var connection = this._player.Connection;
        if (connection is null)
        {
            return;
        }

        int WritePacket()
        {
            const int length = 5;
            var packet = connection.Output.GetSpan(length)[..length];
            packet[0] = 0xC1;
            packet[1] = length;
            packet[2] = 0xF5;
            packet[3] = 0x0F;
            packet[4] = action;
            return length;
        }

        await connection.SendAsync(WritePacket).ConfigureAwait(false);
    }
}
