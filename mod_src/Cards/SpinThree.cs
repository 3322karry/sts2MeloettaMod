using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>三旋击（衍生）：依次造成 2、3、4 伤害。</summary>
public sealed class SpinThree : ModCardTemplate
{
    public SpinThree() : base(0, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(2m, ValueProp.Move);
            yield return new DamageVar("Damage2", 3m, ValueProp.Move);
            yield return new DamageVar("Damage3", 4m, ValueProp.Move);
        }
    }

    public override CardPoolModel Pool => ModelDb.CardPool<MegaCrit.Sts2.Core.Models.CardPools.ColorlessCardPool>();

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/spin_three.tres",
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is not { } target)
            return;

        foreach (var name in new[] { "Damage", "Damage2", "Damage3" })
        {
            await DamageCmd.Attack(base.DynamicVars[name].BaseValue)
                .FromCard(this)
                .Targeting(target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(1m);
        base.DynamicVars["Damage2"].UpgradeValueBy(1m);
        base.DynamicVars["Damage3"].UpgradeValueBy(1m);
    }
}

/// <summary>旋击链：生成下一张旋击并加入手牌。</summary>
public static class SpinChain
{
    public static async Task AddNext<T>(CardModel source, MegaCrit.Sts2.Core.Entities.Players.Player owner,
        PlayerChoiceContext choiceContext, bool upgraded) where T : CardModel
    {
        // 致命一击后战斗正在结束：此时手牌区已冻结，再往手牌加牌会等不到完成信号而卡住。
        if (source.CombatState == null || MegaCrit.Sts2.Core.Combat.CombatManager.Instance.IsEnding)
            return;

        var next = source.CombatState.CreateCard<T>(owner);
        if (upgraded)
        {
            next.UpgradeInternal();
            next.FinalizeUpgradeInternal();
        }

        // 与官方 BrightenUp / CrashLanding 一致：加入手牌不做 PreviewCardPileAdd，
        // 否则预览层在卡牌结算中输入被锁，可能等不到关闭信号而卡住。
        try
        {
            await CardPileCmd.AddGeneratedCardsToCombat(new[] { next }, PileType.Hand, owner);
            MegaCrit.Sts2.Core.Logging.Log.Info($"[MeloettaMod] spin chain -> {next.Id.Entry}");
        }
        catch (System.Exception ex)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error($"[MeloettaMod] spin chain failed: {ex}");
        }
    }
}

