using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Dailies.Calendar;
using TinyNiceVikings.TownMenu.Dailies.InternetMessage;

namespace TinyNiceVikings.TownMenu.Dailies;

internal class DailiesManager
{
	private DailiesFrame dailiesframe;

	private LerpHandler_Float lerper;

	private CalendarManager calendarmanager;

	private Vector2 Offset;

	private bool HasServerTime;

	private bool Exiting;

	private NoInternetManager nointernet;

	private UITextButton backbutton;

	private LerpHandler_Float BBLerper;

	public DailiesManager(Player player)
	{
		SetUp(player);
	}

	private void SetUp(Player player)
	{
		player.checkInSystem.CheckForNewDay(player);
		Game1.timemanager.GetDateTimeNow(out HasServerTime);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
		if (!HasServerTime)
		{
			nointernet = new NoInternetManager();
		}
		else
		{
			dailiesframe = new DailiesFrame();
			calendarmanager = new CalendarManager(player);
		}
		backbutton = ButtonGetter.GetBackButton();
		if (BBLerper == null)
		{
			BBLerper = new LerpHandler_Float();
			BBLerper.SetLerp(SetStartingSize: true, -300f, 0f, 3f);
		}
		if (TownShortcut_OverrideManager.ForceOpenThisSubMenu == SHOPTYPE.DailyCheckIn)
		{
			TownShortcut_OverrideManager.ForceOpenThisSubMenu = SHOPTYPE.None;
		}
	}

	public bool UpdateDailiesManager(float DeltaTime, Player player)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(lerper.Value, 0f);
		BBLerper.UpdateLerpHandler(DeltaTime);
		if (!HasServerTime && nointernet.UpdatNoInternetManager(player, DeltaTime))
		{
			SetUp(player);
		}
		if (HasServerTime)
		{
			calendarmanager.UpdateCalendarManager(DeltaTime, player);
		}
		if (BBLerper.Value == 0f && (backbutton.IsClicked(player.player.touchinput, new Vector2(-50f, 0f)) || player.inputmap.BackTapped))
		{
			player.inputmap.ConsumBackButton();
			Exit();
		}
		if (Exiting && BBLerper.Value <= -300f)
		{
			result = true;
		}
		return result;
	}

	private void Exit()
	{
		if (!Exiting)
		{
			if (!HasServerTime)
			{
				nointernet.Exit();
			}
			Exiting = true;
			lerper.SetLerp(SetStartingSize: false, 0f, 1400f, 3f, ForceResetSpeed: true);
			BBLerper.SetLerp(SetStartingSize: false, 0f, -400f, 3f);
		}
	}

	public void DrawDailiesManager(SpriteBatch pointspritebatch)
	{
		backbutton.DrawButton(pointspritebatch, new Vector2(BBLerper.Value - 50f, 0f));
		if (!HasServerTime)
		{
			nointernet.DrawNoInternetManager(pointspritebatch);
		}
		else
		{
			calendarmanager.DrawCalendarManager(pointspritebatch, Offset);
		}
	}
}
