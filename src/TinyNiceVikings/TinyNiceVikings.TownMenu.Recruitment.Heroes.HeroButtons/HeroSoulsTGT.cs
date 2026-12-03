using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.GenericUI.HeroSouls;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroButtons;

internal class HeroSoulsTGT : GameObject
{
	private string TextToWrite;

	private string TextToWriteTwo;

	private HeroSoulObject herosouls;

	private GameObject TextObj;

	private Vector2 Extra;

	public HeroSoulsTGT(int CNT)
	{
		float newTextSize = GameFlags.GetNewTextSize();
		vLocation.X = 25f;
		herosouls = new HeroSoulObject(IsSmallStone: true);
		TextObj = new GameObject();
		TextObj.SetAllColours(ColourData.GreyBrownTextColour);
		TextObj.scale = newTextSize;
		TextToWrite = Localization.GetText(1580);
		TextToWriteTwo = CNT + " HS";
		Extra = new Vector2(0f, 6f);
		TextObj.vLocation.Y = -20f + (80f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier - 80f);
	}

	public void UpdateHeroSoulsTGT(float DeltaTime)
	{
	}

	public void DrawHeroSoulsTGT(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.Y += 20f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		herosouls.SetDrawOriginToCentre();
		herosouls.vLocation.Y = 10f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		herosouls.DrawHeroSoulObject(pointspritebatch, Offset + vLocation);
		Offset.X += 20f;
		Vector2 vector = new Vector2(0f, herosouls.vLocation.Y - 30f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		TextFunctions.DrawTextWithDropShadow(TextToWrite, TextObj.scale, vLocation + Offset + Extra + vector, TextObj.GetColour(), TextObj.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		vector = new Vector2(0f, herosouls.vLocation.Y - 5f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		TextFunctions.DrawTextWithDropShadow(TextToWriteTwo, TextObj.scale, vLocation + Offset + Extra + vector, TextObj.GetColour(), TextObj.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
