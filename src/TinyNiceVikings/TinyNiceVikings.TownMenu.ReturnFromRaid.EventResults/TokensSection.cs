using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Events.RewardsScreen.Panel;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.EventResults;

internal class TokensSection
{
	private WaveToken wavetoken;

	private string OldToekens;

	private string NewTokens;

	private GameObject TKNTexts;

	public TokensSection(Player player)
	{
		wavetoken = new WaveToken();
		int tKN = player.livestats.GetTKN();
		int tokens = player.worldbossstatus.GetTokens(player.livestats.EventID_LastSTarted);
		NewTokens = "NEW TOKENS EARNED: " + tKN;
		OldToekens = "TOTAL TOKENS NOW HELD: " + tokens;
		if (tokens < tKN)
		{
		}
		TKNTexts = new GameObject();
		TKNTexts.vLocation = new Vector2(512f, 300f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		TKNTexts.SetAllColours(ColourData.GoldTextColour);
	}

	public void UpdateTokensSection(float DeltaTime)
	{
	}

	public void DrawTokensSection(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawJustifiedText("NEW TOKENS EARNED", AssetContainer.TextScaleFive, TKNTexts.vLocation + Offset, TKNTexts.GetColour(), 1f, AssetContainer.RevisedPixelFont, pointspritebatch);
		Vector2 vector = new Vector2(0f, 45f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		wavetoken.DrawWaveToken(pointspritebatch, TKNTexts.vLocation + Offset + vector);
		vector.Y += 50f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		TextFunctions.DrawJustifiedText(NewTokens, AssetContainer.TextScaleFour, TKNTexts.vLocation + Offset + vector, TKNTexts.GetColour(), 1f, AssetContainer.RevisedPixelFont, pointspritebatch);
		vector.Y += 40f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		TextFunctions.DrawJustifiedText(OldToekens, AssetContainer.TextScaleFour, TKNTexts.vLocation + Offset + vector, TKNTexts.GetColour(), 1f, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}
