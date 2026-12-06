// <copyright file="MapSpotRequestHandlerPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.MessageHandler;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.Views;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handles C1 F5 22 MapSpotRequest: answers with the numbered spawn spots of the current map (C2 F5 23).
/// </summary>
[PlugIn]
[Display(Name = "Map Spot Request Handler", Description = "Sends the spawn areas marked as Spot to the TAB mini-map of the client.")]
[Guid("A1D84F5E-6B2C-4E91-9A70-3C5D8E1F2047")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
[BelongsToGroup(ChatCommandGroupHandlerPlugIn.GroupKey)]
internal class MapSpotRequestHandlerPlugIn : ISubPacketHandlerPlugIn
{
    /// <summary>
    /// The maximum number of spots which are sent for one map.
    /// </summary>
    public const int MaximumSpotCount = 32;

    /// <inheritdoc/>
    public bool IsEncryptionExpected => false;

    /// <inheritdoc/>
    public byte Key => 0x22;

    /// <inheritdoc/>
    public async ValueTask HandlePacketAsync(Player player, Memory<byte> packet)
    {
        if (player.SelectedCharacter is null || player.CurrentMap?.Definition is not { } map)
        {
            return;
        }

        var spots = map.MonsterSpawns
            .Where(spawn => spawn.Spot)
            .OrderBy(spawn => spawn.SpotNumber)
            .ThenBy(spawn => spawn.X1)
            .ThenBy(spawn => spawn.Y1)
            .Take(MaximumSpotCount)
            .Select(ToEntry)
            .ToList();

        await player.InvokeViewPlugInAsync<IMapSpotViewPlugIn>(p => p.ShowMapSpotsAsync(spots)).ConfigureAwait(false);
    }

    private static MapSpotEntry ToEntry(MonsterSpawnArea spawn)
    {
        var x = (byte)((spawn.X1 + spawn.X2) / 2);
        var y = (byte)((spawn.Y1 + spawn.Y2) / 2);
        return new MapSpotEntry(spawn.SpotNumber, x, y);
    }
}
