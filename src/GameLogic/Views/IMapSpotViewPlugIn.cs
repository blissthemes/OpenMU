// <copyright file="IMapSpotViewPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Views;

/// <summary>
/// One numbered spawn spot shown on the player TAB mini-map.
/// </summary>
/// <param name="Number">The spot number drawn next to the marker.</param>
/// <param name="X">Map tile X (center of the spawn area).</param>
/// <param name="Y">Map tile Y (center of the spawn area).</param>
public readonly record struct MapSpotEntry(byte Number, byte X, byte Y);

/// <summary>
/// Shows the flagged spawn spots of the player's current map on the TAB mini-map.
/// </summary>
public interface IMapSpotViewPlugIn : IViewPlugIn
{
    /// <summary>
    /// Sends the numbered spots of the current map to the client.
    /// </summary>
    /// <param name="spots">The spots (<see cref="MonsterSpawnArea.Spot"/> = <c>true</c>).</param>
    ValueTask ShowMapSpotsAsync(IReadOnlyList<MapSpotEntry> spots);
}
