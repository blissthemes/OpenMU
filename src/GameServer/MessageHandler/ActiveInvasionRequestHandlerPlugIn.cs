// <copyright file="ActiveInvasionRequestHandlerPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.MessageHandler;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.PlugIns.InvasionEvents;
using MUnique.OpenMU.GameLogic.Views;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handles C1 F5 24 ActiveInvasionRequest: answers with running invasions (C2 F5 25).
/// </summary>
[PlugIn]
[Display(Name = "Active Invasion Request Handler", Description = "Sends currently running invasions (name, maps, remaining time) to the Active Invasion client panel.")]
[Guid("8F2A1C5D-4E7B-4A91-9C6E-2D0B5F8A3E17")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
[BelongsToGroup(ChatCommandGroupHandlerPlugIn.GroupKey)]
internal class ActiveInvasionRequestHandlerPlugIn : ISubPacketHandlerPlugIn
{
    /// <summary>
    /// The maximum number of invasions which are sent.
    /// </summary>
    public const int MaximumInvasionCount = 20;

    /// <inheritdoc/>
    public bool IsEncryptionExpected => false;

    /// <inheritdoc/>
    public byte Key => 0x24;

    /// <inheritdoc/>
    public async ValueTask HandlePacketAsync(Player player, Memory<byte> packet)
    {
        if (player.SelectedCharacter is null)
        {
            return;
        }

        var invasions = ActiveInvasions.Get(player.GameContext, player.Culture, MaximumInvasionCount);
        await player.InvokeViewPlugInAsync<IActiveInvasionViewPlugIn>(p => p.ShowActiveInvasionsAsync(invasions)).ConfigureAwait(false);
    }
}
