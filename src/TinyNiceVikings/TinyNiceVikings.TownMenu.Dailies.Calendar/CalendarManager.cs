using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GachaRevealScreen;

namespace TinyNiceVikings.TownMenu.Dailies.Calendar;

internal class CalendarManager
{
	private List<CalendarEntry> callendarentries;

	private mainHeading mainheading;

	private NextRewardTimer nextrewardtimer;

	private bool Claimed;

	private GachaRevealManager gacharevealmanager;

	private bool ShowGacha;

	public CalendarManager(Player player)
	{
		nextrewardtimer = new NextRewardTimer();
		callendarentries = new List<CalendarEntry>();
		for (int i = 0; i < 28; i++)
		{
			CalendarEntry item = new CalendarEntry(i, player.checkInSystem.ConsecutiveDaysCheckedIn % 28, player);
			callendarentries.Add(item);
		}
		mainheading = new mainHeading();
		if (!player.checkInSystem.HasClaimedDailyToday)
		{
			GachaPair gcor = player.checkInSystem.getdaily(player.checkInSystem.ConsecutiveDaysCheckedIn);
			if (player.checkInSystem.ConfirmGachaPair(ref gcor, player))
			{
				gacharevealmanager = new GachaRevealManager(gcor, player, _WillUseLerper: true, 0f, GachaLocation.Daily);
				ShowGacha = true;
			}
		}
	}

	public void UpdateCalendarManager(float DeltaTime, Player player)
	{
		if (ShowGacha)
		{
			bool flag = gacharevealmanager.UpdateGachaRevealManager(DeltaTime, player);
			player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
			if (flag)
			{
				ShowGacha = false;
			}
		}
		if (!ShowGacha)
		{
			for (int i = 0; i < callendarentries.Count; i++)
			{
				callendarentries[i].UpdateCalendarEntry(DeltaTime);
			}
			nextrewardtimer.UpdateNextRewardTimer();
			Claimed = player.checkInSystem.HasClaimedDailyToday;
		}
	}

	public void DrawCalendarManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (ShowGacha)
		{
			gacharevealmanager.DrawGachaRevealManager(pointspritebatch);
			return;
		}
		mainheading.DrawmainHeading(pointspritebatch, Offset);
		nextrewardtimer.DrawNextRewardTimer(Offset, pointspritebatch);
		for (int i = 0; i < callendarentries.Count; i++)
		{
			callendarentries[i].DrawCalendarEntry(Offset, pointspritebatch);
		}
	}
}
