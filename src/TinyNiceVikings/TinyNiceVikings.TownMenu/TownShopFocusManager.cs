using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Options;
using TinyNiceVikings.TownMenu.Options.owls;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.TownMenu.World.FrontTreeLayer;
using TinyNiceVikings.TownMenu.World.MainLayer;
using TinyNiceVikings.TownMenu.World.TreeLayer;
using TinyNiceVikings.TownMenu.Pier;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu;

internal enum TownShopKind
{
	None,
	TownHubWeaponHut,
	TownHubTavern,
	BoatYardBoatHouse,
	CampFireMerchant,
	PierBoat
}

internal enum TownFocusDirection
{
	Left,
	Right,
	Up,
	Down
}

/// <summary>
/// Keyboard focus for the physical shops of the town screens and for the
/// selectable targets of the Options screen (Loot Cave and available owls).
/// Left/Right move the focus between the shops of the current screen; only
/// when the focus is at an edge does the same key switch to the neighbouring
/// town screen. On Options, the arrows move in the pressed direction and a
/// pulsing gold reticle marks the focused target. E activates it.
/// </summary>
internal class TownShopFocusManager
{
	private sealed class FocusTarget
	{
		internal readonly TownShopKind Kind;

		internal readonly OwlButtonType OwlType;

		internal readonly bool IsOptionsCave;

		internal readonly Func<Rectangle> GetScreenRect;

		internal FocusTarget(TownShopKind kind, Func<Rectangle> getScreenRect)
		{
			Kind = kind;
			OwlType = OwlButtonType.None;
			IsOptionsCave = false;
			GetScreenRect = getScreenRect;
		}

		internal FocusTarget(OwlButtonType owlType, Func<Rectangle> getScreenRect)
		{
			Kind = TownShopKind.None;
			OwlType = owlType;
			IsOptionsCave = false;
			GetScreenRect = getScreenRect;
		}

		internal FocusTarget(Func<Rectangle> getScreenRect)
		{
			Kind = TownShopKind.None;
			OwlType = OwlButtonType.None;
			IsOptionsCave = true;
			GetScreenRect = getScreenRect;
		}
	}

	private const int ReticlePadding = 12;

	private const int ReticleThickness = 5;

	private const float MouseMoveThresholdSquared = 9f;

	private static readonly FocusTarget HutTarget = new FocusTarget(TownShopKind.TownHubWeaponHut, RecruitmentAndWeaponHut.GetFocusScreenRect);

	private static readonly FocusTarget TavernTarget = new FocusTarget(TownShopKind.TownHubTavern, GetTavernScreenRect);

	private static readonly FocusTarget BoatHouseTarget = new FocusTarget(TownShopKind.BoatYardBoatHouse, BoatyardHouse.GetFocusScreenRect);

	private static readonly FocusTarget MerchantTarget = new FocusTarget(TownShopKind.CampFireMerchant, TravellingMerchantGuy.GetMerchantFocusRect);

	private static readonly FocusTarget PierBoatTarget = new FocusTarget(TownShopKind.PierBoat, PierBoatManager.GetCurrentFocusScreenRect);

	private static readonly FocusTarget[] TownHubTargets = new FocusTarget[2] { HutTarget, TavernTarget };

	private static readonly FocusTarget[] BoatYardTargets = new FocusTarget[1] { BoatHouseTarget };

	private static readonly FocusTarget[] CampFireTargets = new FocusTarget[1] { MerchantTarget };

	private static readonly FocusTarget[] PierTargets = new FocusTarget[1] { PierBoatTarget };

	private static TownShopKind RequestedShop;

	private static OwlButtonType RequestedOwl = OwlButtonType.None;

	private static bool RequestedCave;

	private static MenuState LastState;

	private static int FocusIndex;

	private static bool FocusIsActive;

	private static bool ReticleIsVisible;

	private static int? PendingEntryDirection;

	private static float PulseTimer;

	private static bool HasMousePosition;

	private static int LastMouseX;

	private static int LastMouseY;

	internal static bool ConsumeRequest(TownShopKind kind)
	{
		if (RequestedShop != kind)
		{
			return false;
		}
		RequestedShop = TownShopKind.None;
		return true;
	}

	internal static bool ConsumeCaveRequest()
	{
		if (!RequestedCave)
		{
			return false;
		}
		RequestedCave = false;
		return true;
	}

	internal static bool ConsumeOwlRequest(out OwlButtonType owlType)
	{
		if (RequestedOwl == OwlButtonType.None)
		{
			owlType = OwlButtonType.None;
			return false;
		}
		owlType = RequestedOwl;
		RequestedOwl = OwlButtonType.None;
		return true;
	}

	internal static void BeginFrame(MenuState state, Player player, float deltaTime)
	{
		state = NormalizeState(state);
		RequestedShop = TownShopKind.None;
		RequestedOwl = OwlButtonType.None;
		RequestedCave = false;
		PulseTimer += Math.Min(deltaTime, 0.1f);
		UpdateMouseVisibility();
		if (TownTutorialManager.activetowntutorial != ActiveTownTutorial.None)
		{
			FocusIsActive = false;
			ReticleIsVisible = false;
			PendingEntryDirection = null;
		}
		bool flag = IsFocusableState(state);
		bool optionsState = state == MenuState.Options;
		if (flag && optionsState)
		{
			TouchInput.SuppressArrowDrag = true;
		}
		if (state != LastState)
		{
			LastState = state;
			FocusIsActive = false;
			ReticleIsVisible = false;
			FocusIndex = 0;
			if (optionsState)
			{
				// Options focus waits for NotifyOptionsReady() once the new
				// OptionsManager (and its owls) exists. Keep the entry direction.
			}
			else if (flag && player != null && (PendingEntryDirection.HasValue || state == MenuState.Pier))
			{
				if (!PendingEntryDirection.HasValue)
				{
					PendingEntryDirection = 1;
				}
				ApplyEntryFocus(state, player);
			}
			else
			{
				PendingEntryDirection = null;
			}
		}
		else if (!optionsState && flag && player != null && PendingEntryDirection.HasValue)
		{
			ApplyEntryFocus(state, player);
		}
		if (!flag && !optionsState)
		{
			FocusIsActive = false;
			ReticleIsVisible = false;
		}
	}

	/// <summary>
	/// Called by OptionsManager once its owls are built. The Options screen
	/// receives keyboard focus even on the first visit, before the mouse moves.
	/// </summary>
	internal static void NotifyOptionsReady(Player player)
	{
		if (NormalizeState(menuStateManager.menustate) != MenuState.Options || player == null)
		{
			return;
		}
		FocusTarget[] targets = GetTargets(MenuState.Options, player);
		if (targets.Length == 0)
		{
			FocusIsActive = false;
			ReticleIsVisible = false;
			PendingEntryDirection = null;
			return;
		}
		if (!FocusIsActive || FocusIndex < 0 || FocusIndex >= targets.Length)
		{
			if (PendingEntryDirection.HasValue)
			{
				TownFocusDirection direction = ((PendingEntryDirection.Value > 0) ? TownFocusDirection.Right : TownFocusDirection.Left);
				int pickedIndex = PickDirectionalEntryTarget(targets, direction);
				FocusIndex = ((pickedIndex >= 0) ? pickedIndex : 0);
			}
			else
			{
				FocusIndex = 0;
			}
		}
		FocusIsActive = true;
		ReticleIsVisible = true;
		PendingEntryDirection = null;
	}

	internal static bool MoveFocus(TownFocusDirection direction, Player player)
	{
		MenuState state = NormalizeState(menuStateManager.menustate);
		FocusTarget[] targets = GetTargets(state, player);
		if (targets.Length == 0)
		{
			FocusIsActive = false;
			ReticleIsVisible = false;
			return false;
		}
		bool optionsDirectional = state == MenuState.Options;
		if (!optionsDirectional && (direction == TownFocusDirection.Up || direction == TownFocusDirection.Down))
		{
			return false;
		}
		if (!FocusIsActive || FocusIndex < 0 || FocusIndex >= targets.Length)
		{
			if (optionsDirectional)
			{
				int firstIndex = PickDirectionalEntryTarget(targets, direction);
				if (firstIndex < 0)
				{
					return false;
				}
				FocusIndex = firstIndex;
			}
			else
			{
				FocusIndex = ((direction == TownFocusDirection.Right) ? 0 : (targets.Length - 1));
			}
			FocusIsActive = true;
			ReticleIsVisible = true;
			return true;
		}
		if (!ReticleIsVisible)
		{
			ReticleIsVisible = true;
			return true;
		}
		if (optionsDirectional)
		{
			int nextIndex = FindNextDirectionalTarget(targets, FocusIndex, direction);
			if (nextIndex >= 0)
			{
				FocusIndex = nextIndex;
				return true;
			}
			return false;
		}
		if (direction == TownFocusDirection.Right)
		{
			if (FocusIndex < targets.Length - 1)
			{
				FocusIndex++;
				return true;
			}
			return false;
		}
		if (FocusIndex > 0)
		{
			FocusIndex--;
			return true;
		}
		return false;
	}

	internal static bool TryRequestActivateFocusedTarget(Player player)
	{
		if (!FocusIsActive || !IsFocusAllowed(player))
		{
			return false;
		}
		FocusTarget[] targets = GetTargets(NormalizeState(menuStateManager.menustate), player);
		if (FocusIndex < 0 || FocusIndex >= targets.Length)
		{
			return false;
		}
		FocusTarget target = targets[FocusIndex];
		if (target.IsOptionsCave)
		{
			RequestedCave = true;
		}
		else if (target.OwlType != OwlButtonType.None)
		{
			RequestedOwl = target.OwlType;
		}
		else
		{
			RequestedShop = target.Kind;
		}
		ReticleIsVisible = true;
		return true;
	}

	internal static void PrepareForScreenSwitch(bool movingRight)
	{
		PendingEntryDirection = (movingRight ? 1 : (-1));
		FocusIsActive = false;
		ReticleIsVisible = false;
	}

	internal static bool IsFocusAllowed(Player player)
	{
		if (!IsFocusableState(NormalizeState(menuStateManager.menustate)))
		{
			return false;
		}
		if (MenuPositionHandler.BlockMenuDrag || ShortCutmanager.IsInShop)
		{
			return false;
		}
		if (ShortCutmanager.lastshortcutpressed != SHORTCUT.None)
		{
			return false;
		}
		if (TownTutorialManager.activetowntutorial != ActiveTownTutorial.None)
		{
			return false;
		}
		if (Game1.screenfade != null && Game1.screenfade.FadeActive)
		{
			return false;
		}
		if (Math.Abs(Sengine.WorldOriginandScale.X - Sengine.TargetWorldOriginandScale.X) > 1f)
		{
			return false;
		}
		if (Math.Abs(Sengine.WorldOriginandScale.Y - Sengine.TargetWorldOriginandScale.Y) > 1f)
		{
			return false;
		}
		return true;
	}

	internal static void Draw(SpriteBatch spriteBatch, Player player)
	{
		if (!FocusIsActive || !ReticleIsVisible || !IsFocusAllowed(player))
		{
			return;
		}
		FocusTarget[] targets = GetTargets(NormalizeState(menuStateManager.menustate), player);
		if (FocusIndex < 0 || FocusIndex >= targets.Length)
		{
			return;
		}
		Rectangle rectangle = targets[FocusIndex].GetScreenRect();
		if (rectangle.Width <= 0 || rectangle.Height <= 0)
		{
			return;
		}
		rectangle.Inflate(ReticlePadding, ReticlePadding);
		float num = 0.72f + 0.28f * (float)Math.Sin(PulseTimer * 6f);
		Color color = new Color(ColourData.BrightGoldTextColour.X, ColourData.BrightGoldTextColour.Y, ColourData.BrightGoldTextColour.Z) * num;
		int left = Math.Max(rectangle.Left, 8);
		int top = Math.Max(rectangle.Top, 8);
		int right = Math.Min(rectangle.Right, (int)Sengine.ReferenceScreenRes.X - 8);
		int bottom = Math.Min(rectangle.Bottom, (int)Sengine.ReferenceScreenRes.Y - 8);
		if (right <= left || bottom <= top)
		{
			return;
		}
		int num2 = Math.Clamp(Math.Min(right - left, bottom - top) / 4, 18, 70);
		DrawSolidRect(spriteBatch, new Rectangle(left, top, num2, ReticleThickness), color);
		DrawSolidRect(spriteBatch, new Rectangle(left, top, ReticleThickness, num2), color);
		DrawSolidRect(spriteBatch, new Rectangle(right - num2, top, num2, ReticleThickness), color);
		DrawSolidRect(spriteBatch, new Rectangle(right - ReticleThickness, top, ReticleThickness, num2), color);
		DrawSolidRect(spriteBatch, new Rectangle(left, bottom - ReticleThickness, num2, ReticleThickness), color);
		DrawSolidRect(spriteBatch, new Rectangle(left, bottom - num2, ReticleThickness, num2), color);
		DrawSolidRect(spriteBatch, new Rectangle(right - num2, bottom - ReticleThickness, num2, ReticleThickness), color);
		DrawSolidRect(spriteBatch, new Rectangle(right - ReticleThickness, bottom - num2, ReticleThickness, num2), color);
	}

	private static void ApplyEntryFocus(MenuState state, Player player)
	{
		FocusTarget[] targets = GetTargets(state, player);
		if (targets.Length == 0)
		{
			FocusIsActive = false;
			ReticleIsVisible = false;
			PendingEntryDirection = null;
			return;
		}
		if (state == MenuState.Options && PendingEntryDirection.HasValue)
		{
			TownFocusDirection direction = ((PendingEntryDirection.Value > 0) ? TownFocusDirection.Right : TownFocusDirection.Left);
			int pickedIndex = PickDirectionalEntryTarget(targets, direction);
			FocusIndex = ((pickedIndex >= 0) ? pickedIndex : 0);
		}
		else
		{
			FocusIndex = ((PendingEntryDirection.Value > 0) ? 0 : (targets.Length - 1));
		}
		FocusIsActive = true;
		ReticleIsVisible = true;
		PendingEntryDirection = null;
	}

	private static void UpdateMouseVisibility()
	{
		MouseState state = Mouse.GetState();
		if (HasMousePosition)
		{
			Vector2 vector = new Vector2(state.X - LastMouseX, state.Y - LastMouseY);
			if (state.LeftButton == ButtonState.Pressed || vector.LengthSquared() > MouseMoveThresholdSquared)
			{
				ReticleIsVisible = false;
			}
		}
		HasMousePosition = true;
		LastMouseX = state.X;
		LastMouseY = state.Y;
	}

	private static bool IsFocusableState(MenuState state)
	{
		switch (state)
		{
		case MenuState.CampFire:
		case MenuState.BoatYard:
		case MenuState.TownHub:
		case MenuState.Pier:
			return true;
		case MenuState.Options:
			return !OptionsManager.IsInSubMenu && OptionsManager.Current != null;
		default:
			return false;
		}
	}

	/// <summary>
	/// The town screens have a short-lived "SetUp" state while their manager is
	/// created. They represent the same screen for focus purposes, so the entry
	/// focus survives the SetUp to real state transition.
	/// </summary>
	private static MenuState NormalizeState(MenuState state)
	{
		switch (state)
		{
		case MenuState.CampfireSetUp:
			return MenuState.CampFire;
		case MenuState.BoatYardSetUp:
			return MenuState.BoatYard;
		case MenuState.PierSetUp:
			return MenuState.Pier;
		case MenuState.TownHubSetUp:
			return MenuState.TownHub;
		case MenuState.OptionsSetUp:
			return MenuState.Options;
		default:
			return state;
		}
	}

	private static FocusTarget[] GetTargets(MenuState state, Player player)
	{
		if (player == null)
		{
			return Array.Empty<FocusTarget>();
		}
		switch (state)
		{
		case MenuState.TownHub:
		{
			bool flag = player.stats.TotalRaidsAttempted > 1;
			bool flag2 = player.petinventory.IsShopOpen(player) && !FlagSettings.HideTavernLadyText;
			if (flag && flag2)
			{
				return TownHubTargets;
			}
			if (flag)
			{
				return new FocusTarget[1] { HutTarget };
			}
			if (flag2)
			{
				return new FocusTarget[1] { TavernTarget };
			}
			return Array.Empty<FocusTarget>();
		}
		case MenuState.BoatYard:
			if (player.stats.TotalRaidsAttempted <= 0)
			{
				return Array.Empty<FocusTarget>();
			}
			return BoatYardTargets;
		case MenuState.CampFire:
			if (!TravellingMerchantGuy.MerchantIsPresent)
			{
				return Array.Empty<FocusTarget>();
			}
			return CampFireTargets;
		case MenuState.Pier:
			return PierTargets;
		case MenuState.Options:
			return GetOptionsTargets(player);
		default:
			return Array.Empty<FocusTarget>();
		}
	}

	private static FocusTarget[] GetOptionsTargets(Player player)
	{
		OptionsManager optionsManager = OptionsManager.Current;
		if (optionsManager == null || OptionsManager.IsInSubMenu)
		{
			return Array.Empty<FocusTarget>();
		}
		List<FocusTarget> targets = new List<FocusTarget>(10);
		CaveOfTime cave = MenuManager.worldmanager?.treelayermanager?.caveoftime;
		if (cave != null)
		{
			targets.Add(new FocusTarget(cave.GetFocusScreenRect));
		}
		IReadOnlyList<OwlButton> buttons = optionsManager.Owls.Buttons;
		for (int i = 0; i < buttons.Count; i++)
		{
			OwlButton button = buttons[i];
			if (!OwlButton.IsSelectableType(button.owlbuttontype, player))
			{
				continue;
			}
			targets.Add(new FocusTarget(button.owlbuttontype, button.GetFocusScreenRect));
		}
		return targets.ToArray();
	}

	private static int PickDirectionalEntryTarget(FocusTarget[] targets, TownFocusDirection direction)
	{
		int best = -1;
		float bestPrimary = 0f;
		float bestPerp = 0f;
		Vector2 screenCenter = Sengine.ReferenceScreenRes * 0.5f;
		for (int i = 0; i < targets.Length; i++)
		{
			Rectangle rectangle = targets[i].GetScreenRect();
			if (rectangle.Width <= 0 || rectangle.Height <= 0)
			{
				continue;
			}
			Vector2 center = GetCenter(rectangle);
			float primary;
			float perp;
			switch (direction)
			{
			case TownFocusDirection.Right:
				primary = center.X;
				perp = Math.Abs(center.Y - screenCenter.Y);
				break;
			case TownFocusDirection.Left:
				primary = 0f - center.X;
				perp = Math.Abs(center.Y - screenCenter.Y);
				break;
			case TownFocusDirection.Down:
				primary = center.Y;
				perp = Math.Abs(center.X - screenCenter.X);
				break;
			default:
				primary = 0f - center.Y;
				perp = Math.Abs(center.X - screenCenter.X);
				break;
			}
			if (best < 0 || primary < bestPrimary || (Math.Abs(primary - bestPrimary) < 4f && perp < bestPerp))
			{
				best = i;
				bestPrimary = primary;
				bestPerp = perp;
			}
		}
		return best;
	}

	private static int FindNextDirectionalTarget(FocusTarget[] targets, int currentIndex, TownFocusDirection direction)
	{
		if (currentIndex < 0 || currentIndex >= targets.Length)
		{
			return -1;
		}
		Rectangle currentRectangle = targets[currentIndex].GetScreenRect();
		if (currentRectangle.Width <= 0 || currentRectangle.Height <= 0)
		{
			return -1;
		}
		Vector2 currentCenter = GetCenter(currentRectangle);
		int best = -1;
		float bestScore = float.MaxValue;
		for (int i = 0; i < targets.Length; i++)
		{
			if (i == currentIndex)
			{
				continue;
			}
			Rectangle rectangle = targets[i].GetScreenRect();
			if (rectangle.Width <= 0 || rectangle.Height <= 0)
			{
				continue;
			}
			Vector2 delta = GetCenter(rectangle) - currentCenter;
			float primary;
			float perp;
			switch (direction)
			{
			case TownFocusDirection.Right:
				primary = delta.X;
				perp = Math.Abs(delta.Y);
				break;
			case TownFocusDirection.Left:
				primary = 0f - delta.X;
				perp = Math.Abs(delta.Y);
				break;
			case TownFocusDirection.Down:
				primary = delta.Y;
				perp = Math.Abs(delta.X);
				break;
			default:
				primary = 0f - delta.Y;
				perp = Math.Abs(delta.X);
				break;
			}
			if (primary <= 2f)
			{
				continue;
			}
			float score = primary + perp * 2.25f;
			if (score < bestScore)
			{
				bestScore = score;
				best = i;
			}
		}
		return best;
	}

	private static Vector2 GetCenter(Rectangle rectangle)
	{
		return new Vector2(rectangle.X + (float)rectangle.Width * 0.5f, rectangle.Y + (float)rectangle.Height * 0.57f);
	}

	private static Rectangle GetTavernScreenRect()
	{
		TavernHouse tavernHouse = MenuManager.worldmanager?.treelayermanager?.tavernhouse;
		if (tavernHouse == null)
		{
			return Rectangle.Empty;
		}
		return tavernHouse.GetFocusScreenRect();
	}

	private static void DrawSolidRect(SpriteBatch spriteBatch, Rectangle rectangle, Color color)
	{
		if (rectangle.Width > 0 && rectangle.Height > 0)
		{
			Vector2 position = RenderMath.Reposition(new Vector2(rectangle.X, rectangle.Y));
			Vector2 scale = RenderMath.Reposition(new Vector2(rectangle.Width, rectangle.Height)) - Flags.ScreenOffset;
			spriteBatch.Draw(AssetContainer.SpriteSheet, position, Game1.WHitePixelRect, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
		}
	}
}
