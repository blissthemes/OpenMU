// <copyright file="EventScheduleViewPlugIn.cs" company="MUnique">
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
/// Sends C2 F5 21 EventSchedule to the remote client.
/// </summary>
/// <remarks>
/// Layout: header (5), count (1), then per event 72 bytes: the seconds until the next start
/// (uint32, little endian; <see cref="uint.MaxValue"/> if there is none), flags (1; bit 0 = running),
/// 3 reserved bytes and the name (64 bytes, UTF-8, zero padded).
/// </remarks>
[PlugIn]
[Display(Name = "Event Schedule View", Description = "Sends the schedule of the events to the event timer of the client.")]
[Guid("C4A17E93-2B6D-4F18-8E0C-5D3B9A7F1E64")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
public class EventScheduleViewPlugIn : IEventScheduleViewPlugIn
{
    private const int HeaderLength = 6;
    private const int EntryLength = 72;
    private const int NameOffset = 8;
    private const int NameLength = 64;
    private const byte RunningFlag = 0x01;

    private readonly RemotePlayer _player;

    /// <summary>
    /// Initializes a new instance of the <see cref="EventScheduleViewPlugIn"/> class.
    /// </summary>
    /// <param name="player">The player.</param>
    public EventScheduleViewPlugIn(RemotePlayer player) => this._player = player;

    /// <inheritdoc />
    public async ValueTask ShowEventScheduleAsync(IReadOnlyList<EventScheduleEntry> events)
    {
        var connection = this._player.Connection;
        if (connection is null)
        {
            return;
        }

        var count = Math.Min(events.Count, byte.MaxValue);

        int WritePacket()
        {
            var length = HeaderLength + (count * EntryLength);
            var packet = connection.Output.GetSpan(length)[..length];
            packet.Clear();
            packet[0] = 0xC2;
            BinaryPrimitives.WriteUInt16BigEndian(packet[1..], (ushort)length);
            packet[3] = 0xF5;
            packet[4] = 0x21;
            packet[5] = (byte)count;

            for (var i = 0; i < count; i++)
            {
                var entry = events[i];
                var span = packet.Slice(HeaderLength + (i * EntryLength), EntryLength);
                BinaryPrimitives.WriteUInt32LittleEndian(span, ToSeconds(entry.StartsIn));
                span[4] = entry.IsRunning ? RunningFlag : (byte)0;
                WriteName(span.Slice(NameOffset, NameLength), entry.Name);
            }

            return length;
        }

        await connection.SendAsync(WritePacket).ConfigureAwait(false);
    }

    private static uint ToSeconds(TimeSpan? startsIn)
    {
        if (startsIn is not { } value)
        {
            return uint.MaxValue;
        }

        return (uint)Math.Clamp(Math.Ceiling(value.TotalSeconds), 0, uint.MaxValue - 1);
    }

    private static void WriteName(Span<byte> target, string name)
    {
        // Cut at a character boundary, so that a long localized name doesn't end in half a character.
        var encoder = Encoding.UTF8.GetEncoder();
        encoder.Convert(name.AsSpan(), target, true, out _, out _, out _);
    }
}
