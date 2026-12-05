// <copyright file="EventScheduleRequestHandlerPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.MessageHandler;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.PlugIns.PeriodicTasks;
using MUnique.OpenMU.GameLogic.Views;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handles C1 F5 20 EventScheduleRequest: answers with the schedule of the events of this game server (C2 F5 21).
/// </summary>
[PlugIn]
[Display(Name = "Event Schedule Request Handler", Description = "Sends the schedule of the events (mini games, invasions, ...) to the event timer of the client.")]
[Guid("3E8B6C21-7D4F-4A90-B5E2-9F1C0A6D7E52")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
[BelongsToGroup(ChatCommandGroupHandlerPlugIn.GroupKey)]
internal class EventScheduleRequestHandlerPlugIn : ISubPacketHandlerPlugIn
{
    /// <summary>
    /// The maximum number of events which are sent.
    /// </summary>
    public const int MaximumEventCount = 50;

    /// <inheritdoc/>
    public bool IsEncryptionExpected => false;

    /// <inheritdoc/>
    public byte Key => 0x20;

    /// <inheritdoc/>
    public async ValueTask HandlePacketAsync(Player player, Memory<byte> packet)
    {
        if (player.SelectedCharacter is null)
        {
            return;
        }

        var events = UpcomingEvents.GetSchedule(player.GameContext, DateTime.UtcNow, player.Culture, MaximumEventCount);
        await player.InvokeViewPlugInAsync<IEventScheduleViewPlugIn>(p => p.ShowEventScheduleAsync(events)).ConfigureAwait(false);
    }
}
