using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace SEngine.Input;

public class GenericInput
{
	public MobileButtonState_PreMap mobilbuttonstate;

	private bool usingMobileButtons;

	public GamePadState currentState;

	public bool Controller_StartButtonHeld;

	public bool Controller_StartButtonReleased;

	public bool Controller_StartButtonPressedThisFrame;

	public bool Controller_BackButtonHeld;

	public bool Controller_BackButtonReleased;

	public bool Controller_BackButtonPressedThisFrame;

	public bool Controller_Xbox_A_ButtonHeld;

	public bool Controller_Xbox_A_ButtonReleased;

	public bool Controller_Xbox_A_PressedThisFrame;

	public bool Controller_Xbox_B_ButtonHeld;

	public bool Controller_Xbox_B_ButtonReleased;

	public bool Controller_Xbox_B_PressedThisFrame;

	public bool Controller_Xbox_X_ButtonHeld;

	public bool Controller_Xbox_X_ButtonReleased;

	public bool Controller_Xbox_X_PressedThisFrame;

	public bool Controller_Xbox_Y_ButtonHeld;

	public bool Controller_Xbox_Y_ButtonReleased;

	public bool Controller_Xbox_Y_PressedThisFrame;

	public bool Controller_R1_ButtonHeld;

	public bool Controller_R1_ButtonReleased;

	public bool Controller_R1_PressedThisFrame;

	public bool Controller_R2_ButtonHeld;

	public bool Controller_R2_ButtonReleased;

	public bool Controller_R2_PressedThisFrame;

	public bool Controller_R3_ButtonHeld;

	public bool Controller_R3_ButtonReleased;

	public bool Controller_R3_PressedThisFrame;

	public bool Controller_L1_ButtonHeld;

	public bool Controller_L1_ButtonReleased;

	public bool Controller_L1_PressedThisFrame;

	public bool Controller_L2_ButtonHeld;

	public bool Controller_L2_ButtonReleased;

	public bool Controller_L2_PressedThisFrame;

	public bool Controller_L3_ButtonHeld;

	public bool Controller_L3_ButtonReleased;

	public bool Controller_L3_PressedThisFrame;

	public bool AnyButtonPressedThisFrame;

	public bool AnyButtonHeldPressedThisFrame;

	public bool Controller_DPadUpHeld;

	public bool Controller_DPadUpPressedThisFrame;

	public bool Controller_DPadUpReleasedThisFrame;

	public bool Controller_DPadDownHeld;

	public bool Controller_DPadDownPressedThisFrame;

	public bool Controller_DPadDownReleasedThisFrame;

	public bool Controller_DPadLeftHeld;

	public bool Controller_DPadLeftPressedThisFrame;

	public bool Controller_DPadLeftReleasedThisFrame;

	public bool Controller_DPadRightHeld;

	public bool Controller_DPadRightPressedThisFrame;

	public bool Controller_DPadRightReleasedThisFrame;

	public Vector2 LStick_Raw;

	public Vector2 LStick_Filtered;

	public Vector2 RStick_Raw;

	public Vector2 RStick_Filtered;

	public float LTriggerAnalogueFilterred;

	public float RTriggerAnalogueFilterred;

	public static float SafeZone = 0.1f;

	public float R2_AnalogueValue;

	public float L2_AnalogueValue;

	public GamePadState_PreMap gamepadstate = new GamePadState_PreMap();

	public static GamePadState[] GamePadStates = new GamePadState[4];

	public GenericInput(bool EnableMobileButtons = true)
	{
		if (EnableMobileButtons)
		{
			usingMobileButtons = true;
			mobilbuttonstate = new MobileButtonState_PreMap();
		}
	}

	public void UpdateGenericInput(PlayerIndex playerindex)
	{
		currentState = GamePad.GetState(playerindex);
		GamePadStates[(int)playerindex] = currentState;
		SetUpMobileButtons(currentState);
		if (currentState.IsConnected)
		{
			if (gamepadstate == null)
			{
				gamepadstate = new GamePadState_PreMap();
			}
			gamepadstate.SetNewState(currentState);
		}
		PC_KeyState.UpdateKeyboardState(ref Controller_Xbox_A_ButtonHeld, ref Controller_Xbox_A_ButtonReleased, ref Controller_Xbox_A_PressedThisFrame, currentState.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.A), currentState.IsButtonUp(Microsoft.Xna.Framework.Input.Buttons.A));
		PC_KeyState.UpdateKeyboardState(ref Controller_Xbox_B_ButtonHeld, ref Controller_Xbox_B_ButtonReleased, ref Controller_Xbox_B_PressedThisFrame, currentState.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.B), currentState.IsButtonUp(Microsoft.Xna.Framework.Input.Buttons.B));
		PC_KeyState.UpdateKeyboardState(ref Controller_Xbox_X_ButtonHeld, ref Controller_Xbox_X_ButtonReleased, ref Controller_Xbox_X_PressedThisFrame, currentState.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.X), currentState.IsButtonUp(Microsoft.Xna.Framework.Input.Buttons.X));
		PC_KeyState.UpdateKeyboardState(ref Controller_Xbox_Y_ButtonHeld, ref Controller_Xbox_Y_ButtonReleased, ref Controller_Xbox_Y_PressedThisFrame, currentState.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.Y), currentState.IsButtonUp(Microsoft.Xna.Framework.Input.Buttons.Y));
		PC_KeyState.UpdateKeyboardState(ref Controller_L1_ButtonHeld, ref Controller_L1_ButtonReleased, ref Controller_L1_PressedThisFrame, currentState.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.LeftShoulder), currentState.IsButtonUp(Microsoft.Xna.Framework.Input.Buttons.LeftShoulder));
		PC_KeyState.UpdateKeyboardState(ref Controller_L2_ButtonHeld, ref Controller_L2_ButtonReleased, ref Controller_L2_PressedThisFrame, currentState.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.LeftTrigger), currentState.IsButtonUp(Microsoft.Xna.Framework.Input.Buttons.LeftTrigger));
		PC_KeyState.UpdateKeyboardState(ref Controller_L3_ButtonHeld, ref Controller_L3_ButtonReleased, ref Controller_L3_PressedThisFrame, currentState.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.LeftStick), currentState.IsButtonUp(Microsoft.Xna.Framework.Input.Buttons.LeftStick));
		PC_KeyState.UpdateKeyboardState(ref Controller_R1_ButtonHeld, ref Controller_R1_ButtonReleased, ref Controller_R1_PressedThisFrame, currentState.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.RightShoulder), currentState.IsButtonUp(Microsoft.Xna.Framework.Input.Buttons.RightShoulder));
		PC_KeyState.UpdateKeyboardState(ref Controller_R2_ButtonHeld, ref Controller_R2_ButtonReleased, ref Controller_R2_PressedThisFrame, currentState.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.RightTrigger), currentState.IsButtonUp(Microsoft.Xna.Framework.Input.Buttons.RightTrigger));
		PC_KeyState.UpdateKeyboardState(ref Controller_R3_ButtonHeld, ref Controller_R3_ButtonReleased, ref Controller_R3_PressedThisFrame, currentState.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.RightStick), currentState.IsButtonUp(Microsoft.Xna.Framework.Input.Buttons.RightStick));
		PC_KeyState.UpdateKeyboardState(ref Controller_StartButtonHeld, ref Controller_StartButtonReleased, ref Controller_StartButtonPressedThisFrame, currentState.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.Start), currentState.IsButtonUp(Microsoft.Xna.Framework.Input.Buttons.Start));
		PC_KeyState.UpdateKeyboardState(ref Controller_BackButtonHeld, ref Controller_BackButtonReleased, ref Controller_BackButtonPressedThisFrame, currentState.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.Back), currentState.IsButtonUp(Microsoft.Xna.Framework.Input.Buttons.Back));
		PC_KeyState.UpdateKeyboardState(ref Controller_DPadUpHeld, ref Controller_DPadUpPressedThisFrame, ref Controller_DPadUpReleasedThisFrame, currentState.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.DPadUp), currentState.IsButtonUp(Microsoft.Xna.Framework.Input.Buttons.DPadUp));
		PC_KeyState.UpdateKeyboardState(ref Controller_DPadDownHeld, ref Controller_DPadDownPressedThisFrame, ref Controller_DPadUpReleasedThisFrame, currentState.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.DPadDown), currentState.IsButtonUp(Microsoft.Xna.Framework.Input.Buttons.DPadDown));
		PC_KeyState.UpdateKeyboardState(ref Controller_DPadLeftHeld, ref Controller_DPadLeftPressedThisFrame, ref Controller_DPadLeftReleasedThisFrame, currentState.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.DPadLeft), currentState.IsButtonUp(Microsoft.Xna.Framework.Input.Buttons.DPadLeft));
		PC_KeyState.UpdateKeyboardState(ref Controller_DPadRightHeld, ref Controller_DPadRightPressedThisFrame, ref Controller_DPadRightReleasedThisFrame, currentState.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.DPadRight), currentState.IsButtonUp(Microsoft.Xna.Framework.Input.Buttons.DPadRight));
		AnyButtonPressedThisFrame = Controller_Xbox_A_PressedThisFrame || Controller_Xbox_B_PressedThisFrame || Controller_Xbox_X_PressedThisFrame || Controller_Xbox_Y_PressedThisFrame || Controller_StartButtonPressedThisFrame || Controller_L1_PressedThisFrame || Controller_R1_PressedThisFrame || Controller_DPadUpPressedThisFrame || Controller_DPadDownPressedThisFrame || Controller_DPadLeftPressedThisFrame || Controller_DPadRightPressedThisFrame;
		LStick_Raw = currentState.ThumbSticks.Left;
		RStick_Raw = currentState.ThumbSticks.Right;
		LStick_Filtered = LStick_Raw;
		RStick_Filtered = RStick_Raw;
		FilterInput(ref LStick_Filtered);
		FilterInput(ref RStick_Filtered);
		R2_AnalogueValue = currentState.Triggers.Right;
		L2_AnalogueValue = currentState.Triggers.Left;
		FilterTrigger(L2_AnalogueValue, ref LTriggerAnalogueFilterred);
		FilterTrigger(R2_AnalogueValue, ref RTriggerAnalogueFilterred);
	}

	private static void FilterTrigger(float RawValue, ref float FilterredValue)
	{
		if (RawValue > 0.1f)
		{
			FilterredValue = RawValue;
		}
		else
		{
			FilterredValue = 0f;
		}
	}

	private static void FilterInput(ref Vector2 Stick)
	{
		if (Math.Abs(Stick.X) < SafeZone)
		{
			Stick.X = 0f;
		}
		if (Math.Abs(Stick.Y) < SafeZone)
		{
			Stick.Y = 0f;
		}
	}

	public void SetUpMobileButtons(GamePadState currentStateP1)
	{
		if (usingMobileButtons)
		{
			mobilbuttonstate.SetNewState(currentStateP1);
		}
	}
}
