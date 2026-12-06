// <copyright file="ActiveInvasionViewPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.RemoteView;

using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Text;
using MUnique.OpenMU.GameLogic.Views;
using MUnique.OpenMU.Network;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Sends C2 F5 25 ActiveInvasions to the remote client.
/// </summary>
/// <remarks>
/// Layout: header (5), count (1), then per invasion 80 bytes: remaining seconds (uint32 LE),
/// 4 reserved bytes, name (40 UTF-8), maps (32 UTF-8, comma-separated).
/// </remarks>
[PlugIn]
[Display(Name = "Active Invasion View", Description = "Sends currently running invasions to the Active Invasion panel of the client.")]
[Guid("D9E4B2A1-6C5F-4D80-B3A7-1E9F0C8D5A26")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
public class ActiveInvasionViewPlugIn : IActiveInvasionViewPlugIn
{
    private const int HeaderLength = 6;
    private const int EntryLength = 80;
    private const int NameOffset = 8;
    private const int NameLength = 40;
    private const int MapsOffset = 48;
    private const int MapsLength = 32;

    private readonly RemotePlayer _player;

    /// <summary>
    /// Initializes a new instance of the <see cref="ActiveInvasionViewPlugIn"/> class.
    /// </summary>
    /// <param name="player">The player.</param>
    public ActiveInvasionViewPlugIn(RemotePlayer player) => this._player = player;

    /// <inheritdoc />
    public async ValueTask ShowActiveInvasionsAsync(IReadOnlyList<ActiveInvasionEntry> invasions)
    {
        var connection = this._player.Connection;
        if (connection is null)
        {
            return;
        }

        var count = Math.Min(invasions.Count, byte.MaxValue);

        int WritePacket()
        {
            var length = HeaderLength + (count * EntryLength);
            var packet = connection.Output.GetSpan(length)[..length];
            packet.Clear();
            packet[0] = 0xC2;
            BinaryPrimitives.WriteUInt16BigEndian(packet[1..], (ushort)length);
            packet[3] = 0xF5;
            packet[4] = 0x25;
            packet[5] = (byte)count;

            for (var i = 0; i < count; i++)
            {
                var entry = invasions[i];
                var span = packet.Slice(HeaderLength + (i * EntryLength), EntryLength);
                BinaryPrimitives.WriteUInt32LittleEndian(span, ToSeconds(entry.Remaining));
                WriteUtf8(span.Slice(NameOffset, NameLength), entry.Name);
                WriteUtf8(span.Slice(MapsOffset, MapsLength), string.Join(", ", entry.MapNames));
            }

            return length;
        }

        await connection.SendAsync(WritePacket).ConfigureAwait(false);
    }

    private static uint ToSeconds(TimeSpan remaining)
        => (uint)Math.Clamp(Math.Ceiling(remaining.TotalSeconds), 0, uint.MaxValue - 1);

    private static void WriteUtf8(Span<byte> target, string text)
    {
        var encoder = Encoding.UTF8.GetEncoder();
        encoder.Convert(text.AsSpan(), target, true, out _, out _, out _);
    }
}
