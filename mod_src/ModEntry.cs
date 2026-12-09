using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using MeloettaMod.CardPools;
using MeloettaMod.Cards;
using MeloettaMod.Characters;
using MegaCrit.Sts2.Core.Models.Acts;
using MeloettaMod.Events;
using MeloettaMod.PotionPools;
using MeloettaMod.Potions;
using MeloettaMod.UI;
using MeloettaMod.Powers;
using MeloettaMod.RelicPools;
using MeloettaMod.Relics;
using STS2RitsuLib;
using STS2RitsuLib.Settings;

namespace MeloettaMod;

/// <summary>
/// Mod 入口：
/// 1. 应用 Harmony 补丁（角色贴图、睡眠意图、欧洛巴斯升级表）。
/// 2. 通过 RitsuLib content pack 注册角色、卡池、遗物池、卡牌、能力与「追加」关键词。
/// </summary>
[ModInitializer(nameof(Initialize))]
public static class ModEntry
{
    private static Harmony? _harmony;

    public static void Initialize()
    {
        ApplyHarmonyPatches();
        RegisterContent();
    }

    private static void ApplyHarmonyPatches()
    {
        try
        {
            _harmony = new Harmony($"com.LampyStar_灯星兰.{ModInfo.ModId}");
            _harmony.PatchAll();
            Log.Info($"[{ModInfo.ModId}] Harmony patches applied");
        }
        catch (Exception ex)
        {
            Log.Error($"[{ModInfo.ModId}] Harmony init failed: {ex}");
        }
    }

    private static void RegisterContent()
    {
        try
        {
            RitsuLibFramework.CreateContentPack(ModInfo.ModId)
                .Card<MeloettaCardPool, MeloettaStrike>()
                .Card<MeloettaCardPool, MeloettaDefend>()
                .Card<MeloettaCardPool, RelicSong>()
                .Card<MeloettaCardPool, EternalSong>()
                .Card<MeloettaCardPool, EchoedVoice>()
                .Card<MeloettaCardPool, TeeterDance>()
                .Card<MeloettaCardPool, Sing>()
                .Card<MeloettaCardPool, Youngster>()
                .Card<MeloettaCardPool, Nemona>()
                .Card<MeloettaCardPool, PokeFlute>()
                .Card<MeloettaCardPool, ProfessorsResearch>()
                .Card<MeloettaCardPool, SereneGrace>()
                .Card<MeloettaCardPool, Library>()
                .Card<MeloettaCardPool, KantoNative>()
                .Card<MeloettaCardPool, OfficerJenny>()
                .Card<MeloettaCardPool, NurseJoy>()
                .Card<MeloettaCardPool, FakeOut>()
                .Card<MeloettaCardPool, Protect>()
                .Card<MeloettaCardPool, QuickAttack>()
                .Card<MeloettaCardPool, Boomburst>()
                .Card<MeloettaCardPool, WhiteWhistle>()
                .Card<MeloettaCardPool, BlackWhistle>()
                .Card<MeloettaCardPool, AlluringVoice>()
                .Card<MeloettaCardPool, SpinOne>()
                .Card<MeloettaCardPool, PerformanceForm>()
                .Card<MeloettaCardPool, FeatherDance>()
                .Card<MeloettaCardPool, VictoryDance>()
                .Card<MeloettaCardPool, NostalgicSunset>()
                .Card<MeloettaCardPool, Hypnosis>()
                .Card<MeloettaCardPool, SpinAround>()
                .Card<MeloettaCardPool, Gather>()
                .Card<MeloettaCardPool, Charm>()
                .Card<MeloettaCardPool, KingsRock>()
                .Card<MeloettaCardPool, Cheer>()
                .Card<MeloettaCardPool, SupporterAssociation>()
                .Card<MeloettaCardPool, CallForHelp>()
                .Card<MeloettaCardPool, Lime>()
                .Card<MeloettaCardPool, TailSlap>()
                .Card<MeloettaCardPool, DrKarina>()
                .Card<MeloettaCardPool, PunkRock>()
                .Card<MeloettaCardPool, Round>()
                .Card<MeloettaCardPool, Giovanni>()
                .Card<MeloettaCardPool, DoomSong>()
                .Card<MeloettaCardPool, Cricketune>()
                .Card<MeloettaCardPool, UTurn>()
                .Card<MeloettaCardPool, Wish>()
                .Card<MeloettaCardPool, MoistVoice>()
                .Card<MeloettaCardPool, YogaForce>()
                .Card<MeloettaCardPool, Yawn>()
                .Card<MeloettaCardPool, DarkHole>()
                .Card<MeloettaCardPool, Darkrai>()
                .Card<MeloettaCardPool, Nightmare>()
                .Card<MeloettaCardPool, MushroomSpore>()
                .Card<MeloettaCardPool, DreamEater>()
                .Card<MeloettaCardPool, Synchronize>()
                .Card<MeloettaCardPool, Anxin>()
                .Card<MeloettaCardPool, DreamSong>()
                .Card<MeloettaCardPool, DaigoCollection>()
                .Card<MeloettaCardPool, EnergyTag>()
                .Card<MeloettaCardPool, N>()
                .Card<MeloettaCardPool, PsychicTerrain>()
                .Card<MeloettaCardPool, Touko>()
                .Card<MeloettaCardPool, MeloettaPsychic>()
                .Card<MeloettaCardPool, TripleKick>()
                .Card<MeloettaCardPool, MeloettaStomp>()
                .Card<MeloettaCardPool, RocketScheme>()
                .Card<MeloettaCardPool, QuickSwitch>()
                .Card<MeloettaCardPool, Homika>()
                .Card<MeloettaCardPool, FlyingCloudCity>()
                .Card<MeloettaCardPool, DoubleDragonCity>()
                .Card<MeloettaCardPool, StarConcert>()
                .Card<MeloettaCardPool, Lisya>()
                .Card<MeloettaCardPool, Fuuro>()
                .Card<MeloettaCardPool, Hikari>()
                .Card<MeloettaCardPool, NimbasaCity>()
                .Card<MeloettaCardPool, SoftShrimp>()
                .Card<MeloettaCardPool, BelCanto>()
                .Card<MeloettaCardPool, Comfort>()
                .Card<MeloettaCardPool, Disbelief>()
                .Card<MeloettaCardPool, PumpUp>()
                .Card<MeloettaCardPool, MysteryGift>()
                .Card<MeloettaCardPool, ButterflyDance>()
                .Card<MeloettaCardPool, FireDance>()
                .Card<MeloettaCardPool, JusticeHeart>()
                .Card<MeloettaCardPool, SuperHorn>()
                .Card<MeloettaCardPool, Alicia>()
                .Card<MeloettaCardPool, DrainingKiss>()
                .Card<MeloettaCardPool, QuickCounter>()
                .Card<MeloettaCardPool, Meowth>()
                .Potion<MeloettaPotionPool, ConsonancePotion>()
                .Potion<MeloettaPotionPool, FlyingCloudIceCream>()
                .Relic<MeloettaRelicPool, ScoreGem>()
                .Relic<MeloettaRelicPool, FullScoreGem>()
                .Relic<MeloettaRelicPool, NewHeadset>()
                .Relic<MeloettaRelicPool, TrainerPass>()
                .Relic<MeloettaRelicPool, SleepHat>()
                .Relic<MeloettaRelicPool, Keystone>()
                .Relic<MeloettaRelicPool, SleepSpray>()
                .Power<AriaForm>()
                .Power<PirouetteForm>()
                .Power<ConsonancePower>()
                .Power<ToneUpPower>()
                .Power<ToneDownPower>()
                .Power<SleepPower>()
                .Power<MaxSleepTurnsPower>()
                .Power<TurnTrackerPower>()
                .Power<KaraokePower>()
                .Power<SereneGracePower>()
                .Power<LibraryPower>()
                .Power<FeatherDanceStrengthPower>()
                .Power<PerformanceFormPower>()
                .Power<NostalgicSunsetPower>()
                .Power<KingsRockPower>()
                .Power<SupporterLimitPower>()
                .Power<NextTurnEnergyPower>()
                .Power<NoCardsThisTurnPower>()
                .Power<PunkRockPower>()
                .Power<MoistVoicePower>()
                .Power<YogaPower>()
                .Power<WishPower>()
                .Power<RoundReturnPower>()
                .Power<RoundBonusPower>()
                .Power<PsychicTerrainPower>()
                .Power<StarConcertPower>()
                .Power<ButterflyDancePower>()
                .Power<JusticeHeartPower>()
                .Power<YawnSleepPower>()
                .Power<DarkHolePower>()
                .Power<NightmarePower>()
                .Power<MushroomSporePower>()
                .Power<SoftShellStrengthPower>()
                .Power<MercifulPower>()
                .Power<BelCantoPower>()
                .Power<FormSyncPower>()
                .Power<NewHeadsetPower>()
                .CardKeywordOwnedByLocNamespace("extra", "res://MeloettaMod/icons/keywords/extra.tres")
                .CardKeywordOwnedByLocNamespace("supporter", "res://MeloettaMod/icons/keywords/supporter.tres")
                .ActEvent<Overgrowth, Jirachi>()
                .ActEvent<Hive, Jirachi>()
                .ActEvent<Glory, Jirachi>()
                .ActEvent<Overgrowth, PokemonDaycare>()
                .ActEvent<Hive, PokemonDaycare>()
                .ActEvent<Glory, PokemonDaycare>()
                .ActEvent<Overgrowth, BattleFactory>()
                .ActEvent<Hive, BattleFactory>()
                .ActEvent<Glory, BattleFactory>()
                .Character<Meloetta>(character => character
                    .AddStartingRelic<ScoreGem>(1, 0)
                    .AddStartingCard<MeloettaStrike>(5, 10)
                    .AddStartingCard<MeloettaDefend>(5, 20)
                    .AddStartingCard<RelicSong>(1, 30))
                .Apply();

            RitsuLibFramework.RegisterModSettings(ModInfo.ModId, page => page
                .WithTitle(ModSettingsText.Literal("Meloetta Mod"))
                .WithModDisplayName(ModSettingsText.Literal("Meloetta Mod"))
                .AddSection("battle_factory", section => section
                    .WithTitle(ModSettingsText.Literal("对战工厂"))
                    .AddButton(
                        "install_dependencies",
                        ModSettingsText.Literal("对战工厂依赖"),
                        ModSettingsText.Literal("安装 / 修复依赖"),
                        BattleFactoryInstaller.ShowPrompt,
                        ModSettingsButtonTone.Normal,
                        ModSettingsText.Literal("从 GitHub 镜像下载 setup.ps1 并启动本地安装向导。"))
                    .AddButton(
                        "open_install_folder",
                        ModSettingsText.Literal("安装目录"),
                        ModSettingsText.Literal("打开 battle-factory 目录"),
                        BattleFactoryInstaller.OpenInstallFolder,
                        ModSettingsButtonTone.Normal,
                        ModSettingsText.Literal("查看 setup.ps1、installed.json 与日志。"))));

            Log.Info($"[{ModInfo.ModId}] {ModInfo.ModName} {ModInfo.Version} loaded");
        }
        catch (Exception ex)
        {
            Log.Error($"[{ModInfo.ModId}] RitsuLib content registration failed: {ex}");
        }
    }
}





