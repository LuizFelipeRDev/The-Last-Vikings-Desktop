using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.QuickLinkMenu;
using TinyNiceVikings.TownMenu.Recruitment.ShopHintText;

namespace TinyNiceVikings.GenericUI;

/// <summary>
/// A focusable rectangle inside an open panel. Left/Right/Up/Down move the
/// focus between the targets and E activates the focused one. Activation can
/// either run a direct action or inject a synthetic tap so the panel's own
/// existing hit handler performs the action.
/// </summary>
internal class KeyboardFocusTarget
{
	public Rectangle Bounds;

	public Action Activate;

	public Action AltActivate;

	public Vector2? TapPoint;

	public bool UseReleaseTap;

	public bool UseMultiTouchTap;

	public bool IsVisible = true;

	public Action OnFocused;

	internal static KeyboardFocusTarget Direct(Rectangle bounds, Action activate, Action altActivate = null)
	{
		return new KeyboardFocusTarget
		{
			Bounds = bounds,
			Activate = activate,
			AltActivate = altActivate,
			TapPoint = null,
			UseReleaseTap = false,
			UseMultiTouchTap = false
		};
	}

	internal static KeyboardFocusTarget Tap(Rectangle bounds, Vector2 tapPoint, bool useReleaseTap = true, bool useMultiTouchTap = true, Action altActivate = null)
	{
		return new KeyboardFocusTarget
		{
			Bounds = bounds,
			Activate = null,
			AltActivate = altActivate,
			TapPoint = tapPoint,
			UseReleaseTap = useReleaseTap,
			UseMultiTouchTap = useMultiTouchTap
		};
	}
}

/// <summary>
/// Keyboard focus for the buttons of an open panel. Each panel registers its
/// own targets while it is being updated, so closed or hidden panels never
/// leave stale focus behind.
/// </summary>
internal class KeyboardFocusManager
{
	private const int ReticlePadding = 8;

	private const int ReticleThickness = 4;

	private const float MouseMoveThresholdSquared = 9f;

	private static int FrameCounter;

	private static int LastPanelUpdateFrame = -1;

	private static string ActivePanel;

	private static int FocusedIndex = -1;

	private static bool FocusIsActive;

	private static bool ReticleIsVisible;

	private static float PulseTimer;

	private static bool HasMousePosition;

	private static int LastMouseX;

	private static int LastMouseY;

	private static bool HasValidTargets;

	private static List<KeyboardFocusTarget> CurrentTargets;

	internal static bool IsFocusActive => FocusIsActive;

	internal static void BeginFrame(float deltaTime)
	{
		FrameCounter++;
		PulseTimer += Math.Min(deltaTime, 0.1f);
		UpdateMouseVisibility();
	}

	internal static void Clear()
	{
		FocusIsActive = false;
		ReticleIsVisible = false;
		FocusedIndex = -1;
		HasValidTargets = false;
	}

	internal static void UpdatePanel(string panelId, Player player, List<KeyboardFocusTarget> targets)
	{
		if (PremiumCurrencyManager.PremiumOverlayactive)
		{
			return;
		}
		UpdatePanelCore(panelId, player, targets, allowPremiumOverlay: false);
	}

	internal static void UpdateOverlayPanel(string panelId, Player player, List<KeyboardFocusTarget> targets)
	{
		UpdatePanelCore(panelId, player, targets, allowPremiumOverlay: true);
	}

	private static void UpdatePanelCore(string panelId, Player player, List<KeyboardFocusTarget> targets, bool allowPremiumOverlay)
	{
		if (InputConfigMenu.IsOpen || QuickLinkManager.QuickLinkSubMenuIsActive)
		{
			Clear();
			return;
		}
		TouchInput touchinput = player?.player?.touchinput;
		if (panelId != ActivePanel)
		{
			ActivePanel = panelId;
			FocusIsActive = false;
			ReticleIsVisible = false;
			FocusedIndex = -1;
		}
		if (IsModalBlocked(allowPremiumOverlay))
		{
			Clear();
			return;
		}
		int count = targets?.Count ?? 0;
		if (count == 0)
		{
			Clear();
			return;
		}
		HasValidTargets = true;
		CurrentTargets = targets;
		LastPanelUpdateFrame = FrameCounter;
		if (FocusedIndex < 0 || FocusedIndex >= count)
		{
			if (FocusIsActive && count > 0)
			{
				FocusedIndex = Math.Clamp(FocusedIndex, 0, count - 1);
			}
			else
			{
				FocusedIndex = -1;
				FocusIsActive = false;
				ReticleIsVisible = false;
			}
		}
		bool shiftHeld = PC_KeyState.LShift_held || PC_KeyState.RShift_held;
		int previouslyFocusedIndex = (FocusIsActive && ReticleIsVisible) ? FocusedIndex : -1;
		if (!shiftHeld)
		{
			int direction = -1;
			if (PC_KeyState.Right_Pressed)
			{
				direction = 0;
			}
			else if (PC_KeyState.Left_Pressed)
			{
				direction = 1;
			}
			else if (PC_KeyState.Down_Pressed)
			{
				direction = 2;
			}
			else if (PC_KeyState.Up_Pressed)
			{
				direction = 3;
			}
			if (direction >= 0)
			{
				if (!FocusIsActive || FocusedIndex < 0 || !ReticleIsVisible)
				{
					int index = PickEntryTarget(targets, direction);
					if (index >= 0)
					{
						FocusedIndex = index;
						FocusIsActive = true;
						ReticleIsVisible = true;
					}
				}
				else
				{
					int next = FindNextTarget(targets, FocusedIndex, direction);
					if (next >= 0)
					{
						FocusedIndex = next;
					}
					ReticleIsVisible = true;
				}
			}
		}
		if (FocusedIndex >= 0 && FocusedIndex < count)
		{
			if (FocusIsActive && ReticleIsVisible && FocusedIndex != previouslyFocusedIndex)
			{
				targets[FocusedIndex].OnFocused?.Invoke();
			}
			if (PC_KeyState.E_PressedThisFrame && FocusIsActive && ReticleIsVisible)
			{
				ActivateTarget(targets[FocusedIndex], touchinput);
			}
			else if (PC_KeyState.Delete_PressedThisFrame && FocusIsActive && ReticleIsVisible && targets[FocusedIndex].AltActivate != null)
			{
				targets[FocusedIndex].AltActivate();
			}
		}
		// While a focusable panel is open the plain arrows move the focus;
		// Shift+Up/Down still drags vertically through TouchInput.
		TouchInput.SuppressArrowDrag = true;
	}

	private static bool IsModalBlocked(bool allowPremiumOverlay)
	{
		if (!allowPremiumOverlay && PremiumCurrencyManager.PremiumOverlayactive)
		{
			return true;
		}
		if (ShopHintTextManager.TipTextActive)
		{
			return true;
		}
		if (Game1.screenfade != null && Game1.screenfade.FadeActive)
		{
			return true;
		}
		return Game1.purchaseoverlay != null && Game1.purchaseoverlay.IsPurchaseActiave();
	}

	private static void ActivateTarget(KeyboardFocusTarget target, TouchInput touchinput)
	{
		if (target.Activate != null)
		{
			target.Activate();
			return;
		}
		if (!target.TapPoint.HasValue || touchinput == null)
		{
			return;
		}
		Vector2 tapPoint = target.TapPoint.Value;
		if (target.UseReleaseTap)
		{
			EnsureTapArray(ref touchinput.ReleaseTapArray);
			touchinput.ReleaseTapArray[0] = tapPoint;
		}
		if (target.UseMultiTouchTap)
		{
			EnsureTapArray(ref touchinput.MultiTouchTapArray);
			touchinput.MultiTouchTapArray[0] = tapPoint;
		}
	}

	private static void EnsureTapArray(ref Vector2[] array)
	{
		if (array == null || array.Length == 0)
		{
			array = new Vector2[4];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new Vector2(-10000f, -10000f);
			}
		}
	}

	private static int PickEntryTarget(List<KeyboardFocusTarget> targets, int direction)
	{
		int best = PickEntryTarget(targets, direction, visibleOnly: true);
		if (best < 0)
		{
			best = PickEntryTarget(targets, direction, visibleOnly: false);
		}
		return best;
	}

	private static int PickEntryTarget(List<KeyboardFocusTarget> targets, int direction, bool visibleOnly)
	{
		int best = -1;
		float bestPrimary = 0f;
		float bestPerp = 0f;
		Vector2 screenCenter = Sengine.ReferenceScreenRes * 0.5f;
		for (int i = 0; i < targets.Count; i++)
		{
			if (!IsValidTarget(targets[i]) || (visibleOnly && !targets[i].IsVisible))
			{
				continue;
			}
			Vector2 center = GetCenter(targets[i].Bounds);
			float primary;
			float perp;
			switch (direction)
			{
			case 0:
				primary = center.X;
				perp = Math.Abs(center.Y - screenCenter.Y);
				break;
			case 1:
				primary = 0f - center.X;
				perp = Math.Abs(center.Y - screenCenter.Y);
				break;
			case 2:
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

	private static int FindNextTarget(List<KeyboardFocusTarget> targets, int currentIndex, int direction)
	{
		if (currentIndex < 0 || currentIndex >= targets.Count || !IsValidTarget(targets[currentIndex]))
		{
			return -1;
		}
		Vector2 current = GetCenter(targets[currentIndex].Bounds);
		int best = -1;
		float bestScore = float.MaxValue;
		for (int i = 0; i < targets.Count; i++)
		{
			if (i == currentIndex || !IsValidTarget(targets[i]))
			{
				continue;
			}
			Vector2 candidate = GetCenter(targets[i].Bounds);
			Vector2 delta = candidate - current;
			float primary;
			float perp;
			switch (direction)
			{
			case 0:
				primary = delta.X;
				perp = Math.Abs(delta.Y);
				break;
			case 1:
				primary = 0f - delta.X;
				perp = Math.Abs(delta.Y);
				break;
			case 2:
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

	private static bool IsValidTarget(KeyboardFocusTarget target)
	{
		return target.Bounds.Width > 0 && target.Bounds.Height > 0;
	}

	private static Vector2 GetCenter(Rectangle rectangle)
	{
		return new Vector2(rectangle.X + (float)rectangle.Width * 0.5f, rectangle.Y + (float)rectangle.Height * 0.5f);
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
				FocusIsActive = false;
				FocusedIndex = -1;
			}
		}
		HasMousePosition = true;
		LastMouseX = state.X;
		LastMouseY = state.Y;
	}

	/// <summary>
	/// Converts a centered reference-screen rectangle (center and size in
	/// 1024x768 reference units) into a screen-pixel rectangle for the reticle.
	/// </summary>
	internal static Rectangle MakeScreenRect(Vector2 centerReference, Vector2 sizeReference)
	{
		return MakeScreenRectFromTopLeft(centerReference - sizeReference * 0.5f, sizeReference);
	}

	internal static Rectangle GetButtonScreenRect(UIButton button, Vector2 offset)
	{
		Vector2 center = offset + button.vLocation;
		Vector2 size = new Vector2(button.DrawRect.Width * button.scale, button.DrawRect.Height * button.scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier);
		return MakeScreenRect(center, size);
	}

	internal static Rectangle MakeScreenRectFromTopLeft(Vector2 topLeftReference, Vector2 sizeReference)
	{
		Vector2 topLeft = RenderMath.Reposition(topLeftReference);
		Vector2 bottomRight = RenderMath.Reposition(topLeftReference + sizeReference);
		return new Rectangle((int)topLeft.X, (int)topLeft.Y, (int)(bottomRight.X - topLeft.X), (int)(bottomRight.Y - topLeft.Y));
	}

	internal static void Draw(SpriteBatch spriteBatch)
	{
		if (!FocusIsActive || !ReticleIsVisible || !HasValidTargets || LastPanelUpdateFrame != FrameCounter || ActivePanel == null)
		{
			return;
		}
		if (CurrentTargets == null || FocusedIndex < 0 || FocusedIndex >= CurrentTargets.Count)
		{
			return;
		}
		Rectangle rectangle = CurrentTargets[FocusedIndex].Bounds;
		if (rectangle.Width <= 0 || rectangle.Height <= 0)
		{
			return;
		}
		rectangle.Inflate(ReticlePadding, ReticlePadding);
		float num = 0.72f + 0.28f * (float)Math.Sin(PulseTimer * 6f);
		Color color = new Color(ColourData.BrightGoldTextColour.X, ColourData.BrightGoldTextColour.Y, ColourData.BrightGoldTextColour.Z) * num;
		int left = Math.Max(rectangle.Left, 8);
		int top = Math.Max(rectangle.Top, 8);
		int right = Math.Min(rectangle.Right, (int)SEngine.Game1.ScreenResolution.X - 8);
		int bottom = Math.Min(rectangle.Bottom, (int)SEngine.Game1.ScreenResolution.Y - 8);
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

	private static void DrawSolidRect(SpriteBatch spriteBatch, Rectangle rectangle, Color color)
	{
		if (rectangle.Width > 0 && rectangle.Height > 0)
		{
			Vector2 position = new Vector2(rectangle.X, rectangle.Y);
			Vector2 scale = new Vector2(rectangle.Width, rectangle.Height);
			spriteBatch.Draw(AssetContainer.SpriteSheet, position, Game1.WHitePixelRect, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
		}
	}
}
