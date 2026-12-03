using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.EventResults;

internal class EventResultsContents
{
	private GameObject Heading;

	private TokensSection tokensection;

	private ScoreSummary scoresummary;

	public EventResultsContents(Player player)
	{
		Heading = new GameObject();
		Heading.scale = AssetContainer.TextScaleFive;
		Heading.vLocation = new Vector2(512f, 100f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		Heading.SetAllColours(ColourData.GoldTextColour);
		tokensection = new TokensSection(player);
		scoresummary = new ScoreSummary(player);
	}

	public void UpdateEventResultsContents(float DeltaTime)
	{
		tokensection.UpdateTokensSection(DeltaTime);
		scoresummary.UpdateScoreSummary(DeltaTime);
	}

	public void DrawEventResultsContents(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawJustifiedText("EVENT COMPLETE", AssetContainer.TextScaleFive, Heading.vLocation + Offset, Heading.GetColour(), 1f, AssetContainer.RevisedPixelFont, pointspritebatch);
		tokensection.DrawTokensSection(pointspritebatch, Offset);
		scoresummary.DrawScoreSummary(pointspritebatch, Offset);
	}
}
