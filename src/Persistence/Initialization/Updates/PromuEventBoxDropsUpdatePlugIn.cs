// <copyright file="PromuEventBoxDropsUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Items;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Applies ProMU event-box open tables, monster drop bands, and White Wizard invasion drop changes
/// to existing Season 6 databases (idempotent ensure-final-state).
/// </summary>
[PlugIn]
[Display(Name = PlugInName, Description = PlugInDescription)]
[Guid("B7E2A91C-4F3D-4A8E-9C1B-6D5E8F0A2B4C")]
public class PromuEventBoxDropsUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "ProMU Event Box Drops";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "Sets Box of Luck / Heart / Silver / Gold / Heaven / Star of Sacred Birth open tables (Excellent without Luck), adds 0.3% monster drop bands on all maps, and reworks White Wizard invasion drops (ring on boss; ogre 80% pool).";

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override int Version => 8;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 12, 04, 14, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    public override DateTime UpdatedAt => new(2026, 12, 05, 20, 40, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        PromuEventBoxDrops.ApplyBoxOpenTables(context, gameConfiguration);
        PromuEventBoxDrops.ApplyMonsterMapDropGroups(context, gameConfiguration, registerAsDefaults: false);
        PromuEventBoxDrops.ApplyWhiteWizardInvasionDrops(context, gameConfiguration);
        return ValueTask.CompletedTask;
    }
}
