using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LandBattles.LevlledButtons;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StatusAndUpgradesPage;

internal class NextPurchaseDisplay : GameObject
{
	private string TextOne;

	private string TextGains;

	private string LastString;

	private static GameObject TextObj;

	private float SecondScale;

	private Vector2 SecondLocation;

	private Vector2 LastLoc;

	private GameObject OtherBit;

	public bool IsAtMax;

	public NextPurchaseDisplay(float Height, SiegeTowerPage towerpage, Player player, int CurrentSubLevel, int TotalSubLevels)
	{
		int num = 45;
		DrawRect = new Rectangle(78, 650, 64, 64 - num);
		scale = 3f;
		SetDrawOriginToCentre();
		vLocation = new Vector2(830f, 200f);
		if (FlagSettings.UseNewSiegeTowerPurchaseLayout)
		{
			vLocation = new Vector2(400f, 160f + 150f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		}
		OtherBit = new GameObject();
		OtherBit.DrawRect = new Rectangle(78, 650 + num, 64, 64 - num);
		OtherBit.scale = 3f;
		OtherBit.SetDrawOriginToCentre();
		OtherBit.DrawOrigin.Y = 1f;
		OtherBit.vLocation = vLocation;
		DrawOrigin.Y = DrawRect.Height - 1;
		LastLoc.Y = 39f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		if (TextObj == null)
		{
			TextObj = new GameObject();
			TextObj.SetAllColours(ColourData.GoldTextColour);
			TextObj.scale = AssetContainer.TextScaleFour;
		}
		TextObj.vLocation.Y = -30f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		SecondScale = AssetContainer.TextScaleFour;
		LastString = " ";
		TextOne = " ";
		TextGains = " ";
		SecondLocation.Y = 5f;
		SecondScale = AssetContainer.TextScaleSix;
		IsAtMax = false;
		switch (towerpage)
		{
		case SiegeTowerPage.Heroes:
		{
			int maxUpgradesOfThisType2 = SiegeTowerCosts.GetMaxUpgradesOfThisType(LevellButtonType.SiegeTower_MoreHeroes);
			if (player.siegetowerstatus.GetHeroQuartersUpgradePurchased() >= maxUpgradesOfThisType2)
			{
				TextGains = Localization.GetText(1572);
				IsAtMax = true;
			}
			else
			{
				MakeTextOne(CurrentSubLevel, TotalSubLevels);
				TextGains = "1";
				LastString = Localization.GetText(813);
			}
			break;
		}
		case SiegeTowerPage.Strategists:
		{
			int maxUpgradesOfThisType3 = SiegeTowerCosts.GetMaxUpgradesOfThisType(LevellButtonType.SiegeTower_MoreBarSpeed);
			if (player.siegetowerstatus.GetAttackStratgists_BarSpeedUpgradePurchased() >= maxUpgradesOfThisType3)
			{
				TextGains = Localization.GetText(1572);
				IsAtMax = true;
			}
			else
			{
				float currentBarOfChanceSpeedMultiplier = SiegeTowerCosts.getCurrentBarOfChanceSpeedMultiplier(player);
				float currentBarOfChanceSpeedMultiplier2 = SiegeTowerCosts.getCurrentBarOfChanceSpeedMultiplier(player, getNextLevel: true);
				MakeTextOne(CurrentSubLevel, TotalSubLevels);
				TextGains = (int)(currentBarOfChanceSpeedMultiplier2 - currentBarOfChanceSpeedMultiplier) + "%";
				if (currentBarOfChanceSpeedMultiplier2 - currentBarOfChanceSpeedMultiplier > 0f && currentBarOfChanceSpeedMultiplier2 - currentBarOfChanceSpeedMultiplier < 1f)
				{
					TextGains = "0.5%";
				}
				LastString = Localization.GetText(814);
			}
			if (FlagSettings.UseNewSiegeTowerPurchaseLayout)
			{
				vLocation.X += 160f;
				OtherBit.vLocation = vLocation;
			}
			break;
		}
		case SiegeTowerPage.Training:
		{
			int maxUpgradesOfThisType4 = SiegeTowerCosts.GetMaxUpgradesOfThisType(LevellButtonType.SiegeTower_TrainTroops);
			if (player.siegetowerstatus.getTrainingRoomUpgradePurchased() >= maxUpgradesOfThisType4)
			{
				TextGains = Localization.GetText(1572);
				IsAtMax = true;
			}
			else
			{
				MakeTextOne(CurrentSubLevel, TotalSubLevels);
				int troopStatsUpgrade = SirgeTowerStatus.TroopStatsUpgrade;
				TextGains = troopStatsUpgrade.ToString() ?? "";
				LastString = "";
				switch (player.siegetowerstatus.getTrainingRoomUpgradePurchased() % 3)
				{
				case 0:
					LastString += Localization.GetText(428);
					break;
				case 1:
					LastString += Localization.GetText(429);
					break;
				case 2:
					LastString += Localization.GetText(1565);
					break;
				}
			}
			if (FlagSettings.UseNewSiegeTowerPurchaseLayout)
			{
				vLocation.X += 160f;
				OtherBit.vLocation = vLocation;
			}
			break;
		}
		case SiegeTowerPage.Troops:
		{
			int maxUpgradesOfThisType = SiegeTowerCosts.GetMaxUpgradesOfThisType(LevellButtonType.SiegeTower_MoreRecruits);
			if (player.siegetowerstatus.GetTroopCapacityUpgradePurchased() >= maxUpgradesOfThisType)
			{
				TextGains = Localization.GetText(1572);
				IsAtMax = true;
			}
			else
			{
				MakeTextOne(CurrentSubLevel, TotalSubLevels);
				TextGains = "1";
				LastString = Localization.GetText(816);
			}
			break;
		}
		}
	}

	private void MakeTextOne(int CurrentSubLevel, int TotalSubLevels)
	{
		TextOne = Localization.GetText(817);
		if (TotalSubLevels - CurrentSubLevel > 1)
		{
			TextOne = "+" + (TotalSubLevels - CurrentSubLevel) + Localization.GetText(818);
		}
	}

	public void UpdateNextPurchaseDisplay()
	{
	}

	public void DrawNextPurchaseDisplay(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		OtherBit.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		TextFunctions.DrawJustifiedText(TextOne, AssetContainer.TextBoxTextSize, TextObj.vLocation + vLocation + Offset, TextObj.GetColour(), TextObj.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		TextFunctions.DrawJustifiedText(TextGains, SecondScale, vLocation + Offset + SecondLocation, TextObj.GetColour(), TextObj.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		TextFunctions.DrawJustifiedText(LastString, AssetContainer.TextBoxTextSize, vLocation + Offset + LastLoc, TextObj.GetColour(), TextObj.fAlpha, AssetContainer.PixelFont, pointspritebatch);
	}
}
