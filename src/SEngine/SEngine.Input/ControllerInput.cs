using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using PadButton = Microsoft.Xna.Framework.Input.Buttons;

namespace SEngine.Input;

public enum ControllerAction
{
	Click,
	Interact,
	Fire,
	Space,
	Menu
}

/// <summary>
/// Desktop gamepad support for the touch-driven UI. When enabled from the F1
/// Input Configuration overlay, an Xbox-style controller drives the same input
/// the desktop already understands: the left stick moves a virtual pointer
/// that acts like the mouse, the D-pad mirrors the arrow keys, the remappable
/// action buttons click at the pointer, interact / confirm (E), fire (Q) and
/// hold Space, B always goes back (Esc), and the menu action (Start by
/// default) opens the town shortcut menu.
/// </summary>
public static class ControllerInput
{
	private const float StickDeadZone = 0.25f;

	private const float PointerSpeedScreenHeightsPerSecond = 1.15f;

	private const float TriggerPressThreshold = 0.5f;

	private const PadButton BackButton = PadButton.B;

	private const PadButton ActionButtonMask = PadButton.A | PadButton.X | PadButton.Y | PadButton.LeftShoulder | PadButton.RightShoulder | PadButton.LeftTrigger | PadButton.RightTrigger | PadButton.Start;

	private static readonly PadButton[] DefaultMappedButtons = new PadButton[5]
	{
		PadButton.A,
		PadButton.RightTrigger,
		PadButton.LeftTrigger,
		PadButton.Y,
		PadButton.Start
	};

	private static readonly PadButton[] MappedButtons = new PadButton[5]
	{
		PadButton.A,
		PadButton.RightTrigger,
		PadButton.LeftTrigger,
		PadButton.Y,
		PadButton.Start
	};

	private static PadButton previousMappableButtons;

	private static bool previousMenuDown;

	public static bool Enabled;

	public static bool IsConnected { get; private set; }

	public static bool PointerVisible => Enabled && IsConnected && pointerInitialized;

	public static Vector2 PointerScreenPosition => pointerScreenPosition;

	public static bool PointerDown { get; private set; }

	public static bool BackHeld { get; private set; }

	/// <summary>The town menu action; Start by default, remappable in F1.</summary>
	public static bool MenuHeld { get; private set; }

	public static bool MenuPressedThisFrame { get; private set; }

	public static bool InteractHeld { get; private set; }

	public static bool FireHeld { get; private set; }

	public static bool SpaceHeld { get; private set; }

	public static bool DpadLeft { get; private set; }

	public static bool DpadRight { get; private set; }

	public static bool DpadUp { get; private set; }

	public static bool DpadDown { get; private set; }

	public static PadButton MappableButtonsHeld { get; private set; }

	public static PadButton MappableButtonsPressedThisFrame { get; private set; }

	private static bool pointerInitialized;

	private static Vector2 pointerScreenPosition;

	/// <summary>
	/// Reads the first gamepad once per frame. Called from TouchInput before
	/// any of the desktop touch or keyboard state is rebuilt.
	/// </summary>
	public static void Update(float deltaTime)
	{
		GamePadState pad = GamePad.GetState(PlayerIndex.One);
		IsConnected = pad.IsConnected;
		PadButton mappableButtons = (IsConnected ? GetMappableButtons(pad) : PadButton.None);
		MappableButtonsHeld = mappableButtons;
		MappableButtonsPressedThisFrame = mappableButtons & ~previousMappableButtons;
		previousMappableButtons = mappableButtons;
		bool menuDown = IsConnected && IsMappedButtonHeld(pad, MappedButtons[(int)ControllerAction.Menu]);
		bool menuPressedThisFrame = menuDown && !previousMenuDown;
		previousMenuDown = menuDown;
		if (!Enabled || !IsConnected)
		{
			ClearState();
			return;
		}
		if (!pointerInitialized)
		{
			pointerScreenPosition = new Vector2(SEngine.Game1.ScreenResolution.X * 0.5f, SEngine.Game1.ScreenResolution.Y * 0.5f);
			pointerInitialized = true;
		}
		Vector2 move = pad.ThumbSticks.Left;
		if (move.Length() < StickDeadZone)
		{
			move = Vector2.Zero;
		}
		if (move.LengthSquared() > 1f)
		{
			move.Normalize();
		}
		float elapsed = Math.Min(deltaTime, 0.05f);
		float speed = SEngine.Game1.ScreenResolution.Y * PointerSpeedScreenHeightsPerSecond;
		pointerScreenPosition.X += move.X * speed * elapsed;
		pointerScreenPosition.Y -= move.Y * speed * elapsed;
		pointerScreenPosition.X = MathHelper.Clamp(pointerScreenPosition.X, 0f, Math.Max(0f, SEngine.Game1.ScreenResolution.X - 1f));
		pointerScreenPosition.Y = MathHelper.Clamp(pointerScreenPosition.Y, 0f, Math.Max(0f, SEngine.Game1.ScreenResolution.Y - 1f));
		PointerDown = IsMappedButtonHeld(pad, MappedButtons[(int)ControllerAction.Click]);
		BackHeld = pad.IsButtonDown(BackButton);
		InteractHeld = IsMappedButtonHeld(pad, MappedButtons[(int)ControllerAction.Interact]);
		FireHeld = IsMappedButtonHeld(pad, MappedButtons[(int)ControllerAction.Fire]);
		SpaceHeld = IsMappedButtonHeld(pad, MappedButtons[(int)ControllerAction.Space]);
		DpadLeft = pad.DPad.Left == ButtonState.Pressed;
		DpadRight = pad.DPad.Right == ButtonState.Pressed;
		DpadUp = pad.DPad.Up == ButtonState.Pressed;
		DpadDown = pad.DPad.Down == ButtonState.Pressed;
		MenuHeld = menuDown;
		MenuPressedThisFrame = menuPressedThisFrame;
	}

	public static PadButton GetMappedButton(ControllerAction action)
	{
		int index = (int)action;
		if (index < 0 || index >= MappedButtons.Length)
		{
			return PadButton.None;
		}
		return MappedButtons[index];
	}

	/// <summary>
	/// Assigns an action button (A, X, Y, LB, RB, LT or RT) to a controller
	/// action. If another action already uses that button, the two actions
	/// swap so every action keeps its own button. B stays reserved for Back.
	/// </summary>
	public static void SetMappedButton(ControllerAction action, PadButton button)
	{
		int index = (int)action;
		if (index < 0 || index >= MappedButtons.Length || !IsActionButton(button) || MappedButtons[index] == button)
		{
			return;
		}
		for (int i = 0; i < MappedButtons.Length; i++)
		{
			if (i != index && MappedButtons[i] == button)
			{
				MappedButtons[i] = MappedButtons[index];
				break;
			}
		}
		MappedButtons[index] = button;
	}

	public static void SetMappings(PadButton click, PadButton interact, PadButton fire, PadButton space, PadButton menu)
	{
		if (!IsActionButton(click) || !IsActionButton(interact) || !IsActionButton(fire) || !IsActionButton(space) || !IsActionButton(menu) || !AllDistinct(click, interact, fire, space, menu))
		{
			ResetMappings();
			return;
		}
		MappedButtons[(int)ControllerAction.Click] = click;
		MappedButtons[(int)ControllerAction.Interact] = interact;
		MappedButtons[(int)ControllerAction.Fire] = fire;
		MappedButtons[(int)ControllerAction.Space] = space;
		MappedButtons[(int)ControllerAction.Menu] = menu;
	}

	private static bool AllDistinct(PadButton a, PadButton b, PadButton c, PadButton d, PadButton e)
	{
		return a != b && a != c && a != d && a != e && b != c && b != d && b != e && c != d && c != e && d != e;
	}

	public static void ResetMappings()
	{
		Array.Copy(DefaultMappedButtons, MappedButtons, MappedButtons.Length);
	}

	public static bool IsActionButton(PadButton button)
	{
		return (button & ~ActionButtonMask) == PadButton.None && button != PadButton.None;
	}

	/// <summary>Forgets the virtual pointer so the next enabled frame centres it.</summary>
	public static void ResetPointer()
	{
		pointerInitialized = false;
		ClearState();
	}

	private static bool IsMappedButtonHeld(GamePadState pad, PadButton button)
	{
		if (button == PadButton.LeftTrigger)
		{
			return pad.Triggers.Left >= TriggerPressThreshold;
		}
		if (button == PadButton.RightTrigger)
		{
			return pad.Triggers.Right >= TriggerPressThreshold;
		}
		return pad.IsButtonDown(button);
	}

	private static PadButton GetMappableButtons(GamePadState pad)
	{
		PadButton buttons = PadButton.None;
		if (pad.IsButtonDown(PadButton.A))
		{
			buttons |= PadButton.A;
		}
		if (pad.IsButtonDown(PadButton.X))
		{
			buttons |= PadButton.X;
		}
		if (pad.IsButtonDown(PadButton.Y))
		{
			buttons |= PadButton.Y;
		}
		if (pad.IsButtonDown(PadButton.LeftShoulder))
		{
			buttons |= PadButton.LeftShoulder;
		}
		if (pad.IsButtonDown(PadButton.RightShoulder))
		{
			buttons |= PadButton.RightShoulder;
		}
		if (pad.Triggers.Left >= TriggerPressThreshold)
		{
			buttons |= PadButton.LeftTrigger;
		}
		if (pad.Triggers.Right >= TriggerPressThreshold)
		{
			buttons |= PadButton.RightTrigger;
		}
		if (pad.IsButtonDown(PadButton.Start))
		{
			buttons |= PadButton.Start;
		}
		return buttons;
	}

	private static void ClearState()
	{
		PointerDown = false;
		BackHeld = false;
		MenuHeld = false;
		MenuPressedThisFrame = false;
		InteractHeld = false;
		FireHeld = false;
		SpaceHeld = false;
		DpadLeft = false;
		DpadRight = false;
		DpadUp = false;
		DpadDown = false;
	}
}
