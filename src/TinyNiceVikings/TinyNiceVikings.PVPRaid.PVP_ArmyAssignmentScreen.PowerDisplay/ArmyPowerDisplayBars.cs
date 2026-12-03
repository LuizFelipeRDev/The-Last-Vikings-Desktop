using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.AttackPanel;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen.PowerDisplay;

internal class ArmyPowerDisplayBars
{
	private UI_Bar[] uibars;

	private UI_Bar[] uibarsForActualValue;

	private string[] HeroStats;

	private float LargetsBar;

	internal static float GetLongestBarIfUsingHeroAndAlly(Player player)
	{
		PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
		player.playerarmy.FullyVallidatePVPArmyForPlayer(player, BoatCosts.GetMaximumSeatsForThisBoat(mostRecentlySelectedBoatData.ThisBoatType), mostRecentlySelectedBoatData.SeatsBuilt);
		float val = Math.Max(player.playerarmy.PVParmyMaximumIfAllSeatsBuilt.PrimaryUnit.AttackDmg, player.playerarmy.PVParmyMaximumIfAllSeatsBuilt.PrimaryUnit.Critical);
		val = Math.Max(val, player.playerarmy.PVParmyMaximumIfAllSeatsBuilt.PrimaryUnit.Evade);
		Army army = new Army();
		army.weaponsForArmy_WithLevels_AndEvolution = player.playerpvpinfo.AllyWeaponsAndLevels;
		army.HeroesInThisArmy_AndLevels = player.playerpvpinfo.AllyHeroesAndLevels;
		army.VallidatePVP_Army(player.playerpvpinfo.AllyHeroesAndLevels, player.playerpvpinfo.AllyBoatSeats, player.playerpvpinfo.AllyStandardVikings, player.playerpvpinfo.GetAlly_BasicUnitStats_Float(), player.playerpvpinfo.GetAlly_BasicUnitStats_GenericAttackUnit());
		val = Math.Max(val, army.PVP_PrimaryUnit.Critical);
		val = Math.Max(army.PVP_PrimaryUnit.Critical, val);
		val = Math.Max(val, army.PVP_PrimaryUnit.Evade);
		val = (float)Math.Ceiling(val * 0.01f);
		return val * 1000f;
	}

	public ArmyPowerDisplayBars(Player player, int MaxSeats, int BuiltSeats, bool IsForAlly = false, float LongestBarOverride = -1f, bool IsForBoat = false)
	{
		LargetsBar = 100f;
		uibars = new UI_Bar[3];
		player.playerarmy.FullyVallidatePVPArmyForPlayer(player, MaxSeats, BuiltSeats);
		float x = 60f;
		uibars = new UI_Bar[3];
		HeroStats = new string[3];
		uibarsForActualValue = new UI_Bar[3];
		for (int i = 0; i < uibars.Length; i++)
		{
			uibars[i] = new UI_Bar(SceneData.PixelScale, new Vector2(x, AttackPanelBars.Height * Sengine.ScreenRatioUpwardsMultiplier.Y), Game1.WHitePixelRect, Vector2.Zero);
			uibarsForActualValue[i] = new UI_Bar(SceneData.PixelScale, new Vector2(x, AttackPanelBars.Height * Sengine.ScreenRatioUpwardsMultiplier.Y), Game1.WHitePixelRect, Vector2.Zero);
			HeroStats[i] = " ";
		}
		ColourData.SetGreyBar(uibars[0]);
		ColourData.SetGreyBar(uibars[1]);
		ColourData.SetGreyBar(uibars[2]);
		ColourData.SetRedBar(uibarsForActualValue[0]);
		ColourData.SetGreenBar(uibarsForActualValue[1]);
		ColourData.SetOrangeBar(uibarsForActualValue[2]);
		uibars[1].vLocation.Y += (AttackPanelBars.Height * Sengine.ScreenRatioUpwardsMultiplier.Y + 2f) * SceneData.PixelScale;
		uibarsForActualValue[1].vLocation.Y += (AttackPanelBars.Height * Sengine.ScreenRatioUpwardsMultiplier.Y + 2f) * SceneData.PixelScale;
		uibars[2].vLocation.Y += (AttackPanelBars.Height * Sengine.ScreenRatioUpwardsMultiplier.Y * 2f + 4f) * SceneData.PixelScale;
		uibarsForActualValue[2].vLocation.Y += (AttackPanelBars.Height * Sengine.ScreenRatioUpwardsMultiplier.Y * 2f + 4f) * SceneData.PixelScale;
		player.playerarmy.FullyVallidatePVPArmyForPlayer(player, BuiltSeats, MaxSeats);
		if (IsForAlly)
		{
			Army army = new Army();
			army.weaponsForArmy_WithLevels_AndEvolution = player.playerpvpinfo.AllyWeaponsAndLevels;
			army.VallidatePVP_Army(player.playerpvpinfo.AllyHeroesAndLevels, player.playerpvpinfo.AllyBoatSeats, player.playerpvpinfo.AllyStandardVikings, player.playerpvpinfo.GetAlly_BasicUnitStats_Float(), player.playerpvpinfo.GetAlly_BasicUnitStats_GenericAttackUnit());
			SetSimpleValues(army.PVP_PrimaryUnit, LongestBarOverride);
			return;
		}
		if (IsForBoat)
		{
			SetNewValues(player, MaxSeats, BuiltSeats, LongestBarOverride);
			return;
		}
		GenericAttackUnit heroListAsAttackUnit = Army.GetHeroListAsAttackUnit(player.herostatusinfo.HeroesForLandBattles, player);
		float val = Math.Max(heroListAsAttackUnit.AttackDmg, heroListAsAttackUnit.Critical);
		val = Math.Max(val, heroListAsAttackUnit.Evade);
		val *= 0.1f;
		if (val < 1f)
		{
			val = 1f;
		}
		else if (val <= 10f)
		{
			val = 10f;
		}
		else
		{
			val = (float)Math.Ceiling(val * 0.1f);
			val *= 10f;
		}
		SetSimpleValues(heroListAsAttackUnit, (int)val * 100);
	}

	public void SetSimpleValues(GenericAttackUnit primaryattackunit, float LongestBarOverride)
	{
		float val = Math.Max(primaryattackunit.AttackDmg, primaryattackunit.Critical);
		val = Math.Max(val, primaryattackunit.Evade);
		val = (float)Math.Ceiling(val);
		val *= 10f;
		if (LongestBarOverride > 0f)
		{
			val = LongestBarOverride;
		}
		float num = 10f;
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			num = 1f;
		}
		uibars[0].SetFullness(0f / val);
		uibarsForActualValue[0].SetFullness(primaryattackunit.AttackDmg * num / val);
		int num2 = (int)Math.Round(primaryattackunit.AttackDmg * num);
		HeroStats[0] = num2 + "/" + (int)val;
		uibars[1].SetFullness(0f / val);
		uibarsForActualValue[1].SetFullness(primaryattackunit.Evade * num / val);
		num2 = (int)Math.Round(primaryattackunit.Evade * num);
		HeroStats[1] = num2 + "/" + (int)val;
		uibars[2].SetFullness(0f / val);
		uibarsForActualValue[2].SetFullness(primaryattackunit.Critical * num / val);
		num2 = (int)Math.Round(primaryattackunit.Critical * num);
		HeroStats[2] = num2 + "/" + (int)val;
	}

	public void SetNewValues(Player player, int MaxSeats, int BuiltSeats, float LongestBarOverride)
	{
		float largetsBar = LargetsBar;
		LargetsBar = Math.Max(player.playerarmy.PVParmy.PVP_PrimaryUnit.AttackDmg, player.playerarmy.PVParmy.PVP_PrimaryUnit.Critical);
		LargetsBar = Math.Max(LargetsBar, player.playerarmy.PVParmy.PVP_PrimaryUnit.Evade);
		LargetsBar = (float)Math.Ceiling(LargetsBar);
		LargetsBar *= 10f;
		if (LargetsBar < largetsBar)
		{
			LargetsBar = largetsBar;
		}
		if (LongestBarOverride > 0f)
		{
			LargetsBar = LongestBarOverride;
		}
		float num = 10f;
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			num = 1f;
		}
		uibars[0].SetFullness(player.playerarmy.PVParmy.PVP_PrimaryUnit.AttackDmg * num / LargetsBar);
		uibarsForActualValue[0].SetFullness(player.playerarmy.PVParmy.PVP_PrimaryUnit.AttackDmg * num / LargetsBar);
		HeroStats[0] = player.playerarmy.PVParmy.PVP_PrimaryUnit.AttackDmg * num + "/" + (int)LargetsBar;
		uibars[1].SetFullness(player.playerarmy.PVParmy.PVP_PrimaryUnit.Evade * num / LargetsBar);
		uibarsForActualValue[1].SetFullness(player.playerarmy.PVParmy.PVP_PrimaryUnit.Evade * num / LargetsBar);
		HeroStats[1] = player.playerarmy.PVParmy.PVP_PrimaryUnit.Evade * num + "/" + (int)LargetsBar;
		uibars[2].SetFullness(player.playerarmy.PVParmy.PVP_PrimaryUnit.Critical * num / LargetsBar);
		uibarsForActualValue[2].SetFullness(player.playerarmy.PVParmy.PVP_PrimaryUnit.Critical * num / LargetsBar);
		HeroStats[2] = player.playerarmy.PVParmy.PVP_PrimaryUnit.Critical * num + "/" + (int)LargetsBar;
	}

	public void UpdateArmyPowerDisplayBars()
	{
	}

	public void DrawArmyPowerDisplayBars(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < uibars.Length; i++)
		{
			uibars[i].DrawUI_Bar(pointspritebatch, Offset, AssetContainer.SpriteSheet);
			uibarsForActualValue[i].DrawUI_Bar(pointspritebatch, Offset, AssetContainer.SpriteSheet, SkipDrawFrame: true);
			TextFunctions.DrawJustifiedText(HeroStats[i], AssetContainer.TextBoxTextSize, uibars[i].vLocation + Offset, Color.Gray, 1f, AssetContainer.PixelFont, pointspritebatch);
		}
	}
}
