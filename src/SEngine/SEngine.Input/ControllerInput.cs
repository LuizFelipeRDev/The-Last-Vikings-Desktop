using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace SEngine.Input;

/// <summary>
/// Desktop gamepad support for the touch-driven UI. When enabled from the F1
/// Input Configuration overlay, an Xbox-style controller drives the same input
/// the desktop already understands: the left stick moves a virtual pointer
/// that acts like the mouse, the D-pad mirrors the arrow keys, A clicks at the
/// pointer, B goes back (Esc), X interacts / fires (E) and Y holds Space.
/// </summary>
public static class ControllerInput
{
	private const float StickDeadZone = 0.25f;

	private const float PointerSpeedScreenHeightsPerSecond = 1.15f;

	public static bool Enabled;

	public static bool IsConnected { get; private set; }

	public static bool PointerVisible => Enabled && IsConnected && pointerInitialized;

	public static Vector2 PointerScreenPosition => pointerScreenPosition;

	public static bool PointerDown { get; private set; }

	public static bool BackHeld { get; private set; }

	public static bool InteractHeld { get; private set; }

	public static bool SpaceHeld { get; private set; }

	public static bool DpadLeft { get; private set; }

	public static bool DpadRight { get; private set; }

	public static bool DpadUp { get; private set; }

	public static bool DpadDown { get; private set; }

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
		PointerDown = pad.Buttons.A == ButtonState.Pressed;
		BackHeld = pad.Buttons.B == ButtonState.Pressed;
		InteractHeld = pad.Buttons.X == ButtonState.Pressed;
		SpaceHeld = pad.Buttons.Y == ButtonState.Pressed;
		DpadLeft = pad.DPad.Left == ButtonState.Pressed;
		DpadRight = pad.DPad.Right == ButtonState.Pressed;
		DpadUp = pad.DPad.Up == ButtonState.Pressed;
		DpadDown = pad.DPad.Down == ButtonState.Pressed;
	}

	/// <summary>Forgets the virtual pointer so the next enabled frame centres it.</summary>
	public static void ResetPointer()
	{
		pointerInitialized = false;
		ClearState();
	}

	private static void ClearState()
	{
		PointerDown = false;
		BackHeld = false;
		InteractHeld = false;
		SpaceHeld = false;
		DpadLeft = false;
		DpadRight = false;
		DpadUp = false;
		DpadDown = false;
	}
}
