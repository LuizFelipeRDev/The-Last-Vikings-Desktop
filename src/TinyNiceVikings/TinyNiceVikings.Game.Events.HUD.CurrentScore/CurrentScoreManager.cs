using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.Game.Events.HUD.CurrentScore;

internal class CurrentScoreManager
{
	private GameObject ScoreFrame;

	private GameObject ScoreHeading;

	private GameObject ScoreString;

	private string ScoreHeadString;

	private int CurrentWaveLevel;

	private int Score;

	public CurrentScoreManager(int StartingLevel, Player player, EventHolder eventholder)
	{
		ScoreFrame = new GameObject();
		ScoreFrame.DrawRect = new Rectangle(0, 877, 100, 28);
		ScoreFrame.scale = 3f;
		ScoreFrame.vLocation = new Vector2(0f, 0f);
		ScoreHeading = new GameObject();
		ScoreHeading.SetAllColours(ColourData.GoldTextColour);
		ScoreHeading.scale = AssetContainer.TextBoxTextSize;
		ScoreHeadString = Localization.GetText(2756);
		ScoreHeading.vLocation = new Vector2(10f, 10f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		CurrentWaveLevel = StartingLevel;
		ScoreString = new GameObject();
		ScoreString.SetAllColours(ColourData.MainGreen);
		ScoreString.scale = AssetContainer.TextScaleFour;
		ScoreString.vLocation = ScoreHeading.vLocation + new Vector2(0f, 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		player.livestats.EvLev = StartingLevel;
		player.livestats.EvSubLvl = StartingLevel;
		float helthMult = 10f;
		int baeseAdd = 50;
		float spawnMult = 0.7f;
		float converted_VehicleHealthMultiplier = eventholder.Converted_VehicleHealthMultiplier;
		int converted_vehicleHealthToAdd = eventholder.Converted_vehicleHealthToAdd;
		if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
		{
			helthMult = eventholder.Coverted_WaveBasedMonsterRush_HealthMultiplierPerWave;
			baeseAdd = eventholder.Coverted_WaveBasedMonsterRush_HealthToAddPerWave;
			spawnMult = eventholder.Coverted_WaveBasedMonsterRush_SpawnMultiplierPerWave;
		}
		WaveWrapManager.NewWave_Event(StartingLevel, baeseAdd, helthMult, spawnMult, converted_VehicleHealthMultiplier, converted_vehicleHealthToAdd);
	}

	public void SetNewWave(int _CurrentWaveLevel)
	{
		CurrentWaveLevel = _CurrentWaveLevel;
	}

	public void UpdateCurrentScoreManager(Player player)
	{
		Score = player.livestats.CurrentEventScore;
	}

	public void DrawCurrentScoreManager(SpriteBatch pointspritebatch)
	{
		ScoreFrame.Draw(pointspritebatch, AssetContainer.UISheet);
		TextFunctions.DrawTextWithDropShadow(ScoreHeadString + CurrentWaveLevel, ScoreHeading.scale, ScoreHeading.vLocation + ScoreFrame.vLocation, ScoreHeading.GetColour(), ScoreHeading.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		TextFunctions.DrawTextWithDropShadow(Score.ToString() ?? "", ScoreString.scale, ScoreString.vLocation + ScoreFrame.vLocation, ScoreString.GetColour(), ScoreString.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
