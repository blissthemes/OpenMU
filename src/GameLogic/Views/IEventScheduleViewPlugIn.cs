// <copyright file="IEventScheduleViewPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Views;

/// <summary>
/// One scheduled event of the game server, as the player sees it in the event timer.
/// </summary>
/// <param name="Name">The localized name of the event.</param>
/// <param name="StartsIn">The time until the next start; <see langword="null"/>, if there is none.</param>
/// <param name="IsRunning">Whether a run is in progress right now.</param>
public readonly record struct EventScheduleEntry(string Name, TimeSpan? StartsIn, bool IsRunning);

/// <summary>
/// Shows the schedule of the events (mini games, invasions, ...) of the game server.
/// </summary>
public interface IEventScheduleViewPlugIn : IViewPlugIn
{
    /// <summary>
    /// Sends the event schedule to the client.
    /// </summary>
    /// <param name="events">The events, in the order in which they are shown.</param>
    ValueTask ShowEventScheduleAsync(IReadOnlyList<EventScheduleEntry> events);
}
