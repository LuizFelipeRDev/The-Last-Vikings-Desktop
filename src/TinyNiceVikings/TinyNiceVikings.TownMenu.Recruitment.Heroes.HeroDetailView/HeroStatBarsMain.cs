using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.AttackPanel;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.ActiveWeapons;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;

internal class HeroStatBarsMain
{
	private UI_Bar[] uibars;

	private string[] HeroStats;

	public HeroStatBarsMain()
	{
		if (PowerSummary.HeightForPowerBars.Y == 0f)
		{
			PowerSummary.SetUpPowerBarPositions();
		}
		uibars = new UI_Bar[3];
		HeroStats = new string[3];
		for (int i = 0; i < uibars.Length; i++)
		{
			uibars[i] = new UI_Bar(SceneData.PixelScale, new Vector2(AttackPanelBars.FullLengthRecruitment, AttackPanelBars.Height), Game1.WHitePixelRect, Vector2.Zero);
			HeroStats[i] = " ";
		}
		ColourData.SetRedBar(uibars[0]);
		ColourData.SetGreenBar(uibars[1]);
		ColourData.SetOrangeBar(uibars[2]);
		uibars[1].vLocation.Y += (AttackPanelBars.Height + 2f) * SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		uibars[2].vLocation.Y += (AttackPanelBars.Height * 2f + 4f) * SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
	}

	public void SetValuesForRecruits(Player player)
	{
		GenericAttackUnit basicUnitStrength = player.playerarmy.BasicUnitStrength;
		float num = 10f;
		float num2 = 1f;
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			num2 = 10f;
			num = 1f;
		}
		uibars[0].SetFullness(basicUnitStrength.AttackDmg / (EconomyData.MaximumInHeroBar * num2));
		HeroStats[0] = basicUnitStrength.AttackDmg * num + "/" + EconomyData.MaximumInHeroBar * 10f;
		uibars[1].SetFullness(basicUnitStrength.Evade / (EconomyData.MaximumInHeroBar * num2));
		HeroStats[1] = basicUnitStrength.Evade * num + "/" + EconomyData.MaximumInHeroBar * 10f;
		uibars[2].SetFullness(basicUnitStrength.Critical / (EconomyData.MaximumInHeroBar * num2));
		HeroStats[2] = basicUnitStrength.Critical * num + "/" + EconomyData.MaximumInHeroBar * 10f;
	}

	public void SetNewValues(HEROTYPE herotype, Player player)
	{
		SetNewValues(herotype, HeroData.GetThisHero(herotype, player.herostatusinfo.herostatuses[(int)herotype].GetAsscensionLevel(), player.herostatusinfo.herostatuses[(int)herotype].GetEvolutionLevel()));
	}

	public void SetNewValues(HEROTYPE herotype, int AscensionLevel, int EvolutionLevel)
	{
		SetNewValues(herotype, HeroData.GetThisHero(herotype, AscensionLevel, EvolutionLevel));
	}

	private void SetNewValues(HEROTYPE herotype, GenericAttackUnit ga)
	{
		float num = 10f;
		float num2 = 1f;
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			num2 = 10f;
			num = 1f;
		}
		uibars[0].SetFullness(ga.AttackDmg / (EconomyData.MaximumInHeroBar * num2));
		HeroStats[0] = ga.AttackDmg * num + "/" + EconomyData.MaximumInHeroBar * 10f;
		uibars[1].SetFullness(ga.Evade / (EconomyData.MaximumInHeroBar * num2));
		HeroStats[1] = ga.Evade * num + "/" + EconomyData.MaximumInHeroBar * 10f;
		uibars[2].SetFullness(ga.Critical / (EconomyData.MaximumInHeroBar * num2));
		HeroStats[2] = ga.Critical * num + "/" + EconomyData.MaximumInHeroBar * 10f;
	}

	public void SetValuesForBasicTroop(Player player)
	{
		GenericAttackUnit genericAttackUnit = new GenericAttackUnit();
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			genericAttackUnit.Combine(player.playerarmy.BasicUnitStrength);
		}
		else
		{
			genericAttackUnit.Critical = player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.X * 10f;
			genericAttackUnit.AttackDmg = player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Y * 10f;
			genericAttackUnit.Evade = player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Z * 10f;
		}
		uibars[0].SetFullness(genericAttackUnit.AttackDmg / (EconomyData.MaximumInVikingRecruitBar * 10f));
		HeroStats[0] = genericAttackUnit.AttackDmg + "/" + EconomyData.MaximumInVikingRecruitBar * 10f;
		uibars[1].SetFullness(genericAttackUnit.Evade / (EconomyData.MaximumInVikingRecruitBar * 10f));
		HeroStats[1] = genericAttackUnit.Evade + "/" + EconomyData.MaximumInVikingRecruitBar * 10f;
		uibars[2].SetFullness(genericAttackUnit.Critical / (EconomyData.MaximumInVikingRecruitBar * 10f));
		HeroStats[2] = genericAttackUnit.Critical + "/" + EconomyData.MaximumInVikingRecruitBar * 10f;
	}

	public void UpdateHeroStatBarsMain()
	{
	}

	public void DrawHeroStatBarsMain(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < uibars.Length; i++)
		{
			uibars[i].DrawUI_Bar(pointspritebatch, Offset, AssetContainer.SpriteSheet);
			TextFunctions.DrawJustifiedText(HeroStats[i], 3f * Sengine.ScreenRationReductionMultiplier.Y, uibars[i].vLocation + Offset, Color.Gray, 1f, AssetContainer.PixelFont, pointspritebatch);
		}
	}
}
