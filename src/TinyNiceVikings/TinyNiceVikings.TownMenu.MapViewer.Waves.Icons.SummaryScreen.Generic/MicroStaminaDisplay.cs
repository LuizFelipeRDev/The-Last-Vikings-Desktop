using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;

internal class MicroStaminaDisplay
{
	private GameObject StaminaNugget;

	private string TextToDraw;

	private GameObject TextObj;

	private GameObject bground;

	private Vector2 bgroundvscale;

	private int StaminaCost;

	public MicroStaminaDisplay(int Stamina, Player player)
	{
		StaminaCost = Stamina;
		StaminaNugget = new GameObject();
		StaminaNugget.DrawRect = StaminaFilling.StaminaDrawRect;
		StaminaNugget.scale = 3f;
		StaminaNugget.SetDrawOriginToCentre();
		TextToDraw = "x" + Stamina;
		TextObj = new GameObject();
		TextObj.SetAllColours(ColourData.MainGreen);
		TextObj.vLocation.X = 8f;
		TextObj.vLocation.Y = -14f;
		TextObj.scale = AssetContainer.TextScaleFour;
		bground = new GameObject();
		bground.DrawRect = Game1.WHitePixelRect;
		bground.SetDrawOriginToCentre();
		bground.SetAllColours(ColourData.StandardDarkBGCenter);
		bgroundvscale = new Vector2(60f, 65f);
		if (player.stam.GetCurrentStamina(QuickGet: true) < Stamina)
		{
			StaminaNugget.DrawRect.X -= 6;
			TextObj.SetAllColours(ColourData.MainRed);
		}
	}

	public void UpdateMicroStaminaDisplay(float DeltaTime)
	{
	}

	public void DrawMicroStaminaDisplay(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.X += 25f;
		bground.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, bgroundvscale);
		TextFunctions.DrawJustifiedText(Localization.GetText(2096), AssetContainer.TextScaleTwo, Offset + new Vector2(0f, -24f), TextObj.GetColour(), 1f, AssetContainer.PixelFont, pointspritebatch);
		TextFunctions.DrawJustifiedText(Localization.GetText(1569), AssetContainer.TextScaleTwo, Offset + new Vector2(0f, -10f), TextObj.GetColour(), 1f, AssetContainer.PixelFont, pointspritebatch);
		if (StaminaCost < 10)
		{
			Offset.X -= 18f;
		}
		else
		{
			Offset.X -= 22f;
		}
		Offset.Y += 13f;
		StaminaNugget.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		Offset.X += 4f;
		TextFunctions.DrawTextWithDropShadow(TextToDraw, TextObj.scale, TextObj.vLocation + Offset, TextObj.GetColour(), TextObj.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false, ConvertToUpper: false, 0f, 0);
	}
}
