// <copyright file="MapSpotViewPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.RemoteView;

using System.Buffers.Binary;
using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.Views;
using MUnique.OpenMU.Network;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Sends C2 F5 23 MapSpots to the remote client.
/// </summary>
/// <remarks>
/// Layout: header (5), count (1), then per spot 3 bytes: SpotNumber, X, Y.
/// </remarks>
[PlugIn]
[Display(Name = "Map Spot View", Description = "Sends the numbered spawn spots of the current map to the TAB mini-map.")]
[Guid("B7E29C4A-1F83-4D56-A0C2-8E6F5B9D3140")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
public class MapSpotViewPlugIn : IMapSpotViewPlugIn
{
    private const int HeaderLength = 6;
    private const int EntryLength = 3;

    private readonly RemotePlayer _player;

    /// <summary>
    /// Initializes a new instance of the <see cref="MapSpotViewPlugIn"/> class.
    /// </summary>
    /// <param name="player">The player.</param>
    public MapSpotViewPlugIn(RemotePlayer player) => this._player = player;

    /// <inheritdoc />
    public async ValueTask ShowMapSpotsAsync(IReadOnlyList<MapSpotEntry> spots)
    {
        var connection = this._player.Connection;
        if (connection is null)
        {
            return;
        }

        var count = Math.Min(spots.Count, byte.MaxValue);

        int WritePacket()
        {
            var length = HeaderLength + (count * EntryLength);
            var packet = connection.Output.GetSpan(length)[..length];
            packet.Clear();
            packet[0] = 0xC2;
            BinaryPrimitives.WriteUInt16BigEndian(packet[1..], (ushort)length);
            packet[3] = 0xF5;
            packet[4] = 0x23;
            packet[5] = (byte)count;

            for (var i = 0; i < count; i++)
            {
                var entry = spots[i];
                var span = packet.Slice(HeaderLength + (i * EntryLength), EntryLength);
                span[0] = entry.Number;
                span[1] = entry.X;
                span[2] = entry.Y;
            }

            return length;
        }

        await connection.SendAsync(WritePacket).ConfigureAwait(false);
    }
}
