using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.LandS;

internal class TimeRemainingDisp : GameObject
{
	private string TextToDraw;

	private Vector2 ExtraOffset;

	private DateTime DateTimeOfLastBattle;

	private DateTime dateofnextThing;

	public TimeRemainingDisp(RelicStatus relicstatus)
	{
		DateTimeOfLastBattle = new DateTime(relicstatus.TimeThisTownLastBeaten);
		dateofnextThing = new DateTime(relicstatus.TimeThisTownLastBeaten);
		dateofnextThing = dateofnextThing.AddDays(1.0);
		dateofnextThing = new DateTime(dateofnextThing.Year, dateofnextThing.Month, dateofnextThing.Day);
		TextToDraw = "  ";
		SetAllColours(ColourData.GoldTextColour);
		ExtraOffset = new Vector2(-1f, -1f);
		scale = AssetContainer.TextBoxTextSize;
		vLocation.Y = 595f;
	}

	public bool UpdateTimeRemainingDisp()
	{
		bool result = false;
		TextToDraw = TimeUtils.GetDifferenceInTimeAsString(dateofnextThing, Game1.timemanager.GetDateTimeNow(out var WasServerTime));
		if (dateofnextThing < Game1.timemanager.GetDateTimeNow(out WasServerTime))
		{
			result = true;
		}
		if (ExtraOffset.Y < 0f)
		{
			Vector2 vector = SpringFontUtil.MeasureString(TextToDraw, AssetContainer.RevisedPixelFont);
			ExtraOffset.X = vector.X * scale * 0.5f * -1f;
			ExtraOffset.Y = vector.Y * scale * 0.5f;
		}
		return result;
	}

	public void DrawTimeRemainingDisp(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawJustifiedText(Localization.GetText(2085), scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		TextFunctions.DrawTextWithDropShadow(TextToDraw, scale, vLocation + Offset + ExtraOffset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
