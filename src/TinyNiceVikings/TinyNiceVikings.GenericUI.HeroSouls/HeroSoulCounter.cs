using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;

namespace TinyNiceVikings.GenericUI.HeroSouls;

internal class HeroSoulCounter : GameObject
{
	private string TextTo;

	private GameObject textoj;

	private HeroSoulObject herosoul;

	private bool LeftDraw;

	private GameObject NumberOfThings;

	private string NumberOfThingsText;

	public HeroSoulCounter(bool _LeftDraw = true)
	{
		LeftDraw = _LeftDraw;
		DrawRect = new Rectangle(261, 438, 89, 28);
		SetDrawOriginToCentre();
		scale = 3f;
		TextTo = Localization.GetText(420);
		textoj = new GameObject();
		textoj.scale = AssetContainer.TextBoxTextSize;
		textoj.SetAllColours(ColourData.GoldTextColour);
		herosoul = new HeroSoulObject(IsSmallStone: true);
		if (LeftDraw)
		{
			textoj.vLocation = new Vector2(-115f, -30f);
		}
		textoj.vLocation.Y = -40f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		herosoul.vLocation.X = -90f;
		herosoul.vLocation.Y += 9f;
		NumberOfThings = new GameObject();
		NumberOfThings.SetAllColours(ColourData.HeroSoulBlue);
		NumberOfThings.vLocation = new Vector2(-70f, -8f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		NumberOfThingsText = " ";
		float num = SpringFontUtil.MeasureString(TextTo, AssetContainer.RevisedPixelFont).X - SpringFontUtil.MeasureString("Hero Souls", AssetContainer.RevisedPixelFont).X;
		if (num > (float)DrawRect.Width * 0.5f)
		{
			Console.WriteLine("TEXT IS OUT OF THE FRAME");
		}
		textoj.vLocation.X -= num;
	}

	public void UpdateHeroSoulCounter(Player player)
	{
		NumberOfThingsText = player.inventory.GetHeroSouls(QuickGet: true).ToString() ?? "";
	}

	public void DrawHeroSoulCounter(SpriteBatch pointpritebatch, Vector2 Offset)
	{
		Draw(pointpritebatch, AssetContainer.UISheet, Offset);
		if (LeftDraw)
		{
			TextFunctions.DrawTextWithDropShadow(TextTo, scale, textoj.vLocation + Offset + vLocation, textoj.GetColour(), textoj.fAlpha, AssetContainer.RevisedPixelFont, pointpritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
		else
		{
			TextFunctions.DrawJustifiedText(TextTo, textoj.scale, textoj.vLocation + Offset + vLocation, textoj.GetColour(), textoj.fAlpha, AssetContainer.RevisedPixelFont, pointpritebatch);
		}
		herosoul.DrawHeroSoulObject(pointpritebatch, Offset + vLocation);
		TextFunctions.DrawTextWithDropShadow(NumberOfThingsText, scale, NumberOfThings.vLocation + Offset + vLocation, NumberOfThings.GetColour(), NumberOfThings.fAlpha, AssetContainer.RevisedPixelFont, pointpritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
