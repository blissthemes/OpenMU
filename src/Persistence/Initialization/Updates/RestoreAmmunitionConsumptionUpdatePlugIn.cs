// <copyright file="RestoreAmmunitionConsumptionUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.Persistence.Initialization.Items;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Restores stock bow/crossbow <see cref="Stats.AmmunitionConsumptionRate"/> (=1) after the ProMU
/// free-ammo QoL had set it to 0. Rate 0 permanently enabled the Infinity Arrow mana surcharge
/// from equipped arrows even without the Infinity Arrow buff.
/// </summary>
[PlugIn]
[Guid("B8E3F1A2-6C47-4D9E-A5B0-2F1D8C9E7A04")]
public class RestoreAmmunitionConsumptionUpdatePlugIn : UpdatePlugInBase
{
    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override string Name => "Restore ammunition consumption rate";

    /// <inheritdoc />
    public override string Description =>
        "Sets AmmunitionConsumptionRate back to 1 on bows/crossbows (reverts ProMU free bolts/arrows). Infinity Arrow again controls when arrow SkillExtraManaCost applies.";

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 11, 30, 15, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    public override IEnumerable<UpdateDependency> DependsOn =>
        [typeof(PromuGameplayQolUpdatePlugIn).GUID];

    /// <inheritdoc />
    protected override async ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        var bows = gameConfiguration.Items.Where(i => i.Group == (byte)ItemGroups.Bows && !i.IsAmmunition);
        foreach (var bow in bows)
        {
            foreach (var powerUp in bow.BasePowerUpAttributes.Where(p => p.TargetAttribute?.Id == Stats.AmmunitionConsumptionRate.Id))
            {
                powerUp.BaseValue = 1;
            }
        }

        await ValueTask.CompletedTask.ConfigureAwait(false);
    }
}
