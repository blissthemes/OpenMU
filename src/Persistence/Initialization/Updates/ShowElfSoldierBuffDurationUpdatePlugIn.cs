// <copyright file="ShowElfSoldierBuffDurationUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.Skills;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// ProMU: enables <see cref="MagicEffectDefinition.SendDuration"/> for the Shadow Phantom (Elf Soldier) buff
/// so the client tooltip can show the remaining time.
/// </summary>
/// <remarks>
/// Original GMO clients hide the time for this NPC buff. ProMU shows it (60 minutes, counting down).
/// New databases get the flag from <c>NpcInitialization</c>; this update brings existing databases in line.
/// </remarks>
[PlugIn]
[Display(Name = PlugInName, Description = PlugInDescription)]
[Guid("B7E4A91C-2F6D-4C8E-9A15-3D0F8B6E4C21")]
public class ShowElfSoldierBuffDurationUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "Show Elf Soldier Buff Duration";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "Enables sending the remaining duration of the Shadow Phantom Soldier buff to the client so the tooltip can show time left.";

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 12, 7, 0, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    public override IEnumerable<UpdateDependency> DependsOn => [new UpdateDependency(typeof(AddElfSoldierBuffPlugIn).GUID)];

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        foreach (var effect in gameConfiguration.MagicEffects.Where(e => e.Number == (short)MagicEffectNumber.ElfSoldierBuff))
        {
            effect.SendDuration = true;
        }

        return ValueTask.CompletedTask;
    }
}
