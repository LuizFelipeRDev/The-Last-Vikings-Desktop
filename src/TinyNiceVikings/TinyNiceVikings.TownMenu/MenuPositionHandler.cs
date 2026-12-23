using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Camera;
using SEngine.Input;
using TinyNiceVikings.Audio;
using TinyNiceVikings.TownMenu.Pier;
using TinyNiceVikings.TownMenu.QuickLinkMenu;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu;

internal class MenuPositionHandler
{
	internal static bool BlockMenuDrag;

	private bool PlayerIsDragging;

	private bool AutoTransitionActive;

	private static float Tollerance = 50f;

	internal static float LastMenuPosition_WhenShortCutSelected;

	internal static bool UseSHortCutPositionToSetUpHeroPositions;

	internal static float DragXOffsetFromNearestMenuLocation;

	public MenuPositionHandler(TouchInput touchinput)
	{
		touchinput.RegisterSwipesOnReleaseOnly = true;
		PlayerIsDragging = false;
		AutoTransitionActive = false;
		BlockMenuDrag = false;
	}

	public void UpdateMenuPositionHandler(TouchInput touchinput, Player player, float DeltaTime)
	{
		TownShopFocusManager.BeginFrame(menuStateManager.menustate, player, DeltaTime);
		if (TownShortcut_OverrideManager.ForceToThisMenuState != MenuState.None)
		{
			Vector2 screenOriginForThisScreenType = ScreenOriginData.GetScreenOriginForThisScreenType(TownShortcut_OverrideManager.ForceToThisMenuState);
			menuStateManager.menustate = menuStateManager.GetThisStateToSetUpState(TownShortcut_OverrideManager.ForceToThisMenuState);
			TownShortcut_OverrideManager.ForceToThisMenuState = MenuState.None;
			CameraManager.SetCameraPositionWithLerp(new Vector3(screenOriginForThisScreenType.X, screenOriginForThisScreenType.Y, Sengine.TargetWorldOriginandScale.Z), 9f, ResetLerp: false);
			if (Sengine.TargetWorldOriginandScale.X != Sengine.WorldOriginandScale.X)
			{
				LastMenuPosition_WhenShortCutSelected = Sengine.WorldOriginandScale.X;
				UseSHortCutPositionToSetUpHeroPositions = true;
			}
		}
		if (BlockMenuDrag || ShortCutmanager.lastshortcutpressed != SHORTCUT.None)
		{
			return;
		}
		if (touchinput.DragActive)
		{
			DragXOffsetFromNearestMenuLocation = Sengine.TargetWorldOriginandScale.X - ScreenOriginData.GetScreenOriginForThisScreenType(menuStateManager.menustate).X;
		}
		else
		{
			DragXOffsetFromNearestMenuLocation = 0f;
		}
		if (menuStateManager.menustate == MenuState.Title)
		{
			return;
		}
		// The town shortcut list owns the arrow keys, the D-pad and E while it
		// is open, so the town behind it is neither scrolled nor re-focused.
		if (QuickLinkManager.QuickLinkSubMenuIsActive)
		{
			return;
		}
		if (touchinput.SwipeLeft || touchinput.SwipeRight)
		{
		}
		if (!AutoTransitionActive)
		{
			if (TryKeyboardShopActivation(player))
			{
				return;
			}
			if (TryKeyboardMenuNavigation(player))
			{
				return;
			}
			if (touchinput.DragActive && Sengine.WorldOriginandScale.Y > ScreenOriginData.DefaultY - 0.0001f)
			{
				PlayerIsDragging = true;
				CameraManager.SetCameraPositionWithLerp(new Vector3(Sengine.TargetWorldOriginandScale.X - touchinput.DragVectorThisFrame.X, Sengine.TargetWorldOriginandScale.Y, Sengine.TargetWorldOriginandScale.Z), 3f, ResetLerp: false);
			}
			else
			{
				if (AutoTransitionActive || !(Sengine.WorldOriginandScale.Y > ScreenOriginData.DefaultY - 0.0001f) || !PlayerIsDragging)
				{
					return;
				}
				PlayerIsDragging = false;
				Vector2 screenOriginForThisScreenType2 = ScreenOriginData.GetScreenOriginForThisScreenType(menuStateManager.menustate);
				MenuState menuState = menuStateManager.menustate;
				if (menuStateManager.lastmenustate == MenuState.CampFire && MusicManager.CurrentlyPlayingSong == SongTitle.IntroTrack)
				{
					MusicManager.BeginFadeOut(2f, SongTitle.RandomMenu);
				}
				if (Sengine.TargetWorldOriginandScale.X > screenOriginForThisScreenType2.X + Tollerance)
				{
					menuState = GetMenuStateNextToThisOne(MovingRight: true, menuStateManager.menustate);
				}
				else if (Sengine.TargetWorldOriginandScale.X < screenOriginForThisScreenType2.X - Tollerance)
				{
					menuState = GetMenuStateNextToThisOne(MovingRight: false, menuStateManager.menustate);
				}
				GoToMenuState(ApplyMenuRestrictions(menuState, player));
				AutoTransitionActive = true;
			}
		}
		else if (Sengine.WorldOriginandScale == Sengine.TargetWorldOriginandScale)
		{
			AutoTransitionActive = false;
		}
	}

	/// <summary>
	/// E opens the shop currently marked by the keyboard focus. The request is
	/// consumed by the manager that owns that shop, so the normal tutorial and
	/// availability guards keep working.
	/// </summary>
	private bool TryKeyboardShopActivation(Player player)
	{
		if (!PC_KeyState.E_PressedThisFrame)
		{
			return false;
		}
		return TownShopFocusManager.TryRequestActivateFocusedTarget(player);
	}

	/// <summary>
	/// Left/Right (and the arrow keys) move one town screen at a time, so the
	/// town can be browsed without holding a mouse drag. A/D still emulates the
	/// drag itself for panels that need free sideways scrolling.
	/// </summary>
	private bool TryKeyboardMenuNavigation(Player player)
	{
		if (TownShortcut_OverrideManager.ForceToThisMenuState != MenuState.None || !IsHorizontalTownState(menuStateManager.menustate))
		{
			return false;
		}
		TownFocusDirection direction;
		if (PC_KeyState.Right_Pressed)
		{
			direction = TownFocusDirection.Right;
		}
		else if (PC_KeyState.Left_Pressed)
		{
			direction = TownFocusDirection.Left;
		}
		else if (PC_KeyState.Down_Pressed)
		{
			direction = TownFocusDirection.Down;
		}
		else if (PC_KeyState.Up_Pressed)
		{
			direction = TownFocusDirection.Up;
		}
		else
		{
			return false;
		}
		bool vertical = direction == TownFocusDirection.Up || direction == TownFocusDirection.Down;
		if (vertical && menuStateManager.menustate != MenuState.Options)
		{
			return false;
		}
		if (TownShopFocusManager.IsFocusAllowed(player) && TownShopFocusManager.MoveFocus(direction, player))
		{
			return true;
		}
		if (vertical)
		{
			return menuStateManager.menustate == MenuState.Options;
		}
		bool movingRight = direction == TownFocusDirection.Right;
		MenuState menuState = GetMenuStateNextToThisOne(movingRight, menuStateManager.menustate);
		menuState = ApplyMenuRestrictions(menuState, player);
		if (!menuStateManager.AreTheseTheSameState(menuState, menuStateManager.menustate))
		{
			TownShopFocusManager.PrepareForScreenSwitch(movingRight);
		}
		if (menuStateManager.lastmenustate == MenuState.CampFire && MusicManager.CurrentlyPlayingSong == SongTitle.IntroTrack)
		{
			MusicManager.BeginFadeOut(2f, SongTitle.RandomMenu);
		}
		GoToMenuState(menuState);
		AutoTransitionActive = true;
		return true;
	}

	private static bool IsHorizontalTownState(MenuState state)
	{
		switch (state)
		{
		case MenuState.CampFire:
		case MenuState.BoatYard:
		case MenuState.Pier:
		case MenuState.TownHub:
		case MenuState.Options:
		case MenuState.Vault:
			return true;
		default:
			return false;
		}
	}

	private static MenuState ApplyMenuRestrictions(MenuState menuState, Player player)
	{
		if (player.stats.TotalRaidsAttempted == 0)
		{
			switch (menuState)
			{
			case MenuState.BoatYard:
				menuState = ((menuStateManager.menustate != MenuState.Pier) ? MenuState.Pier : MenuState.CampFire);
				break;
			case MenuState.TownHub:
				menuState = MenuState.CampFire;
				break;
			}
		}
		else if (player.stats.TotalRaidsAttempted == 1 && menuStateManager.menustate == MenuState.BoatYard && menuState == MenuState.CampFire)
		{
			menuState = MenuState.BoatYard;
		}
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowHintAboveBoatShop && menuState != MenuState.BoatYard && menuStateManager.menustate == MenuState.BoatYard)
		{
			menuState = MenuState.BoatYard;
		}
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipWeapon)
		{
			if (menuStateManager.menustate == MenuState.Pier && menuState == MenuState.BoatYard)
			{
				menuState = MenuState.Pier;
			}
			if (menuStateManager.menustate == MenuState.Recruitment)
			{
				menuState = MenuState.Recruitment;
			}
		}
		if (!player.stats.PVPIsUnlocked && menuStateManager.menustate == MenuState.Options && menuState == MenuState.Vault)
		{
			menuState = MenuState.Options;
		}
		if ((TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowBarry || TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle) && menuStateManager.menustate == MenuState.Pier && menuState == MenuState.BoatYard)
		{
			menuState = MenuState.Pier;
		}
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle && menuStateManager.menustate == MenuState.CampFire)
		{
			switch (menuState)
			{
			case MenuState.TownHub:
				menuState = MenuState.CampFire;
				break;
			case MenuState.BoatYard:
				menuState = MenuState.Pier;
				break;
			}
		}
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime)
		{
			if (menuStateManager.menustate == MenuState.Pier && menuState == MenuState.BoatYard)
			{
				menuState = MenuState.CampFire;
			}
			else if (menuStateManager.menustate == MenuState.CampFire && menuState != MenuState.CampFire)
			{
				menuState = MenuState.CampFire;
			}
		}
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.GoToFirstLandBattle && menuStateManager.menustate == MenuState.Pier && menuState != MenuState.Pier)
		{
			menuState = MenuState.Pier;
		}
		return menuState;
	}

	private static void GoToMenuState(MenuState menuState)
	{
		MenuCameraManager.GoToState(menuState);
		MenuState menuState2 = menuState;
		if (menuState2 != menuStateManager.menustate)
		{
			PierManager.ShowingPierFrechFromRaid = false;
			menuStateManager.menustate = menuStateManager.GetThisStateToSetUpState(menuState);
			SoundEffectsManager.PlaySpecificSound(SoundEffectType.SwitchPageInTown);
		}
	}

	internal static MenuState GetMenuStateNextToThisOne(bool MovingRight, MenuState menustate)
	{
		MenuState result = MenuState.CampFire;
		switch (menustate)
		{
		case MenuState.CampFire:
			result = ((!MovingRight) ? MenuState.TownHub : MenuState.BoatYard);
			break;
		case MenuState.BoatYard:
			result = ((!MovingRight) ? MenuState.CampFire : MenuState.Pier);
			break;
		case MenuState.Pier:
			result = ((!MovingRight) ? MenuState.BoatYard : MenuState.Pier);
			break;
		case MenuState.TownHub:
			result = ((!MovingRight) ? MenuState.Options : MenuState.CampFire);
			break;
		case MenuState.Options:
			result = ((!MovingRight) ? MenuState.Vault : MenuState.TownHub);
			break;
		case MenuState.Vault:
			result = ((!MovingRight) ? MenuState.Vault : MenuState.Options);
			break;
		}
		return result;
	}
}
