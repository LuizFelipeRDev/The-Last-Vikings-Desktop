using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using Spring.Comms;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Game.Colossus;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.Game.TownAttackIcon;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.LandBattles.LandBattleTutorials;
using TinyNiceVikings.Network;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.Pier;
using TinyNiceVikings.TownMenu.RoutePicker.Mercenaries;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu.RoutePicker;

internal class RouteSelectionManager
{
	internal static bool EventIconIsAvailable;

	private ExitButton exitbutton;

	internal static bool IsGuardianSpecialStarrt = false;

	private static int SelectedStartingTownIndexFromMapScreen;

	internal static int SelectedWaveFromMapScreen;

	internal static bool SkipThisIconFromSpawning;

	internal static bool BlockStartingSeaBattle;

	internal static bool BlockStartingLandBattle;

	internal static Route currentlyselectedRoute;

	internal static bool BlockFirstTownSoGuardianIsHit;

	internal static int CurrentWave;

	internal static bool SelectedIconIsGuardian = false;

	private List<RouteIcon> routeicons;

	private static float XOffsetFromCanter = 250f;

	private static float YStart;

	private static float YGap = 150f;

	private float EndTimer;

	private bool Exited;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	private bool GettingReadyForMercenaries;

	private MercenariesManager mercenariesmanager;

	private bool Exiting;

	private readonly List<KeyboardFocusTarget> focusTargets = new List<KeyboardFocusTarget>();

	public bool ExitingBackToPierView;

	public RouteSelectionManager(Player player, ref EventHolder eventholder)
	{
		LandTutorialChecker.RrsetAtBattleStart(player);
		CurrentEventStaticHolder.RefreshActiveTimings();
		eventholder = new EventHolder();
		if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
		{
			eventholder.SetUpOnlineEvent(CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true));
		}
		ColosusManager.ResetColosus();
		if (!EventHolder.EventHasBeenSet)
		{
			PersistentNetworkManager.GetEvent = true;
		}
		Game1.timemanager.SmartForceGetTimeFromServer();
		player.checkInSystem.CheckForNewDay(player);
		player.pvp_ticketsystem.ActivateRouteIconView(player);
		ExitingBackToPierView = false;
		exitbutton = new ExitButton();
		RouteActivationFlags.SetFlags(player);
		YStart = 150f * Sengine.ScreenRationReductionMultiplier.Y;
		GettingReadyForMercenaries = false;
		Exited = false;
		Exiting = false;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
		routeicons = new List<RouteIcon>();
		RouteIcon routeIcon = new RouteIcon(Route.MultiPlayer, player);
		routeIcon.vLocation = new Vector2(Sengine.ReferenceScreenRes.X * 0.5f - ((float)routeIcon.DrawRect.Width * SceneData.PixelScale * 0.5f + SceneData.PixelScale), YStart + (float)routeIcon.DrawRect.Height * routeIcon.scale * 0.5f);
		routeicons.Add(routeIcon);
		routeIcon = new RouteIcon(Route.WorldBoss, player);
		routeIcon.vLocation = new Vector2(Sengine.ReferenceScreenRes.X * 0.5f - ((float)routeIcon.DrawRect.Width * SceneData.PixelScale * 0.5f + SceneData.PixelScale), YStart + (2f * SceneData.PixelScale + (float)routeIcon.DrawRect.Height * routeIcon.scale * 1f * Sengine.ScreenRatioUpwardsMultiplier.Y));
		routeIcon.vLocation.Y += (float)routeIcon.DrawRect.Height * routeIcon.scale * 0.5f;
		routeicons.Add(routeIcon);
		float num = 0f;
		float num2 = ((Sengine.ScreenRatioUpwardsMultiplier.Y != 1f) ? (Sengine.ScreenRatioUpwardsMultiplier.Y * SceneData.PixelScale * 4f) : 0f);
		for (int i = 0; i < 3; routeicons.Add(routeIcon), i++)
		{
			routeIcon = new RouteIcon((Route)i, player);
			switch (i)
			{
			case 0:
				routeIcon.vLocation = new Vector2(Sengine.ReferenceScreenRes.X * 0.5f + ((float)routeIcon.DrawRect.Width * SceneData.PixelScale * 0.5f + SceneData.PixelScale), YStart + (float)routeIcon.DrawRect.Height * routeIcon.scale * 0.5f);
				routeIcon.vLocation.Y -= num2;
				continue;
			case 1:
				if (FlagSettings.BlockDailies)
				{
					routeIcon.vLocation = new Vector2(Sengine.ReferenceScreenRes.X * 0.5f + ((float)routeIcon.DrawRect.Width * SceneData.PixelScale * 0.5f + SceneData.PixelScale), YStart + (2f * SceneData.PixelScale + (float)routeIcon.DrawRect.Height * routeIcon.scale * 1f * Sengine.ScreenRatioUpwardsMultiplier.Y));
					num = (float)routeIcon.DrawRect.Height * routeIcon.scale * 0.5f;
					routeIcon.vLocation.Y += num;
					routeIcon.vLocation.Y -= num2;
					continue;
				}
				break;
			}
			switch (i)
			{
			case 1:
				routeIcon.vLocation = new Vector2(Sengine.ReferenceScreenRes.X * 0.5f + ((float)routeIcon.DrawRect.Width * SceneData.PixelScale * 0.5f + SceneData.PixelScale), YStart + (2f * SceneData.PixelScale + (float)routeIcon.DrawRect.Height * routeIcon.scale * 1f * Sengine.ScreenRatioUpwardsMultiplier.Y));
				num = (float)routeIcon.DrawRect.Height * routeIcon.scale * 0.5f;
				routeIcon.vLocation.Y += num;
				routeIcon.vLocation.Y -= num2;
				break;
			case 2:
				routeIcon.vLocation = new Vector2(Sengine.ReferenceScreenRes.X * 0.5f + ((float)routeIcon.DrawRect.Width * SceneData.PixelScale * 0.5f + SceneData.PixelScale), YStart + (4f * SceneData.PixelScale + (float)routeIcon.DrawRect.Height * routeIcon.scale * 2f * Sengine.ScreenRatioUpwardsMultiplier.Y));
				routeIcon.vLocation.Y += num;
				routeIcon.vLocation.Y -= num2;
				routeicons.Add(routeIcon);
				routeIcon = new RouteIcon(Route.Mercenaries, player);
				routeIcon.vLocation = new Vector2(Sengine.ReferenceScreenRes.X * 0.5f + ((float)routeIcon.DrawRect.Width * SceneData.PixelScale * 0.5f + SceneData.PixelScale), YStart + (6f * SceneData.PixelScale + (float)routeIcon.DrawRect.Height * routeIcon.scale * 3f * Sengine.ScreenRatioUpwardsMultiplier.Y));
				routeIcon.vLocation.Y += num;
				routeIcon.vLocation.Y -= num2;
				break;
			}
		}
		for (int j = 0; j < routeicons.Count; j++)
		{
			routeicons[j].vLocation.X -= 60f;
		}
		if (FlagSettings.BlockMissionsSystem && FlagSettings.BlockDailies)
		{
			Vector2 vLocation = Vector2.Zero;
			for (int k = 0; k < routeicons.Count; k++)
			{
				if (routeicons[k].route == Route.SinglePlayerGame)
				{
					vLocation = routeicons[k].vLocation;
					vLocation.Y += routeicons[k].scale * (float)routeicons[k].DrawRect.Height * Sengine.ScreenRatioUpwardsMultiplier.Y;
					vLocation.Y += 2f * SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y;
				}
				if (routeicons[k].route == Route.DailyCI)
				{
				}
				if (routeicons[k].route == Route.Mercenaries)
				{
					routeicons[k].vLocation = vLocation;
				}
			}
		}
		if (FlagSettings.BlockMissionsSystem && !FlagSettings.BlockDailies)
		{
			Vector2 vLocation2 = Vector2.Zero;
			Vector2 vLocation3 = Vector2.Zero;
			int index = 0;
			for (int l = 0; l < routeicons.Count; l++)
			{
				if (routeicons[l].route == Route.Mission02)
				{
					vLocation3 = routeicons[l].vLocation;
				}
				if (routeicons[l].route == Route.DailyCI)
				{
					vLocation2 = routeicons[l].vLocation;
					index = l;
				}
				if (routeicons[l].route == Route.Mercenaries)
				{
					routeicons[l].vLocation = vLocation2;
				}
			}
			routeicons[index].vLocation = vLocation3;
		}
		if (player.stats.TotalRaidsAttempted == 0L || TownTutorialManager.activetowntutorial == ActiveTownTutorial.GoToFirstLandBattle)
		{
			routeicons[2].ActivateTapReminder();
			routeicons[0].SetDarkness();
			routeicons[3].SetDarkness();
			routeicons[5].SetDarkness();
			routeicons[0].IsDisabled = true;
			routeicons[3].IsDisabled = true;
			routeicons[5].IsDisabled = true;
		}
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowBarry)
		{
			if (player.inventory.Gipc() >= 350)
			{
				routeicons[5].ActivateTapReminder();
				routeicons[0].SetDarkness();
				routeicons[2].SetDarkness();
				routeicons[3].SetDarkness();
				routeicons[2].IsDisabled = true;
				routeicons[0].IsDisabled = true;
				routeicons[3].IsDisabled = true;
			}
			else
			{
				TownTutorialManager.activetowntutorial = ActiveTownTutorial.None;
			}
		}
	}

	internal static int GetIndexForTown()
	{
		return SelectedStartingTownIndexFromMapScreen;
	}

	internal static void SetIndexForTown(int newValue)
	{
		TownAttackIcon_O.LatestTownToSpawnFromTownIcons = (TownName)newValue;
		SelectedStartingTownIndexFromMapScreen = newValue;
	}

	public bool UpdateRouteSelectionManager(float DeltaTime, TouchInput touchinput, Player player, ref bool ForceNextState, PierBoatManager boatmanager, out bool ForceToFaceBookSignIn, EventHolder eventholder)
	{
		bool result = false;
		ForceToFaceBookSignIn = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(lerper.Value, 0f);
		RegisterKeyboardFocus(player);
		for (int i = 0; i < routeicons.Count; i++)
		{
			bool flag = routeicons[i].UpdateRouteIcon(DeltaTime, touchinput, Offset, player, ref ForceNextState, eventholder);
			if (TownShortcut_OverrideManager.ForceOpenThisSubMenu == SHOPTYPE.DailyCheckIn)
			{
				flag = false;
				if (routeicons[i].route == Route.DailyCI && Offset.X == 0f)
				{
					flag = true;
				}
			}
			if (!flag || !FlagSettings.BlockRoutes || i == 3 || i == 4)
			{
			}
			if (!flag || Exiting)
			{
				continue;
			}
			currentlyselectedRoute = routeicons[i].route;
			bool flag2 = true;
			if (routeicons[i].route == Route.Mercenaries)
			{
				flag2 = false;
				if (GhostMerchantDesktopRules.IsAvailable(player))
				{
					if (!FlagSettings.UseNewGacha)
					{
						PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.Mercenaries);
					}
					GettingReadyForMercenaries = true;
					mercenariesmanager = new MercenariesManager();
					player.annalyicsSaveFlags.ClickedGhostShipShortCut();
				}
			}
			else if (routeicons[i].route == Route.DailyCI)
			{
				if (!player.checkInSystem.AllowTreasureTracker(player))
				{
					flag2 = false;
				}
			}
			else if (routeicons[i].route == Route.MultiPlayer)
			{
				flag2 = false;
				if (player.pvp_ticketsystem.IsReadyForBattle && player.stats.PVPIsUnlocked)
				{
					flag2 = true;
				}
				else if (player.stats.PVPIsUnlocked)
				{
					if (!player.socialData.HasPixonaID && !player.pvp_ticketsystem.IsNotReadyForBattleDueToError)
					{
						ForceToFaceBookSignIn = true;
						if (!SpringCommManager.Singleton.IsSessionConnected)
						{
							flag2 = false;
						}
					}
					else if (!player.pvp_ticketsystem.IsNotReadyForBattleDueToError)
					{
					}
				}
			}
			else if (routeicons[i].route == Route.SinglePlayerGame)
			{
				player.annalyicsSaveFlags.TappedRouteSelection(player);
			}
			else if (routeicons[i].route == Route.WorldBoss)
			{
				if (FlagSettings.IsShowingComingSoonOnEvents)
				{
					flag2 = false;
				}
				else if (!player.socialData.HasPixonaID)
				{
					ForceToFaceBookSignIn = true;
					if (!SpringCommManager.Singleton.IsSessionConnected)
					{
						flag2 = false;
					}
				}
				else if (!CurrentEventStaticHolder.IsServerTime)
				{
					flag2 = false;
				}
				else if (!CurrentEventStaticHolder.HasCurrentlyActiveEvent && !CurrentEventStaticHolder.HasEventInTheFuture && !CurrentEventStaticHolder.HasEventInThePast)
				{
					flag2 = false;
				}
			}
			if (flag2)
			{
				RaidCharacterManager.ResetAtStartOfRaid();
				routeicons[i].SelectedThisRoute();
				Exiting = true;
				lerper.SetLerp(SetStartingSize: false, 0f, 1024f, 3f, ForceResetSpeed: true);
				exitbutton.LerpOff();
			}
		}
		bool flag3 = exitbutton.UpdateExitButton(DeltaTime, player, GettingReadyForMercenaries);
		if (flag3 && !Exiting)
		{
			Exiting = true;
			ShortCutmanager.CancelledRaid();
			ExitingBackToPierView = true;
			lerper.SetLerp(SetStartingSize: false, 0f, 1024f, 3f, ForceResetSpeed: true);
			boatmanager.ReturnToPort();
		}
		if (GettingReadyForMercenaries)
		{
			bool PlayerConfirmedPurchase;
			bool flag4 = mercenariesmanager.UpdateMercenariesManager(out PlayerConfirmedPurchase);
			if (flag4 && !PlayerConfirmedPurchase)
			{
				GettingReadyForMercenaries = false;
			}
			else if (flag4)
			{
				GettingReadyForMercenaries = false;
				for (int j = 0; j < routeicons.Count; j++)
				{
					if (routeicons[j].route == Route.Mercenaries)
					{
						routeicons[j].SelectedThisRoute();
					}
				}
				Exiting = true;
				lerper.SetLerp(SetStartingSize: false, 0f, 1024f, 3f, ForceResetSpeed: true);
				exitbutton.LerpOff();
			}
		}
		if (Exiting && !Exited)
		{
			float num = 2f;
			if (flag3)
			{
				num = 0.6f;
			}
			EndTimer += DeltaTime;
			if (EndTimer > num || (EndTimer > 0.2f && touchinput.MultiTouchTapArray[0].X >= 0f))
			{
				result = true;
				Exited = true;
			}
		}
		return result;
	}

	private void RegisterKeyboardFocus(Player player)
	{
		focusTargets.Clear();
		bool canFocus = !Exiting && !GettingReadyForMercenaries && Offset.X == 0f && TownShortcut_OverrideManager.ForceOpenThisSubMenu != SHOPTYPE.DailyCheckIn;
		if (canFocus)
		{
			for (int i = 0; i < routeicons.Count; i++)
			{
				RouteIcon icon = routeicons[i];
				if (!icon.IsFocusable)
				{
					continue;
				}
				Vector2 center = icon.vLocation;
				Vector2 size = new Vector2(icon.DrawRect.Width * icon.scale, icon.DrawRect.Height * icon.scale * Sengine.ScreenRatioUpwardsMultiplier.Y);
				focusTargets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.MakeScreenRect(center, size), center, useReleaseTap: false, useMultiTouchTap: true));
			}
			UITextButton backButton = exitbutton.BackButton;
			if (exitbutton.IsOnScreen && backButton != null && backButton.bActive)
			{
				focusTargets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.GetButtonScreenRect(backButton, Vector2.Zero), backButton.vLocation, useReleaseTap: true, useMultiTouchTap: false));
			}
		}
		KeyboardFocusManager.UpdatePanel("RoutePicker", player, focusTargets);
	}

	public void DrawRouteSelectionManager(SpriteBatch pointspriteatch, Player player)
	{
		if (TownShortcut_OverrideManager.ForceOpenThisSubMenu == SHOPTYPE.DailyCheckIn)
		{
			return;
		}
		for (int i = 0; i < routeicons.Count; i++)
		{
			float num = 1f;
			if (i < 2)
			{
				num = -1f;
			}
			routeicons[i].DrawRouteIcon(pointspriteatch, Offset * num, player);
		}
		exitbutton.DrawExitButton(pointspriteatch);
		if (GettingReadyForMercenaries)
		{
			mercenariesmanager.DrawMercenariesManager();
		}
	}
}
