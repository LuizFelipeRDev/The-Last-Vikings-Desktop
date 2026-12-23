using System;
using System.IO;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SEngine;
using SEngine.FileInOut;
using SEngine.Input;
using TinyNiceVikings.GenericUI;
using PadButton = Microsoft.Xna.Framework.Input.Buttons;

namespace TinyNiceVikings;

/// <summary>
/// F1 input configuration overlay. The first option enables a gamepad, which
/// drives the virtual pointer in SEngine.Input.ControllerInput. Five rows let
/// the player remap the action buttons (click, interact/confirm, fire, Space
/// and the town menu); B is always reserved for Back. The choices are stored
/// in a small text file next to the save so they survive sessions and never
/// touch the save format.
/// </summary>
internal static class InputConfigMenu
{
	private const string ConfigFileName = "InputConfig.txt";

	private const int ActionCount = 5;

	private static readonly string[] ActionNames = new string[ActionCount]
	{
		"CLICK AT POINTER",
		"INTERACT / CONFIRM (E)",
		"FIRE WEAPON (Q)",
		"SPACE / ROW (NAVIGATION)",
		"OPEN TOWN MENU"
	};

	internal static bool IsOpen;

	private static bool loaded;

	private static int remappingAction = -1;

	private static bool waitingForButtonRelease;

	// Reference-screen layout (1024x768).
	private static readonly Rectangle PanelRef = new Rectangle(212, 92, 600, 620);

	private static readonly Rectangle ToggleRef = new Rectangle(252, 162, 520, 56);

	private static readonly Rectangle[] RemapRowRefs = new Rectangle[ActionCount]
	{
		new Rectangle(252, 376, 520, 36),
		new Rectangle(252, 418, 520, 36),
		new Rectangle(252, 460, 520, 36),
		new Rectangle(252, 502, 520, 36),
		new Rectangle(252, 544, 520, 36)
	};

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
		if (!IsOpen)
		{
			CancelRemap();
		}
	}

	internal static void Update(Player player)
	{
		EnsureLoaded();
		if (!IsOpen)
		{
			CancelRemap();
			return;
		}
		TouchInput touchinput = player?.player?.touchinput;
		if (touchinput != null)
		{
			Vector2 tap = FindFirstTap(touchinput);
			if (remappingAction < 0 && tap.X >= 0f && tap.Y >= 0f)
			{
				if (ToggleRef.Contains((int)tap.X, (int)tap.Y))
				{
					SetControllerEnabled(!ControllerInput.Enabled);
				}
				else
				{
					for (int i = 0; i < RemapRowRefs.Length; i++)
					{
						if (RemapRowRefs[i].Contains((int)tap.X, (int)tap.Y))
						{
							BeginRemap(i);
							break;
						}
					}
				}
			}
			// Consume input so clicks and held touches never reach the screen
			// behind the overlay.
			ConsumeTouch(touchinput);
		}
		UpdateRemap();
		if (player?.inputmap != null && player.inputmap.BackTapped)
		{
			if (remappingAction >= 0)
			{
				CancelRemap();
			}
			else
			{
				IsOpen = false;
			}
			player.inputmap.ConsumBackButton();
		}
		ConsumeGameKeyboardInput(player);
	}

	private static Vector2 FindFirstTap(TouchInput touchinput)
	{
		if (touchinput.MultiTouchTapArray == null)
		{
			return new Vector2(-10000f, -10000f);
		}
		for (int i = 0; i < touchinput.MultiTouchTapArray.Length; i++)
		{
			Vector2 tap = touchinput.MultiTouchTapArray[i];
			if (tap.X >= 0f && tap.Y >= 0f)
			{
				return tap;
			}
		}
		return new Vector2(-10000f, -10000f);
	}

	private static void ConsumeTouch(TouchInput touchinput)
	{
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

	/// <summary>
	/// The game reads several PC_KeyState flashes directly during the state
	/// update that follows this overlay. Clear them so keyboard keys and the
	/// controller buttons pressed while remapping never act behind the panel.
	/// Held flags are kept so a held button does not repeat its press.
	/// </summary>
	private static void ConsumeGameKeyboardInput(Player player)
	{
		PC_KeyState.Up_Pressed = false;
		PC_KeyState.Down_Pressed = false;
		PC_KeyState.Left_Pressed = false;
		PC_KeyState.Right_Pressed = false;
		PC_KeyState.E_PressedThisFrame = false;
		PC_KeyState.Q_PressedThisFrame = false;
		PC_KeyState.Spacebar_PressedThisFrame = false;
		PC_KeyState.Enter_Pressed = false;
		PC_KeyState.Escape_PressedThisFrame = false;
		PC_KeyState.A_PressedThisFrame = false;
		PC_KeyState.D_PressedThisFrame = false;
		PC_KeyState.W_PressedThisFrame = false;
		PC_KeyState.S_PressedThisFrame = false;
		if (player?.inputmap != null)
		{
			player.inputmap.FireWeapon = false;
			player.inputmap.AutoScrollWorld = false;
			player.inputmap.DebugSkipGameTapped = false;
			player.inputmap.DebugSpeedUpTapped = false;
			player.inputmap.DebugPauseTapped = false;
		}
	}

	private static void BeginRemap(int actionIndex)
	{
		remappingAction = actionIndex;
		// The click that opened the row may have come from a controller action
		// button (the virtual pointer). Wait for every mappable button to be
		// released before accepting the new assignment.
		waitingForButtonRelease = ControllerInput.MappableButtonsHeld != PadButton.None;
	}

	private static void CancelRemap()
	{
		remappingAction = -1;
		waitingForButtonRelease = false;
	}

	private static void UpdateRemap()
	{
		if (remappingAction < 0)
		{
			waitingForButtonRelease = false;
			return;
		}
		if (waitingForButtonRelease)
		{
			if (ControllerInput.MappableButtonsHeld == PadButton.None)
			{
				waitingForButtonRelease = false;
			}
			return;
		}
		PadButton pressed = ControllerInput.MappableButtonsPressedThisFrame;
		PadButton actionButton = PadButton.None;
		if ((pressed & PadButton.A) != PadButton.None)
		{
			actionButton = PadButton.A;
		}
		else if ((pressed & PadButton.X) != PadButton.None)
		{
			actionButton = PadButton.X;
		}
		else if ((pressed & PadButton.Y) != PadButton.None)
		{
			actionButton = PadButton.Y;
		}
		else if ((pressed & PadButton.LeftShoulder) != PadButton.None)
		{
			actionButton = PadButton.LeftShoulder;
		}
		else if ((pressed & PadButton.RightShoulder) != PadButton.None)
		{
			actionButton = PadButton.RightShoulder;
		}
		else if ((pressed & PadButton.LeftTrigger) != PadButton.None)
		{
			actionButton = PadButton.LeftTrigger;
		}
		else if ((pressed & PadButton.RightTrigger) != PadButton.None)
		{
			actionButton = PadButton.RightTrigger;
		}
		else if ((pressed & PadButton.Start) != PadButton.None)
		{
			actionButton = PadButton.Start;
		}
		if (actionButton == PadButton.None)
		{
			return;
		}
		ControllerInput.SetMappedButton((ControllerAction)remappingAction, actionButton);
		CancelRemap();
		Save();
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
		PadButton click = PadButton.A;
		PadButton interact = PadButton.RightTrigger;
		PadButton fire = PadButton.LeftTrigger;
		PadButton space = PadButton.Y;
		PadButton menu = PadButton.Start;
		bool fireConfigured = false;
		try
		{
			string path = FilePathUtils.GetWritableFilePath_Android(ConfigFileName);
			if (File.Exists(path))
			{
				string[] lines = File.ReadAllLines(path);
				for (int i = 0; i < lines.Length; i++)
				{
					string line = lines[i].Trim();
					int separator = line.IndexOf('=');
					if (separator <= 0)
					{
						continue;
					}
					string key = line.Substring(0, separator).Trim().ToLowerInvariant();
					string value = line.Substring(separator + 1).Trim();
					if (key == "controller")
					{
						enabled = value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase);
					}
					else if (key == "click")
					{
						click = ParseButton(value, click);
					}
					else if (key == "interact")
					{
						interact = ParseButton(value, interact);
					}
					else if (key == "fire")
					{
						fire = ParseButton(value, fire);
						fireConfigured = true;
					}
					else if (key == "space")
					{
						space = ParseButton(value, space);
					}
					else if (key == "menu")
					{
						menu = ParseButton(value, menu);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Logger.Print("InputConfig load failed: " + ex.Message);
		}
		if (!fireConfigured || fire == click || fire == interact || fire == space || fire == menu)
		{
			fire = PickFreeButton(fire, click, interact, space, menu);
		}
		ControllerInput.Enabled = enabled;
		ControllerInput.SetMappings(click, interact, fire, space, menu);
	}

	private static PadButton PickFreeButton(PadButton preferred, PadButton used1, PadButton used2, PadButton used3, PadButton used4)
	{
		PadButton[] candidates = new PadButton[8]
		{
			preferred,
			PadButton.LeftShoulder,
			PadButton.RightShoulder,
			PadButton.LeftTrigger,
			PadButton.RightTrigger,
			PadButton.A,
			PadButton.X,
			PadButton.Y
		};
		for (int i = 0; i < candidates.Length; i++)
		{
			PadButton candidate = candidates[i];
			if (ControllerInput.IsActionButton(candidate) && candidate != used1 && candidate != used2 && candidate != used3 && candidate != used4)
			{
				return candidate;
			}
		}
		return preferred;
	}

	private static void Save()
	{
		try
		{
			string path = FilePathUtils.GetWritableFilePath_Android(ConfigFileName);
			StringBuilder builder = new StringBuilder();
			builder.AppendLine(ControllerInput.Enabled ? "controller=1" : "controller=0");
			builder.Append("click=").AppendLine(ButtonName(ControllerInput.GetMappedButton(ControllerAction.Click)));
			builder.Append("interact=").AppendLine(ButtonName(ControllerInput.GetMappedButton(ControllerAction.Interact)));
			builder.Append("fire=").AppendLine(ButtonName(ControllerInput.GetMappedButton(ControllerAction.Fire)));
			builder.Append("space=").AppendLine(ButtonName(ControllerInput.GetMappedButton(ControllerAction.Space)));
			builder.Append("menu=").AppendLine(ButtonName(ControllerInput.GetMappedButton(ControllerAction.Menu)));
			File.WriteAllText(path, builder.ToString());
		}
		catch (Exception ex)
		{
			Logger.Print("InputConfig save failed: " + ex.Message);
		}
	}

	private static PadButton ParseButton(string text, PadButton fallback)
	{
		switch (text.ToUpperInvariant())
		{
		case "A":
			return PadButton.A;
		case "X":
			return PadButton.X;
		case "Y":
			return PadButton.Y;
		case "LB":
		case "L1":
			return PadButton.LeftShoulder;
		case "RB":
		case "R1":
			return PadButton.RightShoulder;
		case "LT":
		case "L2":
			return PadButton.LeftTrigger;
		case "RT":
		case "R2":
			return PadButton.RightTrigger;
		case "START":
		case "START/BUTTON":
			return PadButton.Start;
		default:
			return fallback;
		}
	}

	private static string ButtonName(PadButton button)
	{
		return button switch
		{
			PadButton.A => "A",
			PadButton.X => "X",
			PadButton.Y => "Y",
			PadButton.LeftShoulder => "LB",
			PadButton.RightShoulder => "RB",
			PadButton.LeftTrigger => "LT",
			PadButton.RightTrigger => "RT",
			PadButton.Start => "START",
			_ => "A"
		};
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
		TextFunctions.DrawJustifiedText("INPUT CONFIGURATION", 5f, new Vector2(512f, 130f), GoldColor, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
		string toggleText = "USE CONTROLLER: " + (ControllerInput.Enabled ? "ON" : "OFF");
		TextFunctions.DrawJustifiedText(toggleText, 4f, new Vector2(512f, 190f), ControllerInput.Enabled ? GoldColor : Color.White, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
		string statusText = ControllerInput.IsConnected ? "GAMEPAD: CONNECTED" : "GAMEPAD: NOT CONNECTED";
		TextFunctions.DrawJustifiedText(statusText, 3f, new Vector2(512f, 236f), ControllerInput.IsConnected ? PaleGoldColor : GreyColor, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText("LEFT STICK: MOVE POINTER", 3f, new Vector2(512f, 270f), Color.White, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText("D-PAD: MOVE FOCUS / MENUS (ARROWS)", 3f, new Vector2(512f, 296f), Color.White, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText("B: BACK (ESC) IS FIXED", 3f, new Vector2(512f, 322f), Color.White, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText("ACTION BUTTONS: CLICK A ROW TO REMAP", 3f, new Vector2(512f, 356f), PaleGoldColor, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		for (int i = 0; i < RemapRowRefs.Length; i++)
		{
			DrawRemapRow(pointspritebatch, i);
		}
		TextFunctions.DrawJustifiedText("MAPPABLE: A / X / Y / LB / RB / LT / RT / START", 2.5f, new Vector2(512f, 600f), PaleGoldColor, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText("F1 OR ESC: CLOSE    CLICK OPTION: TOGGLE", 2.5f, new Vector2(512f, 626f), PaleGoldColor, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText("B OR ESC CANCELS A REMAP", 3f, new Vector2(512f, 652f), GreyColor, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText("SAVED OUTSIDE THE SAVE IN INPUTCONFIG.TXT", 2.5f, new Vector2(512f, 678f), GreyColor, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
	}

	private static void DrawRemapRow(SpriteBatch pointspritebatch, int index)
	{
		Rectangle row = RefToScreenRect(RemapRowRefs[index]);
		Rectangle referenceRow = RemapRowRefs[index];
		bool isRemapping = remappingAction == index;
		bool hovered = !isRemapping && IsRemapRowHovered(referenceRow);
		Color fill = (isRemapping ? new Color(0.3f, 0.24f, 0.13f) : (hovered ? new Color(0.22f, 0.27f, 0.37f) : new Color(0.16f, 0.2f, 0.28f)));
		DrawSolidRect(pointspritebatch, row, fill);
		DrawBorder(pointspritebatch, row, (isRemapping || hovered) ? GoldColor : GreyColor, 2);
		int centerY = RemapRowRefs[index].Center.Y;
		TextFunctions.DrawJustifiedText(ActionNames[index], 3f, new Vector2(400f, centerY), Color.White, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		if (isRemapping)
		{
			TextFunctions.DrawJustifiedText("PRESS BUTTON...", 2.5f, new Vector2(660f, centerY), GoldColor, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		}
		else
		{
			PadButton mapped = ControllerInput.GetMappedButton((ControllerAction)index);
			TextFunctions.DrawJustifiedText(ButtonName(mapped), 4f, new Vector2(710f, centerY), GoldColor, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
		}
	}

	private static bool IsRemapRowHovered(Rectangle referenceRow)
	{
		if (ControllerInput.PointerVisible)
		{
			Vector2 pointer = ControllerInput.PointerScreenPosition;
			Rectangle row = RefToScreenRect(referenceRow);
			return row.Contains((int)pointer.X, (int)pointer.Y);
		}
		MouseState mouse = Mouse.GetState();
		Rectangle mouseRow = RefToScreenRect(referenceRow);
		return mouseRow.Contains(mouse.X, mouse.Y);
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
