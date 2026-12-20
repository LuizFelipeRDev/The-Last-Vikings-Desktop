using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.TownMenu.TextBoxBuutons;

namespace TinyNiceVikings.TownMenu.RoutePicker;

internal class RouteIcon : GameObject
{
	private RouteIconTextHandler routeicontexthandler;

	public Route route;

	private bool Selected;

	private float SelectedTimer;

	private static LerpHandler_Float lerper;

	private static bool SelectedLerperActive;

	private bool DeselectIconAfterLerpBack;

	public bool IsDisabled;

	internal bool IsFocusable => !DoNotDraw && !IsDisabled;

	private bool DoNotDraw;

	private bool IsDark;

	private TapReminder tapreminder;

	private bool UsingTapreminder;

	public RouteIcon(Route _route, Player player)
	{
		UsingTapreminder = false;
		IsDark = false;
		DoNotDraw = false;
		if (lerper == null)
		{
			lerper = new LerpHandler_Float();
		}
		SelectedLerperActive = false;
		lerper.SetLerp(SetStartingSize: true, 0f, 0f, 1f);
		route = _route;
		SelectedTimer = 0f;
		DrawRect = IconData.GetIconBaseRect(route);
		if (!player.pvp_ticketsystem.IsReadyForBattle && route == Route.MultiPlayer)
		{
			DrawRect = IconData.LockedPVPRect;
		}
		IsDisabled = false;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		routeicontexthandler = new RouteIconTextHandler(route, player);
		Selected = false;
		switch (route)
		{
		case Route.SinglePlayerGame:
			if (!RouteActivationFlags.ROUTE1Enabled)
			{
				IsDisabled = true;
			}
			break;
		case Route.DailyCI:
			if (FlagSettings.BlockDailies)
			{
				IsDisabled = true;
				DoNotDraw = true;
			}
			else if (player.trophy_andworldprogress.GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage.Count != 0)
			{
			}
			if (!player.checkInSystem.AllowTreasureTracker(player))
			{
				DoNotDraw = true;
			}
			if (IsDisabled)
			{
				DrawRect = IconData.LockedPVPRaceRect;
			}
			break;
		case Route.Mission02:
			if (FlagSettings.BlockMissionsSystem)
			{
				IsDisabled = true;
				DoNotDraw = true;
			}
			if (!RouteActivationFlags.Route3Enabled)
			{
				IsDisabled = true;
			}
			break;
		case Route.WorldBoss:
			if (RouteActivationFlags.EVENT_Enabled)
			{
				bool flag = true;
				RouteSelectionManager.EventIconIsAvailable = true;
				if (player.trophy_andworldprogress.trophiesandprogress_FullWave[0].relicstatuses[5].Thisrelicstatus == RELICSTATUS.NOTHELD)
				{
					for (int i = 0; i < 5; i++)
					{
						if (player.trophy_andworldprogress.trophiesandprogress_FullWave[0].relicstatuses[0].Thisrelicstatus == RELICSTATUS.NOTHELD)
						{
							flag = false;
						}
					}
					if (player.stats.LandBattlesWon < 2)
					{
						flag = false;
					}
					RouteSelectionManager.EventIconIsAvailable = flag;
				}
				if (!flag)
				{
					IsDisabled = true;
					DrawRect = IconData.LockedPVPRaceRect;
				}
				else if (player.socialData.HasPixonaID && CurrentEventStaticHolder.IsServerTime && !CurrentEventStaticHolder.HasCurrentlyActiveEvent && !CurrentEventStaticHolder.HasEventInTheFuture && !CurrentEventStaticHolder.HasEventInThePast)
				{
					SetDarkness();
					IsDisabled = true;
				}
				if (player.stats.TotalRaidsAttempted < 3)
				{
					IsDisabled = true;
					DoNotDraw = true;
				}
			}
			else
			{
				IsDisabled = true;
				DoNotDraw = true;
			}
			break;
		case Route.MultiPlayer:
			if (FlagSettings.BlockPVP)
			{
				IsDisabled = true;
				DrawRect = IconData.LockedPVPRect;
			}
			if (!player.stats.PVPIsUnlocked)
			{
				IsDisabled = true;
				DrawRect = IconData.LockedPVPRect;
			}
			if (!RouteActivationFlags.PVPEnabled)
			{
				IsDisabled = true;
				DrawRect = IconData.LockedPVPRect;
			}
			break;
		case Route.Mercenaries:
			if (!RouteActivationFlags.BlackHandEnabled)
			{
				IsDisabled = true;
				DrawRect.X = 0;
				DrawRect.Y = 807;
			}
			break;
		}
		if (IsDisabled && route == Route.MultiPlayer)
		{
		}
	}

	public void ActivateTapReminder()
	{
		UsingTapreminder = true;
		tapreminder = new TapReminder(_IsHold: false, _IsSideWays: true);
	}

	public void SetDarkness()
	{
		float num = 0.5f;
		IsDark = true;
		SetAllColours(fTargetRed * num, fTargetGreen * num, fTargetBlue * num);
		routeicontexthandler.SetDarkness(num);
	}

	public bool UpdateRouteIcon(float DeltaTime, TouchInput touchinput, Vector2 Offset, Player player, ref bool ForceNextStateNow, EventHolder eventholder)
	{
		routeicontexthandler.UpdateRouteIconTextHandler(DeltaTime, player, eventholder);
		bool result = false;
		if (Offset.X == 0f && !IsDisabled && touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			result = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation, scale, DrawRect.Width, DrawRect.Height, touchinput.MultiTouchTapArray[0]);
		}
		if (route == Route.WorldBoss && IsDisabled && (!CurrentEventStaticHolder.IsServerTime || CurrentEventStaticHolder.HasCurrentlyActiveEvent || CurrentEventStaticHolder.HasEventInTheFuture || CurrentEventStaticHolder.HasEventInThePast))
		{
			IsDisabled = false;
			SetAllColours(1f, 1f, 1f);
		}
		if (Selected && !DeselectIconAfterLerpBack)
		{
			AlphaCycle(0.1f, 1f, 0.7f);
			UpdateColours(DeltaTime);
			SelectedTimer += DeltaTime;
			float num = 0.4f;
			if (route == Route.DailyCI || route == Route.Mission02)
			{
				num = 0.15f;
			}
			if (SelectedTimer > num && !SelectedLerperActive)
			{
				SelectedLerperActive = true;
				float num2 = 1024f;
				if (route == Route.WorldBoss || route == Route.MultiPlayer)
				{
					num2 = 0f - num2;
				}
				lerper.SetLerp(SetStartingSize: false, 0f, num2, 2f);
			}
			lerper.UpdateLerpHandler(DeltaTime);
			if (Math.Abs(lerper.Value) > 900f)
			{
				ForceNextStateNow = true;
			}
		}
		if (UsingTapreminder)
		{
			tapreminder.UpdateSCreenSpaceTapReminder(DeltaTime, vLocation + Offset + new Vector2(200f, 20f));
		}
		return result;
	}

	public void SelectedThisRoute()
	{
		Selected = true;
	}

	public void DeselectAfterLerpBack()
	{
		if (Selected)
		{
			DeselectIconAfterLerpBack = true;
		}
	}

	public void DrawRouteIcon(SpriteBatch pointspritebatch, Vector2 Offset, Player player)
	{
		if (DoNotDraw)
		{
			return;
		}
		if (Selected)
		{
			if (DeselectIconAfterLerpBack && Offset == Vector2.Zero)
			{
				Selected = false;
				DeselectIconAfterLerpBack = false;
			}
			Offset = Vector2.Zero;
			Offset.X = lerper.Value;
		}
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		routeicontexthandler.DrawRouteIconTextHandler(pointspritebatch, Offset + vLocation, player, out var SwitchRectangleDueToTimerStateChange, IsDisabled);
		if (SwitchRectangleDueToTimerStateChange)
		{
			DrawRect = IconData.GetIconBaseRect(route);
		}
		if (UsingTapreminder)
		{
			tapreminder.DrawTapReminder(pointspritebatch);
		}
	}
}
