// <copyright file="PromuEventBoxDrops.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Items;

using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.Persistence.Initialization.Items;

/// <summary>
/// ProMU event-box contents and monster drop bands (owner-approved table).
/// Shared by Season 6 initialization and the mandatory configuration update plug-in.
/// </summary>
internal static class PromuEventBoxDrops
{
    internal const string BoxOfLuckContentsDescription = "ProMU Box of Luck contents";
    internal const string HeartOfLoveContentsDescription = "ProMU Heart of Love contents";
    internal const string SilverMedalContentsDescription = "ProMU Silver Medal contents";
    internal const string GoldMedalContentsDescription = "ProMU Gold Medal contents";
    internal const string BoxOfHeavenContentsDescription = "ProMU Box of Heaven contents";
    internal const string StarOfSacredBirthContentsDescription = "ProMU Star of Sacred Birth contents";

    internal const string MonsterDropHeavenDescription = "ProMU monster drop: Box of Heaven (0.3%)";
    internal const string MonsterDropHeartDescription = "ProMU monster drop: Heart of Love (0.3%)";
    internal const string MonsterDropSilverDescription = "ProMU monster drop: Silver Medal (0.3%)";
    internal const string MonsterDropGoldDescription = "ProMU monster drop: Gold Medal (0.3%)";
    internal const string MonsterDropSacredBirthDescription = "ProMU monster drop: Star of Sacred Birth (0.1%)";
    internal const string MonsterDropCherryBlossomDescription = "ProMU monster drop: Cherry Blossom Play-Box (0.1%)";
    private const string ObsoleteMonsterDropChristmasDescription = "ProMU monster drop: Christmas Star (0.3%)";

    internal const string WhiteWizardRingDescription = "ProMU Wizard's Ring from White Wizard";
    internal const string OgreBlessDescription = "ProMU Destructive Ogre: Jewel of Bless";
    internal const string OgreSoulDescription = "ProMU Destructive Ogre: Jewel of Soul";
    internal const string OgreLifeDescription = "ProMU Destructive Ogre: Jewel of Life";
    internal const string OgreChaosDescription = "ProMU Destructive Ogre: Jewel of Chaos";
    internal const string OgreBoxOfLuckDescription = "ProMU Destructive Ogre: Box of Luck";
    internal const string OgreZenDescription = "ProMU Destructive Ogre: Zen";

    private const double MonsterBandChance = 0.003;
    private const double JewelLikeMonsterBandChance = 0.001; // same as stock jewels group / Bless
    private const double SacredBirthMonsterBandChance = JewelLikeMonsterBandChance; // Star of Sacred Birth like Bless
    private const double OgreOutcomeChance = 0.8 / 6.0;

    // Armor set numbers (helm/armor/pants/gloves/boots share the number). Use stock set ids
    // (e.g. Violent Wind = 39), never Lucky* numbers (65 = Lucky Violent Wind, MaxLevel clamps to +0).
    private static readonly short[] HeartArmorSets = [5, 2, 10, 0, 11, 39];
    private static readonly short[] GoldArmorSets = [4, 12, 8, 59, 40, 7, 9, 25, 13];
    private static readonly short[] ChristmasArmorSets = [5, 2, 10, 11, 4, 0, 6, 12, 8, 7, 9, 25, 13, 39, 59, 40];

    private static readonly (byte Group, short Number)[] HeartWeapons =
    [
        (6, 1), (6, 2),
        (0, 0), (0, 2), (0, 1),
        (1, 2), (2, 0), (3, 2),
        (5, 0), (5, 1),
        (1, 0), (1, 1), (1, 4),
        (6, 0), (0, 4), (2, 1),
        (4, 8), (4, 1), (6, 4),
        (0, 3), (0, 6), (0, 7),
        (1, 3), (4, 0), (4, 2), (4, 9),
        (5, 21), (5, 15),
    ];

    private static readonly (byte Group, short Number)[] SilverWeapons =
    [
        (5, 2), (5, 3),
        (0, 10), (0, 5),
        (1, 6), (1, 7), (2, 3),
        (3, 7), (4, 10),
        (0, 8),
        (0, 11), (0, 9),
        (1, 5), (3, 4), (4, 3), (4, 11),
        (6, 10), (6, 9),
        (0, 32), (5, 16),
    ];

    private static readonly (byte Group, short Number)[] GoldWeapons =
    [
        (0, 13), (4, 4), (0, 15),
        (6, 7), (3, 8), (4, 12),
        (6, 5),
        (0, 12), (1, 8),
        (2, 8), (2, 9),
        (6, 6), (6, 8), (6, 11), (5, 4),
    ];

    private static readonly (byte Group, short Number)[] ChristmasWeapons =
    [
        (2, 1), (4, 1), (0, 3), (0, 6), (0, 7), (1, 3),
        (4, 0), (4, 2), (4, 9), (0, 4), (1, 2),
        (0, 0), (0, 2), (0, 1), (2, 0), (3, 2),
        (5, 0), (5, 1), (5, 3), (1, 0), (1, 1), (1, 4),
        (6, 4),
        (6, 1), (6, 0), (6, 2),
        (5, 2), (0, 10), (0, 5), (1, 6), (1, 7), (2, 3),
        (3, 0), (4, 10), (0, 8), (0, 11), (3, 4), (1, 5), (0, 9),
        (4, 3), (2, 8), (4, 11), (6, 10), (6, 9), (4, 4),
        (6, 5), (4, 12), (3, 8), (2, 9),
        (0, 13), (0, 15), (6, 7), (5, 4), (2, 4),
        (3, 9), (0, 12), (1, 8), (2, 10),
        (6, 6), (6, 8), (6, 11), (5, 21), (0, 32), (5, 16), (6, 3),
    ];

    /// <summary>
    /// Rebuilds open-tables for Box of Luck (+0/+1 Sacred Birth/+3/+5/+6/+7). Christmas Star restored to fireworks-only.
    /// </summary>
    public static void ApplyBoxOpenTables(IContext context, GameConfiguration gameConfiguration)
    {
        var boxOfLuck = RequireItem(gameConfiguration, 14, 11);
        var christmasStar = RequireItem(gameConfiguration, 14, 51);

        ClearSourceLevelGroups(boxOfLuck, 0);
        ClearSourceLevelGroups(boxOfLuck, 1);
        ClearSourceLevelGroups(boxOfLuck, 3);
        ClearSourceLevelGroups(boxOfLuck, 5);
        ClearSourceLevelGroups(boxOfLuck, 6);
        ClearSourceLevelGroups(boxOfLuck, 7);
        ClearSourceLevelGroups(christmasStar, 0);
        RemoveKundunMoneyFallbacks(boxOfLuck);
        EnsureKundunAlwaysDrops(boxOfLuck);

        AddSingleItemGroup(context, gameConfiguration, boxOfLuck, 0, 0.4275, BoxOfLuckContentsDescription + " (Bless)", ItemConstants.JewelOfBless);
        AddSingleItemGroup(context, gameConfiguration, boxOfLuck, 0, 0.4275, BoxOfLuckContentsDescription + " (Soul)", ItemConstants.JewelOfSoul);
        AddSingleItemGroup(context, gameConfiguration, boxOfLuck, 0, 0.04, BoxOfLuckContentsDescription + " (Bundle Bless+1)", 12, 30, 0, 0);
        AddSingleItemGroup(context, gameConfiguration, boxOfLuck, 0, 0.04, BoxOfLuckContentsDescription + " (Bundle Soul+1)", 12, 31, 0, 0);
        AddSingleItemGroup(context, gameConfiguration, boxOfLuck, 0, 0.03, BoxOfLuckContentsDescription + " (Kundun+1)", 14, 11, 8, 8);
        AddSingleItemGroup(context, gameConfiguration, boxOfLuck, 0, 0.02, BoxOfLuckContentsDescription + " (Kundun+2)", 14, 11, 9, 9);
        AddSingleItemGroup(context, gameConfiguration, boxOfLuck, 0, 0.01, BoxOfLuckContentsDescription + " (Kundun+3)", 14, 11, 10, 10);
        AddSingleItemGroup(context, gameConfiguration, boxOfLuck, 0, 0.005, BoxOfLuckContentsDescription + " (Kundun+4)", 14, 11, 11, 11);

        // Star of Sacred Birth (+1): Excellent, max 1 option, +0, no Luck (generator strips Luck when MaxExc=1 & AddChance=0).
        var sacredBirth = context.CreateNew<ItemDropItemGroup>();
        sacredBirth.SourceItemLevel = 1;
        sacredBirth.Chance = 1.0;
        sacredBirth.ItemType = SpecialItemType.Excellent;
        sacredBirth.MinimumLevel = 0;
        sacredBirth.MaximumLevel = 0;
        sacredBirth.ExcellentOptionsMaximumOptionsPerItem = 1;
        sacredBirth.ExcellentOptionsAddChance = 0f;
        sacredBirth.DropEffect = ItemDropEffect.Fireworks;
        sacredBirth.Description = StarOfSacredBirthContentsDescription;
        boxOfLuck.DropItems.Add(sacredBirth);
        AddArmorSets(sacredBirth, gameConfiguration, ChristmasArmorSets);
        AddWeapons(sacredBirth, gameConfiguration, ChristmasWeapons);

        // +5..+7; weapons always get skill (enforced in DefaultDropGenerator for these descriptions).
        var heart = CreateRandomGroup(context, boxOfLuck, 3, 1.0, HeartOfLoveContentsDescription, 5, 7, ItemDropEffect.Fireworks);
        AddArmorSets(heart, gameConfiguration, HeartArmorSets);
        AddWeapons(heart, gameConfiguration, HeartWeapons);

        var silver = CreateRandomGroup(context, boxOfLuck, 5, 1.0, SilverMedalContentsDescription, 5, 7, ItemDropEffect.FanfareSound);
        AddWeapons(silver, gameConfiguration, SilverWeapons);

        var gold = CreateRandomGroup(context, boxOfLuck, 6, 1.0, GoldMedalContentsDescription, 5, 7, ItemDropEffect.FanfareSound);
        AddArmorSets(gold, gameConfiguration, GoldArmorSets);
        AddWeapons(gold, gameConfiguration, GoldWeapons);

        var heaven = CreateRandomGroup(context, boxOfLuck, 7, 1.0, BoxOfHeavenContentsDescription, 0, 0, ItemDropEffect.FanfareSound);
        AddItem(heaven, gameConfiguration, ItemConstants.JewelOfChaos);
        AddItem(heaven, gameConfiguration, ItemConstants.JewelOfBless);
        AddItem(heaven, gameConfiguration, ItemConstants.JewelOfSoul);
        AddItem(heaven, gameConfiguration, 13, 1);
        AddItem(heaven, gameConfiguration, 13, 0);
        AddItem(heaven, gameConfiguration, 13, 2);

        // Christmas Star: fireworks only (no item table).
        var christmasEffect = context.CreateNew<ItemDropItemGroup>();
        christmasEffect.SourceItemLevel = 0;
        christmasEffect.Chance = 1.0;
        christmasEffect.ItemType = SpecialItemType.None;
        christmasEffect.DropEffect = ItemDropEffect.Fireworks;
        christmasEffect.Description = "Christmas Star Drop Effect";
        christmasStar.DropItems.Add(christmasEffect);
    }

    /// <summary>
    /// Ensures map-wide 0.3% drop bands for the event boxes / Star of Sacred Birth.
    /// </summary>
    public static void ApplyMonsterMapDropGroups(IContext context, GameConfiguration gameConfiguration, bool registerAsDefaults)
    {
        var boxOfLuck = RequireItem(gameConfiguration, 14, 11);

        // Remove obsolete Christmas Star monster band from v1 of this update.
        RemoveMapDropByDescription(gameConfiguration, ObsoleteMonsterDropChristmasDescription);

        EnsureMapDrop(context, gameConfiguration, registerAsDefaults, 14, 11, 207, MonsterDropHeavenDescription, boxOfLuck, 7, 1, 150);
        EnsureMapDrop(context, gameConfiguration, registerAsDefaults, 14, 11, 203, MonsterDropHeartDescription, boxOfLuck, 3, 12, 69);
        EnsureMapDrop(context, gameConfiguration, registerAsDefaults, 14, 11, 205, MonsterDropSilverDescription, boxOfLuck, 5, 12, 42);
        EnsureMapDrop(context, gameConfiguration, registerAsDefaults, 14, 11, 206, MonsterDropGoldDescription, boxOfLuck, 6, 45, 150);
        EnsureMapDrop(context, gameConfiguration, registerAsDefaults, 14, 11, 201, MonsterDropSacredBirthDescription, boxOfLuck, 1, 1, 150, SacredBirthMonsterBandChance);

        // Cherry Blossom Play-Box: like Jewel of Bless — not in random pool; dedicated 0.1% map band.
        ApplyCherryBlossomMonsterDrop(context, gameConfiguration, registerAsDefaults);
    }

    /// <summary>
    /// Disables Cherry Blossom Play-Box in the general monster pool and adds a 0.1% map-wide band
    /// (same chance as the stock jewels DropItemGroup that includes Jewel of Bless).
    /// </summary>
    public static void ApplyCherryBlossomMonsterDrop(IContext context, GameConfiguration gameConfiguration, bool registerAsDefaults)
    {
        var cherry = RequireItem(gameConfiguration, 14, 84);
        cherry.DropsFromMonsters = false;
        cherry.DropLevel = 0;
        cherry.MaximumDropLevel = null;

        EnsureMapDrop(
            context,
            gameConfiguration,
            registerAsDefaults,
            itemGroup: 14,
            itemNumber: 84,
            guidLevel: 200,
            description: MonsterDropCherryBlossomDescription,
            item: cherry,
            itemLevel: 0,
            minMonster: null,
            maxMonster: null,
            chance: JewelLikeMonsterBandChance);
    }

    /// <summary>
    /// White Wizard: Wizard's Ring 100%. Ogres: 80% shared pool (6 equal outcomes).
    /// </summary>
    public static void ApplyWhiteWizardInvasionDrops(IContext context, GameConfiguration gameConfiguration)
    {
        var whiteWizard = gameConfiguration.Monsters.FirstOrDefault(m => m.Number == 135);
        var ogreSoldier = gameConfiguration.Monsters.FirstOrDefault(m => m.Number == 136);
        var ogreArcher = gameConfiguration.Monsters.FirstOrDefault(m => m.Number == 137);
        if (whiteWizard is null || ogreSoldier is null || ogreArcher is null)
        {
            return;
        }

        RemoveMonsterDropGroups(gameConfiguration, whiteWizard);
        RemoveMonsterDropGroups(gameConfiguration, ogreSoldier);
        RemoveMonsterDropGroups(gameConfiguration, ogreArcher);

        AddMonsterGuaranteedItem(context, gameConfiguration, whiteWizard, WhiteWizardRingDescription, RequireItem(gameConfiguration, ItemConstants.WizardsRing));

        foreach (var ogre in new[] { ogreSoldier, ogreArcher })
        {
            AddMonsterChanceItem(context, gameConfiguration, ogre, OgreBlessDescription, OgreOutcomeChance, ItemConstants.JewelOfBless);
            AddMonsterChanceItem(context, gameConfiguration, ogre, OgreSoulDescription, OgreOutcomeChance, ItemConstants.JewelOfSoul);
            AddMonsterChanceItem(context, gameConfiguration, ogre, OgreLifeDescription, OgreOutcomeChance, ItemConstants.JewelOfLife);
            AddMonsterChanceItem(context, gameConfiguration, ogre, OgreChaosDescription, OgreOutcomeChance, ItemConstants.JewelOfChaos);
            AddMonsterChanceItem(context, gameConfiguration, ogre, OgreBoxOfLuckDescription, OgreOutcomeChance, 14, 11, itemLevel: 0);
            AddMonsterChanceMoney(context, gameConfiguration, ogre, OgreZenDescription, OgreOutcomeChance);
        }
    }

    private static void RemoveMapDropByDescription(GameConfiguration gameConfiguration, string description)
    {
        var obsolete = gameConfiguration.DropItemGroups
            .Where(g => g.Description.ValueInNeutralLanguage == description
                        || (g.Description.ToString()?.StartsWith(description, StringComparison.Ordinal) ?? false))
            .ToList();
        foreach (var group in obsolete)
        {
            foreach (var map in gameConfiguration.Maps)
            {
                map.DropItemGroups.Remove(group);
            }

            gameConfiguration.DropItemGroups.Remove(group);
        }
    }

    private static void EnsureMapDrop(
        IContext context,
        GameConfiguration gameConfiguration,
        bool registerAsDefaults,
        byte itemGroup,
        short itemNumber,
        byte guidLevel,
        string description,
        ItemDefinition item,
        byte itemLevel,
        byte? minMonster,
        byte? maxMonster,
        double chance = MonsterBandChance)
    {
        var id = GuidHelper.CreateGuid<DropItemGroup>(itemGroup, itemNumber, guidLevel);
        var group = gameConfiguration.DropItemGroups.FirstOrDefault(g => g.GetId() == id);
        if (group is null)
        {
            group = context.CreateNew<DropItemGroup>();
            group.SetGuid(itemGroup, itemNumber, guidLevel);
            gameConfiguration.DropItemGroups.Add(group);
        }

        group.Description = description;
        group.Chance = chance;
        group.ItemLevel = itemLevel;
        group.MinimumMonsterLevel = minMonster;
        group.MaximumMonsterLevel = maxMonster;
        group.ItemType = SpecialItemType.RandomItem;
        group.PossibleItems.Clear();
        group.PossibleItems.Add(item);

        foreach (var map in gameConfiguration.Maps)
        {
            if (!map.DropItemGroups.Any(g => g.GetId() == id))
            {
                map.DropItemGroups.Add(group);
            }
        }

        if (registerAsDefaults)
        {
            BaseMapInitializer.RegisterDefaultDropItemGroup(group);
        }
    }

    private static void RemoveMonsterDropGroups(GameConfiguration gameConfiguration, MonsterDefinition monster)
    {
        var groups = monster.DropItemGroups.ToList();
        monster.DropItemGroups.Clear();
        foreach (var group in groups)
        {
            gameConfiguration.DropItemGroups.Remove(group);
        }
    }

    private static void AddMonsterGuaranteedItem(
        IContext context,
        GameConfiguration gameConfiguration,
        MonsterDefinition monster,
        string description,
        ItemDefinition item)
    {
        var group = context.CreateNew<DropItemGroup>();
        group.Chance = 1.0;
        group.Description = description;
        group.Monster = monster;
        group.ItemType = SpecialItemType.RandomItem;
        group.PossibleItems.Add(item);
        monster.DropItemGroups.Add(group);
        gameConfiguration.DropItemGroups.Add(group);
    }

    private static void AddMonsterChanceItem(
        IContext context,
        GameConfiguration gameConfiguration,
        MonsterDefinition monster,
        string description,
        double chance,
        ItemIdentifier itemId,
        byte? itemLevel = null)
        => AddMonsterChanceItem(context, gameConfiguration, monster, description, chance, itemId.Group, itemId.Number ?? 0, itemLevel);

    private static void AddMonsterChanceItem(
        IContext context,
        GameConfiguration gameConfiguration,
        MonsterDefinition monster,
        string description,
        double chance,
        byte group,
        short number,
        byte? itemLevel = null)
    {
        var item = RequireItem(gameConfiguration, group, number);
        var drop = context.CreateNew<DropItemGroup>();
        drop.Chance = chance;
        drop.Description = description;
        drop.Monster = monster;
        drop.ItemType = SpecialItemType.RandomItem;
        drop.ItemLevel = itemLevel;
        drop.PossibleItems.Add(item);
        monster.DropItemGroups.Add(drop);
        gameConfiguration.DropItemGroups.Add(drop);
    }

    private static void AddMonsterChanceMoney(
        IContext context,
        GameConfiguration gameConfiguration,
        MonsterDefinition monster,
        string description,
        double chance)
    {
        var drop = context.CreateNew<DropItemGroup>();
        drop.Chance = chance;
        drop.Description = description;
        drop.Monster = monster;
        drop.ItemType = SpecialItemType.Money;
        monster.DropItemGroups.Add(drop);
        gameConfiguration.DropItemGroups.Add(drop);
    }

    private static void ClearSourceLevelGroups(ItemDefinition box, byte sourceLevel)
    {
        foreach (var group in box.DropItems.Where(g => g.SourceItemLevel == sourceLevel).ToList())
        {
            box.DropItems.Remove(group);
        }
    }

    private static void RemoveKundunMoneyFallbacks(ItemDefinition boxOfLuck)
    {
        foreach (var group in boxOfLuck.DropItems
                     .Where(g => g.SourceItemLevel is >= 8 and <= 12 && g.ItemType == SpecialItemType.Money)
                     .ToList())
        {
            boxOfLuck.DropItems.Remove(group);
        }
    }

    /// <summary>
    /// Stock Kundun Excellent groups use Chance 0.2 with Zen filling the rest.
    /// After removing Zen, raise remaining item groups to 1.0 so the box never opens empty.
    /// </summary>
    private static void EnsureKundunAlwaysDrops(ItemDefinition boxOfLuck)
    {
        foreach (var group in boxOfLuck.DropItems.Where(g => g.SourceItemLevel is >= 8 and <= 12))
        {
            if (group.ItemType != SpecialItemType.Money && group.PossibleItems.Count > 0)
            {
                group.Chance = 1.0;
            }
        }
    }

    private static ItemDropItemGroup CreateRandomGroup(
        IContext context,
        ItemDefinition box,
        byte sourceLevel,
        double chance,
        string description,
        byte minLevel,
        byte maxLevel,
        ItemDropEffect effect)
    {
        var group = context.CreateNew<ItemDropItemGroup>();
        group.SourceItemLevel = sourceLevel;
        group.Chance = chance;
        group.ItemType = SpecialItemType.RandomItem;
        group.MinimumLevel = minLevel;
        group.MaximumLevel = maxLevel;
        group.Description = description;
        group.DropEffect = effect;
        box.DropItems.Add(group);
        return group;
    }

    private static void AddSingleItemGroup(
        IContext context,
        GameConfiguration gameConfiguration,
        ItemDefinition box,
        byte sourceLevel,
        double chance,
        string description,
        ItemIdentifier itemId)
        => AddSingleItemGroup(context, gameConfiguration, box, sourceLevel, chance, description, itemId.Group, itemId.Number ?? 0, 0, 0);

    private static void AddSingleItemGroup(
        IContext context,
        GameConfiguration gameConfiguration,
        ItemDefinition box,
        byte sourceLevel,
        double chance,
        string description,
        byte itemGroup,
        short itemNumber,
        byte minLevel,
        byte maxLevel)
    {
        var group = CreateRandomGroup(context, box, sourceLevel, chance, description, minLevel, maxLevel, ItemDropEffect.Undefined);
        AddItem(group, gameConfiguration, itemGroup, itemNumber);
    }

    private static void AddArmorSets(ItemDropItemGroup group, GameConfiguration config, IEnumerable<short> setNumbers)
    {
        foreach (var number in setNumbers)
        {
            TryAdd(group, config, (byte)ItemGroups.Helm, number);
            TryAdd(group, config, (byte)ItemGroups.Armor, number);
            TryAdd(group, config, (byte)ItemGroups.Pants, number);
            TryAdd(group, config, (byte)ItemGroups.Gloves, number);
            TryAdd(group, config, (byte)ItemGroups.Boots, number);
        }
    }

    private static void AddWeapons(ItemDropItemGroup group, GameConfiguration config, IEnumerable<(byte Group, short Number)> items)
    {
        foreach (var (g, n) in items)
        {
            TryAdd(group, config, g, n);
        }
    }

    private static void AddItem(ItemDropItemGroup group, GameConfiguration config, ItemIdentifier id)
        => AddItem(group, config, id.Group, id.Number ?? 0);

    private static void AddItem(ItemDropItemGroup group, GameConfiguration config, byte itemGroup, short number)
    {
        var item = RequireItem(config, itemGroup, number);
        if (!group.PossibleItems.Contains(item))
        {
            group.PossibleItems.Add(item);
        }
    }

    private static void TryAdd(ItemDropItemGroup group, GameConfiguration config, byte itemGroup, short number)
    {
        if (config.Items.FirstOrDefault(i => i.Group == itemGroup && i.Number == number) is { } item
            && !group.PossibleItems.Contains(item))
        {
            group.PossibleItems.Add(item);
        }
    }

    private static ItemDefinition RequireItem(GameConfiguration config, ItemIdentifier id)
        => RequireItem(config, id.Group, id.Number ?? 0);

    private static ItemDefinition RequireItem(GameConfiguration config, byte group, short number)
        => config.Items.First(i => i.Group == group && i.Number == number);
}
