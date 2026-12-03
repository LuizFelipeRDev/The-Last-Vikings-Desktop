using Microsoft.Xna.Framework.Input;

namespace SEngine.Input;

public class GamePadState_PreMap
{
	public bool IsConnected;

	public bool A_buttonPressed;

	public bool B_buttonPressed;

	public bool X_buttonPressed;

	public bool Y_buttonPressed;

	public bool A_buttonHeld;

	public bool B_buttonHeld;

	public bool X_buttonHeld;

	public bool Y_buttonHeld;

	public bool A_buttonReleased;

	public bool B_buttonReleased;

	public bool X_buttonReleased;

	public bool Y_buttonReleased;

	public bool L3_Pressed;

	public bool L3_Held;

	public bool L3_Released;

	public bool R3_Pressed;

	public bool R3_Held;

	public bool R3_Released;

	public bool startbutton_pressed;

	public bool startbutton_held;

	public bool startbutton_released;

	public bool selectbutton_pressed;

	public bool selectbutton_released;

	public bool selectbutton_held;

	public bool LB_Pressed;

	public bool LB_Held;

	public bool RB_Pressed;

	public bool RB_Held;

	public bool DPad_L_Pressed;

	public bool DPad_L_Held;

	public bool DPad_L_Released;

	public bool DPad_U_Pressed;

	public bool DPad_U_Held;

	public bool DPad_U_Released;

	public bool DPad_R_Pressed;

	public bool DPad_R_Held;

	public bool DPad_R_Released;

	public bool DPad_D_Pressed;

	public bool DPad_D_Held;

	public bool DPad_D_Released;

	public void SetNewState(GamePadState padstate)
	{
		IsConnected = true;
		if (padstate.Buttons.A == ButtonState.Pressed)
		{
			A_buttonReleased = false;
			A_buttonPressed = false;
			if (!A_buttonHeld)
			{
				A_buttonPressed = true;
			}
			A_buttonHeld = true;
		}
		else
		{
			A_buttonReleased = false;
			if (A_buttonHeld)
			{
				A_buttonReleased = true;
			}
			else
			{
				A_buttonReleased = false;
			}
			A_buttonHeld = false;
			A_buttonPressed = false;
		}
		UpdateButtonState(ref B_buttonHeld, ref B_buttonReleased, ref B_buttonPressed, padstate.Buttons.B == ButtonState.Pressed);
		UpdateButtonState(ref X_buttonHeld, ref X_buttonReleased, ref X_buttonPressed, padstate.Buttons.X == ButtonState.Pressed);
		UpdateButtonState(ref Y_buttonHeld, ref Y_buttonReleased, ref Y_buttonPressed, padstate.Buttons.Y == ButtonState.Pressed);
		UpdateButtonState(ref L3_Held, ref L3_Released, ref L3_Pressed, padstate.Buttons.LeftStick == ButtonState.Pressed);
		UpdateButtonState(ref R3_Held, ref R3_Released, ref R3_Pressed, padstate.Buttons.RightStick == ButtonState.Pressed);
		UpdateButtonState(ref startbutton_held, ref startbutton_released, ref startbutton_pressed, padstate.Buttons.Start == ButtonState.Pressed);
		UpdateButtonState(ref DPad_L_Held, ref DPad_L_Released, ref DPad_L_Pressed, padstate.DPad.Left == ButtonState.Pressed);
		UpdateButtonState(ref DPad_U_Held, ref DPad_U_Released, ref DPad_U_Pressed, padstate.DPad.Up == ButtonState.Pressed);
		UpdateButtonState(ref DPad_R_Held, ref DPad_R_Released, ref DPad_R_Pressed, padstate.DPad.Right == ButtonState.Pressed);
		UpdateButtonState(ref DPad_D_Held, ref DPad_D_Released, ref DPad_D_Pressed, padstate.DPad.Down == ButtonState.Pressed);
	}

	internal static void UpdateButtonState(ref bool Held, ref bool Released, ref bool Pressed, bool ButtonStatePressed)
	{
		if (ButtonStatePressed)
		{
			Released = false;
			Pressed = false;
			if (!Held)
			{
				Pressed = true;
			}
			Held = true;
		}
		else
		{
			Released = false;
			if (Held)
			{
				Released = true;
			}
			else
			{
				Released = false;
			}
			Held = false;
			Pressed = false;
		}
	}
}
