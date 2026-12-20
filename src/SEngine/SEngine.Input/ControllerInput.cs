using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace SEngine.Input;

/// <summary>
/// Desktop gamepad support for the touch-driven UI. When enabled from the F1
/// Input Configuration overlay, an Xbox-style controller drives a virtual
/// pointer that the game already treats like the mouse: left stick / D-pad
/// move it, A taps, B goes back and X presses E (interact / fire).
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
			PointerDown = false;
			BackHeld = false;
			InteractHeld = false;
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
		if (pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.DPadLeft))
		{
			move.X = -1f;
		}
		else if (pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.DPadRight))
		{
			move.X = 1f;
		}
		if (pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.DPadUp))
		{
			move.Y = 1f;
		}
		else if (pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.DPadDown))
		{
			move.Y = -1f;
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
		PointerDown = pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.A);
		BackHeld = pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.B);
		InteractHeld = pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.X);
	}

	/// <summary>Forgets the virtual pointer so the next enabled frame centres it.</summary>
	public static void ResetPointer()
	{
		pointerInitialized = false;
		PointerDown = false;
		BackHeld = false;
		InteractHeld = false;
	}
}
