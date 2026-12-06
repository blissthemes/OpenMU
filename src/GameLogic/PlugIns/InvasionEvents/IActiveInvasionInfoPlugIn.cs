// <copyright file="IActiveInvasionInfoPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.InvasionEvents;

/// <summary>
/// Optional surface for invasion plugins that can report a currently running run
/// (remaining time + announced maps) to the Active Invasion client panel.
/// </summary>
public interface IActiveInvasionInfoPlugIn
{
    /// <summary>
    /// Tries to describe the active invasion on the given game server context.
    /// </summary>
    /// <param name="gameContext">The game context.</param>
    /// <param name="remaining">Time until the current run ends.</param>
    /// <param name="announcedMapIds">Maps named in the invasion broadcast / featured spawn.</param>
    /// <returns><c>true</c> when a run is in progress on this context.</returns>
    bool TryGetActiveInvasion(IGameContext gameContext, out TimeSpan remaining, out IReadOnlyList<ushort> announcedMapIds);
}
