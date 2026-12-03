using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.EventResults;

internal class ScoreSummary
{
	private GameObject gameobject;

	private string NewPoints;

	private string Description;

	private string TotalScore;

	private GameObject ClrOb;

	public ScoreSummary(Player player)
	{
		gameobject = new GameObject();
		gameobject.vLocation = new Vector2(512f, 160f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		gameobject.SetAllColours(ColourData.GoldTextColour);
		NewPoints = Localization.GetText(1547) + player.livestats.ScoreLastEventRun;
		Description = Localization.GetText(1548);
		TotalScore = Localization.GetText(1549) + player.worldbossstatus.getScore(player.livestats.EventID_LastSTarted);
		ClrOb = new GameObject();
		ClrOb.SetAllColours(ColourData.MainGreen);
	}

	public void UpdateScoreSummary(float DeltaTime)
	{
		ClrOb.AlphaCycle(0.5f, 1f, 0.5f);
		ClrOb.UpdateColours(DeltaTime);
	}

	public void DrawScoreSummary(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawJustifiedText(NewPoints, AssetContainer.TextScaleFour, gameobject.vLocation + Offset, gameobject.GetColour(), 1f, AssetContainer.RevisedPixelFont, pointspritebatch);
		Vector2 vector = new Vector2(0f, 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		TextFunctions.DrawJustifiedText(Description, AssetContainer.TextBoxTextSize, gameobject.vLocation + Offset + vector, gameobject.GetColour(), 1f, AssetContainer.RevisedPixelFont, pointspritebatch);
		vector.Y += Sengine.ScreenRatioUpwardsMultiplier.Y * 40f;
		TextFunctions.DrawJustifiedText(TotalScore, AssetContainer.TextScaleFour, gameobject.vLocation + Offset + vector, ClrOb.GetColour(), 1f, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}
