using System;
using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.MerchantShop;

internal class CountDown
{
	private DateTime starttime;

	private string Text = " ";

	private bool IsWait;

	public CountDown(DateTime _starttime)
	{
		starttime = _starttime;
	}

	public CountDown()
	{
		IsWait = true;
	}

	public void UpdateCountDown()
	{
		if (!IsWait)
		{
			Text = TimeUtils.GetDifferenceInTimeAsString_TwoPrimeDigitOnly(starttime, Game1.timemanager.GetDateTimeNow(out var _));
		}
	}

	public void DrawCountDown(Vector2 Offset)
	{
		if (IsWait)
		{
			TextFunctions.DrawJustifiedText("MORE", 3f, Offset + new Vector2(0f, -10f * Sengine.ScreenRatioUpwardsMultiplier.Y), Color.Goldenrod, 1f, AssetContainer.RevisedPixelFont, AssetContainer.pointspritebatch, DrawWithDropShadow: true);
			TextFunctions.DrawJustifiedText("SOON", 3f, Offset + new Vector2(0f, 10f * Sengine.ScreenRatioUpwardsMultiplier.Y), Color.Goldenrod, 1f, AssetContainer.RevisedPixelFont, AssetContainer.pointspritebatch, DrawWithDropShadow: true);
		}
		else
		{
			TextFunctions.DrawJustifiedText("WEEK", 3f, Offset + new Vector2(0f, -20f * Sengine.ScreenRatioUpwardsMultiplier.Y), Color.Goldenrod, 1f, AssetContainer.RevisedPixelFont, AssetContainer.pointspritebatch, DrawWithDropShadow: true);
			TextFunctions.DrawJustifiedText("ENDS", 3f, Offset + new Vector2(0f, 0f * Sengine.ScreenRatioUpwardsMultiplier.Y), Color.Goldenrod, 1f, AssetContainer.RevisedPixelFont, AssetContainer.pointspritebatch, DrawWithDropShadow: true);
			TextFunctions.DrawJustifiedText("ONLY", 3f, Offset + new Vector2(0f, 20f * Sengine.ScreenRatioUpwardsMultiplier.Y), Color.Goldenrod, 1f, AssetContainer.RevisedPixelFont, AssetContainer.pointspritebatch, DrawWithDropShadow: true);
		}
	}
}
