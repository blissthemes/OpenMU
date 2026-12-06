// <copyright file="ActiveInvasions.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.InvasionEvents;

using System.Globalization;
using MUnique.OpenMU.GameLogic.PlugIns.PeriodicTasks;
using MUnique.OpenMU.GameLogic.Views;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Collects currently running invasions for the Active Invasion client panel.
/// </summary>
public static class ActiveInvasions
{
    /// <summary>
    /// Gets the active invasions of a game server.
    /// </summary>
    /// <param name="gameContext">The game context.</param>
    /// <param name="culture">The culture for localized names.</param>
    /// <param name="maximumCount">The maximum number of entries.</param>
    /// <returns>Running invasions, soonest to end first.</returns>
    public static IReadOnlyList<ActiveInvasionEntry> Get(IGameContext gameContext, CultureInfo culture, int maximumCount)
    {
        return gameContext.PlugInManager.GetActivePlugInsOf<IPeriodicTaskPlugIn>()
            .OfType<IActiveInvasionInfoPlugIn>()
            .Select(plugIn =>
            {
                if (!plugIn.TryGetActiveInvasion(gameContext, out var remaining, out var mapIds))
                {
                    return ((ActiveInvasionEntry?)null);
                }

                var name = UpcomingEvents.GetName(plugIn.GetType(), culture);
                var mapNames = ResolveMapNames(gameContext, mapIds, culture);
                return (ActiveInvasionEntry?)new ActiveInvasionEntry(name, remaining, mapNames);
            })
            .Where(e => e is not null)
            .Select(e => e!.Value)
            .OrderBy(e => e.Remaining)
            .Take(maximumCount)
            .ToList();
    }

    private static IReadOnlyList<string> ResolveMapNames(IGameContext gameContext, IReadOnlyList<ushort> mapIds, CultureInfo culture)
    {
        if (mapIds.Count == 0)
        {
            return Array.Empty<string>();
        }

        var names = new List<string>(mapIds.Count);
        foreach (var mapId in mapIds.Distinct())
        {
            var map = gameContext.Configuration.Maps.FirstOrDefault(m => m.Number == mapId);
            if (map is null)
            {
                names.Add(mapId.ToString(culture));
                continue;
            }

            var name = map.Name.GetTranslation(culture) ?? map.Name.ToString() ?? mapId.ToString(culture);
            names.Add(name);
        }

        return names;
    }
}
