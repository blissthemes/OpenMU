// <copyright file="IActiveInvasionViewPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Views;

/// <summary>
/// One currently running invasion for the Active Invasion client panel.
/// </summary>
/// <param name="Name">Localized invasion name.</param>
/// <param name="Remaining">Time until the run ends.</param>
/// <param name="MapNames">Announced / active map names (may be empty).</param>
public readonly record struct ActiveInvasionEntry(string Name, TimeSpan Remaining, IReadOnlyList<string> MapNames);

/// <summary>
/// Sends the list of active invasions to the client.
/// </summary>
public interface IActiveInvasionViewPlugIn : IViewPlugIn
{
    /// <summary>
    /// Shows the active invasions on the player's client.
    /// </summary>
    /// <param name="invasions">The invasions which are running right now.</param>
    ValueTask ShowActiveInvasionsAsync(IReadOnlyList<ActiveInvasionEntry> invasions);
}
