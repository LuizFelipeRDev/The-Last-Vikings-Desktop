using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Dailies.Calendar;

internal class NextRewardTimer : GameObject
{
	private DateTime dateofnextthing;

	private string Text;

	private string TextTwo;

	public NextRewardTimer()
	{
		dateofnextthing = Game1.timemanager.GetDateTimeNow(out var _);
		dateofnextthing = new DateTime(dateofnextthing.Year, dateofnextthing.Month, dateofnextthing.Day);
		dateofnextthing = dateofnextthing.AddDays(1.0);
		scale = AssetContainer.TextScaleFour;
		SetAllColours(ColourData.GoldTextColour);
		vLocation = new Vector2(512f, 80f);
		TextTwo = Localization.GetText(2148);
	}

	public void UpdateNextRewardTimer()
	{
		Text = TimeUtils.GetDifferenceInTimeAsString(dateofnextthing, Game1.timemanager.GetDateTimeNow(out var _));
		Text += Localization.GetText(2149);
	}

	public void DrawNextRewardTimer(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawJustifiedText(Text, scale * Sengine.UltraWideSreenDownardsMultiplier, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		Offset.Y += 30f;
		TextFunctions.DrawJustifiedText(TextTwo, scale * Sengine.UltraWideSreenDownardsMultiplier, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}
