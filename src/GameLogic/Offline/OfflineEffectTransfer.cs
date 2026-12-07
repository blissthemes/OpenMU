// <copyright file="OfflineEffectTransfer.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Offline;

using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.DataModel.Configuration;

/// <summary>
/// Copies active temporary magic effects from a real player onto an offline player so
/// <c>/offlevel</c> does not wipe buffs (and other timed effects) when the client disconnects.
/// </summary>
internal static class OfflineEffectTransfer
{
    /// <summary>
    /// Same cutoff as <see cref="MagicEffectsList"/>: effects at or above this id are server-internal
    /// (e.g. GM invisibility helpers) and must not be transferred.
    /// </summary>
    private const short InvisibleEffectStartIndex = 200;

    /// <summary>
    /// Captures active effects with their remaining time and current power-up values.
    /// Must run before the real player disconnect clears <see cref="Player.MagicEffectList"/>.
    /// </summary>
    /// <param name="player">The real player about to go offline.</param>
    /// <returns>Serializable snapshots safe after the source effects are disposed.</returns>
    public static IReadOnlyList<EffectSnapshot> Capture(Player player)
    {
        var snapshots = new List<EffectSnapshot>();
        foreach (var effect in player.MagicEffectList.GetActiveEffectsSnapshot())
        {
            if (effect.Id >= InvisibleEffectStartIndex)
            {
                continue;
            }

            var timeLeft = effect.TimeLeft;
            if (timeLeft <= TimeSpan.Zero || effect.Definition is null)
            {
                continue;
            }

            var powerUps = effect.PowerUpElements
                .Select(e => new PowerUpSnapshot(e.Target, e.Element.Value, e.Element.AggregateType))
                .ToArray();

            snapshots.Add(new EffectSnapshot(effect.Definition, timeLeft, powerUps));
        }

        return snapshots;
    }

    /// <summary>
    /// Re-applies captured effects onto the offline player with the remaining durations.
    /// </summary>
    /// <param name="player">The offline (or reclaim) player.</param>
    /// <param name="effects">Snapshots from <see cref="Capture"/>.</param>
    public static async ValueTask RestoreAsync(Player player, IReadOnlyList<EffectSnapshot> effects)
    {
        foreach (var snapshot in effects)
        {
            if (snapshot.TimeLeft <= TimeSpan.Zero)
            {
                continue;
            }

            var elements = snapshot.PowerUps
                .Select(p => new MagicEffect.ElementWithTarget(new SimpleElement(p.Value, p.AggregateType), p.Target))
                .ToArray();

            var magicEffect = new MagicEffect(snapshot.TimeLeft, snapshot.Definition, elements);
            await player.MagicEffectList.AddEffectAsync(magicEffect).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// A transferable magic effect: definition, remaining duration, and frozen power-up values.
    /// </summary>
    /// <param name="Definition">The effect definition.</param>
    /// <param name="TimeLeft">Time left when captured.</param>
    /// <param name="PowerUps">Power-up values at capture time (not live attribute links).</param>
    public sealed record EffectSnapshot(
        MagicEffectDefinition Definition,
        TimeSpan TimeLeft,
        IReadOnlyList<PowerUpSnapshot> PowerUps);

    /// <summary>
    /// One power-up value of an effect.
    /// </summary>
    /// <param name="Target">Target attribute.</param>
    /// <param name="Value">Value at capture time.</param>
    /// <param name="AggregateType">How the value aggregates.</param>
    public sealed record PowerUpSnapshot(AttributeDefinition Target, float Value, AggregateType AggregateType);
}
