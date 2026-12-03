using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Dailies.Calendar;

internal class CalendarEntry : GameObject
{
	private GameObject Border;

	private CalendarIcon calendaricon;

	private bool HasBeenActivated;

	private Tick tick;

	private CalendarItemCount calendaritem;

	private DayNumber daynumber;

	public CalendarEntry(int Index, int ConsecutiveDays, Player player)
	{
		daynumber = new DayNumber(Index);
		HasBeenActivated = false;
		GachaPair gachaPair = player.checkInSystem.getdaily(Index);
		calendaricon = new CalendarIcon(gachaPair.loottype, gachaPair.GetGachaType());
		int num = 7;
		float num2 = 90f;
		Border = new GameObject();
		Border.DrawRect = Game1.WHitePixelRect;
		Border.SetDrawOriginToCentre();
		if (ConsecutiveDays < Index)
		{
			Border.SetAllColours(ColourData.PaleGreyTextColourForRouteIcons);
		}
		else
		{
			tick = new Tick();
			HasBeenActivated = true;
			Border.SetAllColours(ColourData.GoldTextColour);
		}
		DrawRect = Game1.WHitePixelRect;
		SetDrawOriginToCentre();
		SetAllColours(ColourData.StandardDarkBGCenter);
		scale = num2;
		Border.scale = num2 + 2f;
		vLocation.X = (float)(Index % num) * (num2 + 2f);
		vLocation.Y = 200f;
		vLocation.Y += num2 * (float)(Index / num) * Sengine.ScreenRatioUpwardsMultiplier.Y;
		vLocation.X += Sengine.ReferenceScreenRes.X * 0.5f - (float)num * 0.5f * (num2 + 2f);
		vLocation.X += scale * 0.5f;
		vLocation.X += 1f;
		calendaritem = new CalendarItemCount(HasBeenActivated, gachaPair.CountOrIndex, HasBeenActivated);
	}

	public void UpdateCalendarEntry(float DeltaTime)
	{
		calendaricon.UpdateIcons(DeltaTime);
	}

	public void DrawCalendarEntry(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		Border.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset + vLocation);
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset);
		calendaricon.DrawCalendarIcon(pointspritebatch, Offset + vLocation);
		if (!HasBeenActivated)
		{
			Draw(pointspritebatch, AssetContainer.SpriteSheet, vLocation + Offset, scale, 0f, DrawInToRectangle: true, DrawRect, fAlpha * 0.6f, Color.Black);
		}
		calendaritem.DrawCalendarItemCount(pointspritebatch, Offset + vLocation);
		if (HasBeenActivated)
		{
			tick.DrawTick(pointspritebatch, Offset + vLocation);
		}
		else
		{
			daynumber.DrawDayNumber(pointspritebatch, Offset + vLocation);
		}
	}
}
