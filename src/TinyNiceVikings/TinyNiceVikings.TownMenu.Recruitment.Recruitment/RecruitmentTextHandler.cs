using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Recruitment.Recruitment;

internal class RecruitmentTextHandler
{
	private Color GreyBrown;

	private int SeatsInBoat;

	private Vector2 LocationOfBoatCounterHeading;

	private Vector2 LocationForArmyString;

	private int ARmySize;

	private Color GoldClr;

	public int finalArmySize;

	public RecruitmentTextHandler(Player player, Vector2 FramePositionY, float CenterOfMainPanel)
	{
		GreyBrown = new Color(ColourData.GreyBrownTextColour.X, ColourData.GreyBrownTextColour.Y, ColourData.GreyBrownTextColour.Z);
		PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
		SeatsInBoat = mostRecentlySelectedBoatData.SeatsBuilt;
		if (player.stats.LandBattlesWon > 0)
		{
			int numberOfTroopsThatCanBeDeployed = player.siegetowerstatus.GetNumberOfTroopsThatCanBeDeployed();
			if (numberOfTroopsThatCanBeDeployed > SeatsInBoat)
			{
				SeatsInBoat = numberOfTroopsThatCanBeDeployed;
			}
		}
		LocationOfBoatCounterHeading = new Vector2(CenterOfMainPanel, FramePositionY.Y + 110f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		GoldClr = new Color(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
		ARmySize = player.playerarmy.getCurrentTotalUnitsInBaseCamp();
		LocationForArmyString = LocationOfBoatCounterHeading;
		LocationForArmyString.Y += 70f * Sengine.UltraWideSreenUpwardsMultiplier;
		finalArmySize = ARmySize - (RaidCharacterManager.ArmyUnitsAtStartOfBattle - RaidCharacterManager.ArmyUnitsAlive);
	}

	public void UpdateRecruitmentTextHandler(PopOutVikingManager popoutvikingmanager, Player player)
	{
		if (finalArmySize < 0)
		{
			finalArmySize = 0;
			return;
		}
		ARmySize = player.playerarmy.getCurrentTotalUnitsInBaseCamp();
		finalArmySize = ARmySize - (RaidCharacterManager.ArmyUnitsAtStartOfBattle - RaidCharacterManager.ArmyUnitsAlive);
		finalArmySize += popoutvikingmanager.GuysWalkingAroundWaitingToBeConvertedInToPlayerUnits;
	}

	public void DrawRecruitmentTextHandler(SpriteBatch pointspritebatch, Vector2 Offset, Player player)
	{
		TextFunctions.DrawJustifiedText(Localization.GetText(1567) + SeatsInBoat, AssetContainer.TextBoxTextSize, LocationOfBoatCounterHeading + Offset, GreyBrown, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText(Localization.GetText(1568) + finalArmySize, AssetContainer.TextBoxTextSize, LocationForArmyString + Offset, GoldClr, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
	}
}
