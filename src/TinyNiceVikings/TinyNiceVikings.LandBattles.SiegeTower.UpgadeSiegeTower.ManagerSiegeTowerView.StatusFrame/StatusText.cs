using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LandBattles.LevlledButtons;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StatusFrame;

internal class StatusText : GameObject
{
	private string TextOne;

	private string TextTwo;

	private string TextThree;

	private Vector2 Extra;

	private bool DrawThree;

	private bool DrawSpeedForBar;

	private string ExtraSTring;

	private HeroStatBarsMain powerUiBars;

	private bool DrawUIBars;

	private static GameObject BarBG;

	private Vector2 BarBGVscale;

	private Vector2 BarSpeedPosition;

	public int CurrentSubLevel;

	public int TotalSubLevels;

	private int SubLevelString;

	public StatusText(SiegeTowerPage towerpage, Player player)
	{
		vLocation = new Vector2(-140f, -40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		Extra = new Vector2(0f, 25f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		scale = AssetContainer.TextScaleFour;
		SetAllColours(ColourData.GoldTextColour);
		DrawThree = true;
		DrawSpeedForBar = false;
		DrawUIBars = false;
		switch (towerpage)
		{
		case SiegeTowerPage.Troops:
			TextOne = Localization.GetText(803) + player.siegetowerstatus.GetNumberOfTroopsThatCanBeDeployed();
			TextTwo = Localization.GetText(804) + player.siegetowerstatus.GetTroopCapacityUpgradePurchased() + "/" + SiegeTowerCosts.GetMaxUpgradesOfThisType(LevellButtonType.SiegeTower_MoreRecruits);
			CurrentSubLevel = player.siegetowerstatus.TroopCapacity_SubUpgradesPurchased;
			TotalSubLevels = SiegeTowerCosts.GetNumberOfLevelsForThisPurchase(ManageSiegeTowerViewManager.GetSiegeTowerPageToLevellButtonType(towerpage), player);
			TextThree = Localization.GetText(805) + player.siegetowerstatus.TroopCapacity_SubUpgradesPurchased + "/" + TotalSubLevels;
			SubLevelString = 3;
			break;
		case SiegeTowerPage.Heroes:
			TextOne = Localization.GetText(806) + player.siegetowerstatus.GetNumberOfHeroesThatCanBeDeployed();
			TextTwo = Localization.GetText(804) + player.siegetowerstatus.GetHeroQuartersUpgradePurchased() + "/" + SiegeTowerCosts.GetMaxUpgradesOfThisType(LevellButtonType.SiegeTower_MoreHeroes);
			CurrentSubLevel = player.siegetowerstatus.HeroQuarters_SubUpgradesPurchased;
			TotalSubLevels = SiegeTowerCosts.GetNumberOfLevelsForThisPurchase(ManageSiegeTowerViewManager.GetSiegeTowerPageToLevellButtonType(towerpage), player);
			TextThree = Localization.GetText(805) + player.siegetowerstatus.HeroQuarters_SubUpgradesPurchased + "/" + TotalSubLevels;
			SubLevelString = 3;
			break;
		case SiegeTowerPage.Training:
			TextOne = Localization.GetText(804) + player.siegetowerstatus.getTrainingRoomUpgradePurchased() + "/" + SiegeTowerCosts.GetMaxUpgradesOfThisType(LevellButtonType.SiegeTower_TrainTroops);
			CurrentSubLevel = player.siegetowerstatus.TrainingRoom_SubUpgradesPurchased;
			TotalSubLevels = SiegeTowerCosts.GetNumberOfLevelsForThisPurchase(ManageSiegeTowerViewManager.GetSiegeTowerPageToLevellButtonType(towerpage), player);
			TextTwo = Localization.GetText(805) + player.siegetowerstatus.TrainingRoom_SubUpgradesPurchased + "/" + TotalSubLevels;
			SubLevelString = 2;
			DrawUIBars = true;
			DrawThree = false;
			powerUiBars = new HeroStatBarsMain();
			powerUiBars.SetValuesForBasicTroop(player);
			BarBG = new GameObject();
			BarBG.SetAllColours(ColourData.BrownTextColour);
			BarBG.DrawRect = Game1.WHitePixelRect;
			BarBG.SetDrawOriginToCentre();
			BarBG.vLocation.Y += 20f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			BarBGVscale = new Vector2(150f, 70f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case SiegeTowerPage.Strategists:
		{
			int attackStratgists_BarSpeedUpgradePurchased = player.siegetowerstatus.GetAttackStratgists_BarSpeedUpgradePurchased();
			TextOne = Localization.GetText(804) + attackStratgists_BarSpeedUpgradePurchased + "/" + SiegeTowerCosts.GetMaxUpgradesOfThisType(LevellButtonType.SiegeTower_MoreBarSpeed);
			CurrentSubLevel = player.siegetowerstatus.AttackStratgists_SubUpgradesPurchased;
			TotalSubLevels = SiegeTowerCosts.GetNumberOfLevelsForThisPurchase(ManageSiegeTowerViewManager.GetSiegeTowerPageToLevellButtonType(towerpage), player);
			TextTwo = Localization.GetText(805) + player.siegetowerstatus.AttackStratgists_SubUpgradesPurchased + "/" + TotalSubLevels;
			SubLevelString = 2;
			TextThree = Localization.GetText(807);
			DrawSpeedForBar = true;
			string currentBarOfChanceSpeedMultiplierAsString = SiegeTowerCosts.getCurrentBarOfChanceSpeedMultiplierAsString(player);
			float currentBarOfChanceSpeedMultiplier = SiegeTowerCosts.getCurrentBarOfChanceSpeedMultiplier(player);
			ExtraSTring = "";
			if (currentBarOfChanceSpeedMultiplier > 100f)
			{
				ExtraSTring = ">";
			}
			if (currentBarOfChanceSpeedMultiplier >= 200f)
			{
				ExtraSTring = ">>";
			}
			if (currentBarOfChanceSpeedMultiplier >= 300f)
			{
				ExtraSTring = ">>>";
			}
			ExtraSTring = ExtraSTring + currentBarOfChanceSpeedMultiplierAsString + "%";
			TextThree = TextThree + currentBarOfChanceSpeedMultiplierAsString + "%";
			if (FlagSettings.UseNewSiegeTowerPurchaseLayout)
			{
				BarSpeedPosition = new Vector2(250f, 15f);
			}
			break;
		}
		}
	}

	public void SetMax()
	{
		if (SubLevelString == 2)
		{
			TextTwo = Localization.GetText(1572);
		}
		else
		{
			TextThree = Localization.GetText(1572);
		}
	}

	public void UpdateStatusText(float DeltaTime)
	{
	}

	public void DrawStatusText(SpriteBatch pointspritebatch, Vector2 Position, bool IsAtMax)
	{
		TextFunctions.DrawTextWithDropShadow(TextOne, AssetContainer.TextBoxTextSize, vLocation + Position, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		if (!IsAtMax)
		{
			TextFunctions.DrawTextWithDropShadow(TextTwo, AssetContainer.TextBoxTextSize, vLocation + Position + Extra, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
		if (DrawThree)
		{
			TextFunctions.DrawTextWithDropShadow(TextThree, AssetContainer.TextBoxTextSize, vLocation + Position + Extra + Extra, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
		if (DrawSpeedForBar)
		{
			if (FlagSettings.UseNewSiegeTowerPurchaseLayout)
			{
				TextFunctions.DrawTextWithDropShadow(ExtraSTring, AssetContainer.TextScaleSix, vLocation + Position + BarSpeedPosition, Color.White, fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
			}
			else
			{
				TextFunctions.DrawTextWithDropShadow(ExtraSTring, AssetContainer.TextScaleSix, vLocation + Position + Extra + Extra + Extra, Color.White, fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
			}
		}
		if (DrawUIBars)
		{
			if (FlagSettings.UseNewSiegeTowerPurchaseLayout)
			{
				Position.Y -= 25f;
				Position.X += 180f;
			}
			else
			{
				Position.Y += 30f;
			}
			BarBG.Draw(pointspritebatch, AssetContainer.SpriteSheet, Position, BarBGVscale);
			powerUiBars.DrawHeroStatBarsMain(pointspritebatch, Position);
		}
	}
}
