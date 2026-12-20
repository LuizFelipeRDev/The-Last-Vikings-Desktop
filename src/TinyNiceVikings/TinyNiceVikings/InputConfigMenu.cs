using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.FileInOut;
using SEngine.Input;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings;

/// <summary>
/// F1 input configuration overlay. The first option enables a gamepad, which
/// drives the virtual pointer in SEngine.Input.ControllerInput. The choice is
/// stored in a small text file next to the save so it survives sessions and
/// never touches the save format.
/// </summary>
internal static class InputConfigMenu
{
	private const string ConfigFileName = "InputConfig.txt";

	internal static bool IsOpen;

	private static bool loaded;

	// Reference-screen layout (1024x768).
	private static readonly Rectangle PanelRef = new Rectangle(212, 156, 600, 468);

	private static readonly Rectangle ToggleRef = new Rectangle(252, 300, 520, 64);

	private static readonly Color GoldColor = ToColour(ColourData.BrightGoldTextColour);

	private static readonly Color PaleGoldColor = ToColour(ColourData.GoldTextColour);

	private static readonly Color GreyColor = ToColour(ColourData.GreyTextColour);

	internal static void Initialize()
	{
		EnsureLoaded();
	}

	internal static void Toggle()
	{
		EnsureLoaded();
		IsOpen = !IsOpen;
	}

	internal static void Update(Player player)
	{
		EnsureLoaded();
		if (!IsOpen)
		{
			return;
		}
		TouchInput touchinput = player?.player?.touchinput;
		if (touchinput != null)
		{
			Vector2 tap = (touchinput.MultiTouchTapArray != null && touchinput.MultiTouchTapArray.Length != 0) ? touchinput.MultiTouchTapArray[0] : new Vector2(-10000f, -10000f);
			if (tap.X >= 0f && tap.Y >= 0f && ToggleRef.Contains((int)tap.X, (int)tap.Y))
			{
				SetControllerEnabled(!ControllerInput.Enabled);
			}
			// Consume input so clicks and held touches never reach the screen
			// behind the overlay.
			touchinput.EmptyTouchInput();
			touchinput.TouchLocation = new Vector2(-10000f, -10000f);
			touchinput.TouchStartLocation = new Vector2(-10000f, -10000f);
			touchinput.DragActive = false;
			touchinput.DragStartedThisFrame = false;
			touchinput.DragVectorThisFrame = Vector2.Zero;
			touchinput.DragVector = Vector2.Zero;
			touchinput.SwipeUp = false;
			touchinput.SwipeRight = false;
			touchinput.SwipeDown = false;
			touchinput.SwipeLeft = false;
		}
		if (player?.inputmap != null && player.inputmap.BackTapped)
		{
			IsOpen = false;
			player.inputmap.ConsumBackButton();
		}
	}

	internal static void Draw(SpriteBatch pointspritebatch)
	{
		EnsureLoaded();
		if (IsOpen)
		{
			DrawOverlay(pointspritebatch);
		}
		if (ControllerInput.PointerVisible)
		{
			DrawControllerPointer(pointspritebatch);
		}
	}

	private static void SetControllerEnabled(bool enabled)
	{
		ControllerInput.Enabled = enabled;
		if (!enabled)
		{
			ControllerInput.ResetPointer();
		}
		Save();
	}

	private static void EnsureLoaded()
	{
		if (loaded)
		{
			return;
		}
		loaded = true;
		bool enabled = false;
		try
		{
			string path = FilePathUtils.GetWritableFilePath_Android(ConfigFileName);
			if (File.Exists(path))
			{
				enabled = File.ReadAllText(path).Contains("controller=1");
			}
		}
		catch (Exception ex)
		{
			Logger.Print("InputConfig load failed: " + ex.Message);
		}
		ControllerInput.Enabled = enabled;
	}

	private static void Save()
	{
		try
		{
			string path = FilePathUtils.GetWritableFilePath_Android(ConfigFileName);
			File.WriteAllText(path, ControllerInput.Enabled ? "controller=1" : "controller=0");
		}
		catch (Exception ex)
		{
			Logger.Print("InputConfig save failed: " + ex.Message);
		}
	}

	private static void DrawOverlay(SpriteBatch pointspritebatch)
	{
		Vector2 screenResolution = SEngine.Game1.ScreenResolution;
		DrawSolidRect(pointspritebatch, new Rectangle(0, 0, (int)screenResolution.X, (int)screenResolution.Y), Color.Black * 0.6f);
		Rectangle panel = RefToScreenRect(PanelRef);
		DrawSolidRect(pointspritebatch, panel, new Color(0.07f, 0.09f, 0.14f) * 0.97f);
		DrawBorder(pointspritebatch, panel, GoldColor, 3);
		Rectangle toggle = RefToScreenRect(ToggleRef);
		DrawSolidRect(pointspritebatch, toggle, new Color(0.16f, 0.2f, 0.28f));
		DrawBorder(pointspritebatch, toggle, ControllerInput.Enabled ? GoldColor : GreyColor, 2);
		TextFunctions.DrawJustifiedText("INPUT CONFIGURATION", 5f, new Vector2(512f, 198f), GoldColor, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
		string toggleText = "USE CONTROLLER: " + (ControllerInput.Enabled ? "ON" : "OFF");
		TextFunctions.DrawJustifiedText(toggleText, 4f, new Vector2(512f, 332f), ControllerInput.Enabled ? GoldColor : Color.White, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
		string statusText = ControllerInput.IsConnected ? "GAMEPAD: CONNECTED" : "GAMEPAD: NOT CONNECTED";
		TextFunctions.DrawJustifiedText(statusText, 3f, new Vector2(512f, 392f), ControllerInput.IsConnected ? PaleGoldColor : GreyColor, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText("LEFT STICK: MOVE POINTER", 3f, new Vector2(512f, 438f), Color.White, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText("D-PAD: MOVE FOCUS / MENUS (ARROWS)", 3f, new Vector2(512f, 468f), Color.White, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText("A: CLICK    B: BACK (ESC)", 3f, new Vector2(512f, 498f), Color.White, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText("X: INTERACT / FIRE (E)    Y: SPACE", 3f, new Vector2(512f, 528f), Color.White, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText("WORKS IN THE TOWN, MENUS AND BATTLES", 3f, new Vector2(512f, 558f), GreyColor, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText("F1 OR ESC: CLOSE    CLICK OPTION: TOGGLE", 2.5f, new Vector2(512f, 586f), PaleGoldColor, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
	}

	private static void DrawControllerPointer(SpriteBatch pointspritebatch)
	{
		Vector2 screenResolution = SEngine.Game1.ScreenResolution;
		Vector2 position = ControllerInput.PointerScreenPosition;
		int x = (int)Math.Round(position.X);
		int y = (int)Math.Round(position.Y);
		int arm = Math.Max(8, (int)(screenResolution.Y * 0.012f));
		int thickness = Math.Max(2, (int)(screenResolution.Y * 0.0028f));
		DrawSolidRect(pointspritebatch, new Rectangle(x - arm - 1, y - thickness - 1, arm * 2 + 2, thickness * 2 + 2), Color.Black * 0.5f);
		DrawSolidRect(pointspritebatch, new Rectangle(x - thickness - 1, y - arm - 1, thickness * 2 + 2, arm * 2 + 2), Color.Black * 0.5f);
		DrawSolidRect(pointspritebatch, new Rectangle(x - arm, y - thickness / 2, arm * 2, thickness), GoldColor);
		DrawSolidRect(pointspritebatch, new Rectangle(x - thickness / 2, y - arm, thickness, arm * 2), GoldColor);
	}

	private static void DrawBorder(SpriteBatch pointspritebatch, Rectangle rect, Color color, int thickness)
	{
		DrawSolidRect(pointspritebatch, new Rectangle(rect.Left, rect.Top, rect.Width, thickness), color);
		DrawSolidRect(pointspritebatch, new Rectangle(rect.Left, rect.Bottom - thickness, rect.Width, thickness), color);
		DrawSolidRect(pointspritebatch, new Rectangle(rect.Left, rect.Top, thickness, rect.Height), color);
		DrawSolidRect(pointspritebatch, new Rectangle(rect.Right - thickness, rect.Top, thickness, rect.Height), color);
	}

	private static void DrawSolidRect(SpriteBatch pointspritebatch, Rectangle rect, Color color)
	{
		if (rect.Width > 0 && rect.Height > 0)
		{
			pointspritebatch.Draw(AssetContainer.SpriteSheet, new Vector2(rect.X, rect.Y), Game1.WHitePixelRect, color, 0f, Vector2.Zero, new Vector2(rect.Width, rect.Height), SpriteEffects.None, 0f);
		}
	}

	private static Rectangle RefToScreenRect(Rectangle referenceRect)
	{
		Vector2 topLeft = RenderMath.Reposition(new Vector2(referenceRect.Left, referenceRect.Top));
		Vector2 bottomRight = RenderMath.Reposition(new Vector2(referenceRect.Right, referenceRect.Bottom));
		return new Rectangle((int)Math.Round(topLeft.X), (int)Math.Round(topLeft.Y), (int)Math.Round(bottomRight.X - topLeft.X), (int)Math.Round(bottomRight.Y - topLeft.Y));
	}

	private static Color ToColour(Vector3 colour)
	{
		return new Color(colour.X, colour.Y, colour.Z);
	}
}
