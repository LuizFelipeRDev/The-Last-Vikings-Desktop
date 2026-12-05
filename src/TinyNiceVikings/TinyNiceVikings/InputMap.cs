using Microsoft.Xna.Framework.Input;
using SEngine.Input;

namespace TinyNiceVikings;

internal class InputMap
{
	private bool rightMouseWasDown;

	public bool DebugSpeedUpTapped;

	public bool DebugPauseTapped;

	public bool AutoScrollWorld;

	public bool AddInventoryTapped;

	public bool DebugSkipGameTapped;

	public bool FireWeapon;

	public bool DebugRotate;

	public bool DebugToggleTrackerHasBeenClaimed;

	public bool BackTapped;

	public void ConsumBackButton()
	{
		BackTapped = false;
	}

	public void UpdateInputMap(GenericInput genericinput)
	{
		PC_KeyState.SetUpKeyboardState();
		if (PC_KeyState.P_PressedThisFrame)
		{
			DebugPauseTapped = true;
		}
		else
		{
			DebugPauseTapped = false;
		}
		if (PC_KeyState.S_PressedThisFrame)
		{
			DebugSpeedUpTapped = true;
		}
		else
		{
			DebugSpeedUpTapped = false;
		}
		if (PC_KeyState.Enter_Pressed)
		{
			DebugSkipGameTapped = true;
		}
		else
		{
			DebugSkipGameTapped = false;
		}
		if (PC_KeyState.Spacebar_PressedThisFrame)
		{
			AutoScrollWorld = true;
		}
		else
		{
			AutoScrollWorld = false;
		}
		if (PC_KeyState.E_PressedThisFrame || PC_KeyState.Q_PressedThisFrame)
		{
			FireWeapon = true;
		}
		else
		{
			FireWeapon = false;
		}
		if (PC_KeyState.I_PressedThisFrame)
		{
			AddInventoryTapped = true;
		}
		else
		{
			AddInventoryTapped = false;
		}
		if (PC_KeyState.R_PressedThisFrame)
		{
			DebugRotate = true;
		}
		else
		{
			DebugRotate = false;
		}
		if (PC_KeyState.B_PressedThisFrame)
		{
			DebugToggleTrackerHasBeenClaimed = true;
		}
		else
		{
			DebugToggleTrackerHasBeenClaimed = false;
		}
		BackTapped = false;
		BackTapped |= genericinput.mobilbuttonstate.MobileBackButtonIsTapped;
		if (!BackTapped)
		{
			// On Android this was the hardware back button. On desktop the
			// equivalent is Escape (or right-click), which closes menus and
			// skips cutscenes.
			BackTapped |= PC_KeyState.Escape_PressedThisFrame;
		}
		bool rightMouseDown = Mouse.GetState().RightButton == ButtonState.Pressed;
		if (rightMouseDown && !rightMouseWasDown)
		{
			BackTapped = true;
		}
		rightMouseWasDown = rightMouseDown;
	}
}
