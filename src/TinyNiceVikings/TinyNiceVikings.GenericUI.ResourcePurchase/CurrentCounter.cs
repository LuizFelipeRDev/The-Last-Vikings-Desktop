using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.GenericUI.ResourcePurchase;

internal class CurrentCounter : GameObject
{
	private string NumbersString;

	public CurrentCounter(LootType loottype, int Cost, int CurrentHeldResource, float _Scale)
	{
		if (loottype == LootType.None)
		{
			bActive = false;
		}
		else
		{
			bActive = true;
		}
		NumbersString = CurrentHeldResource + "/" + Cost;
		Vector2 vector = SpringFontUtil.MeasureString(NumbersString, AssetContainer.PixelFont);
		scale = AssetContainer.TextBoxTextSize;
		float num = 22f;
		if (vector.X > num)
		{
			if (CurrentHeldResource >= Cost)
			{
				NumbersString = ">";
			}
			else
			{
				NumbersString = "<";
			}
			NumbersString += Cost;
			vector = SpringFontUtil.MeasureString(NumbersString, AssetContainer.PixelFont);
			if (vector.X > num)
			{
				scale *= num / vector.X;
			}
		}
		if (CurrentHeldResource >= Cost)
		{
			SetAllColours(ColourData.MainGreen);
		}
		else
		{
			SetAllColours(ColourData.GreyTextColour);
		}
		vLocation = new Vector2(-5f * _Scale, -3f * scale * Sengine.ScreenRatioUpwardsMultiplier.Y);
	}

	public void UpdateCurrentCounter()
	{
	}

	public void DrawCurrentCounter(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (bActive)
		{
			TextFunctions.DrawTextWithDropShadow(NumbersString, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
	}
}
