using Microsoft.Xna.Framework.Input;

namespace SEngine.Input;

public class WaitingForPCKeyPress
{
	public static Keys GetKeyPressed()
	{
		Keys result = Keys.None;
		if (PC_KeyState.Escape_PressedThisFrame)
		{
			return Keys.Escape;
		}
		if (PC_KeyState.Down_Pressed)
		{
			return Keys.Down;
		}
		if (PC_KeyState.Up_Pressed)
		{
			return Keys.Up;
		}
		if (PC_KeyState.Left_Pressed)
		{
			return Keys.Left;
		}
		if (PC_KeyState.Right_Pressed)
		{
			return Keys.Right;
		}
		if (PC_KeyState.Tilde_PressedThisFrame)
		{
			return Keys.OemTilde;
		}
		if (PC_KeyState.One_PressedThisFrame)
		{
			return Keys.D1;
		}
		if (PC_KeyState.Two_PressedThisFrame)
		{
			return Keys.D2;
		}
		if (PC_KeyState.Three_PressedThisFrame)
		{
			return Keys.D3;
		}
		if (PC_KeyState.Four_PressedThisFrame)
		{
			return Keys.D4;
		}
		if (PC_KeyState.Five_PressedThisFrame)
		{
			return Keys.D5;
		}
		if (PC_KeyState.Six_PressedThisFrame)
		{
			return Keys.D6;
		}
		if (PC_KeyState.Seven_PressedThisFrame)
		{
			return Keys.D7;
		}
		if (PC_KeyState.Eight_PressedThisFrame)
		{
			return Keys.D8;
		}
		if (PC_KeyState.Nine_PressedThisFrame)
		{
			return Keys.D9;
		}
		if (PC_KeyState.Zero_PressedThisFrame)
		{
			return Keys.D0;
		}
		if (PC_KeyState.Minus_PressedThisFrame)
		{
			return Keys.OemMinus;
		}
		if (PC_KeyState.Plus_PressedThisFrame)
		{
			return Keys.OemPlus;
		}
		if (PC_KeyState.Backspace_PressedThisFrame)
		{
			return Keys.Back;
		}
		if (PC_KeyState.Tab_PressedThisFrame)
		{
			return Keys.Tab;
		}
		if (PC_KeyState.Q_PressedThisFrame)
		{
			return Keys.Q;
		}
		if (PC_KeyState.W_PressedThisFrame)
		{
			return Keys.W;
		}
		if (PC_KeyState.E_PressedThisFrame)
		{
			return Keys.E;
		}
		if (PC_KeyState.R_PressedThisFrame)
		{
			return Keys.R;
		}
		if (PC_KeyState.T_PressedThisFrame)
		{
			return Keys.T;
		}
		if (PC_KeyState.Y_PressedThisFrame)
		{
			return Keys.Y;
		}
		if (PC_KeyState.U_PressedThisFrame)
		{
			return Keys.U;
		}
		if (PC_KeyState.I_PressedThisFrame)
		{
			return Keys.I;
		}
		if (PC_KeyState.O_PressedThisFrame)
		{
			return Keys.O;
		}
		if (PC_KeyState.P_PressedThisFrame)
		{
			return Keys.P;
		}
		if (PC_KeyState.OpenBrackets_PressedThisFrame)
		{
			return Keys.OemOpenBrackets;
		}
		if (PC_KeyState.CloseBrackets_PressedThisFrame)
		{
			return Keys.OemCloseBrackets;
		}
		if (PC_KeyState.Pipe_PressedThisFrame)
		{
			return Keys.OemPipe;
		}
		if (PC_KeyState.A_PressedThisFrame)
		{
			return Keys.A;
		}
		if (PC_KeyState.S_PressedThisFrame)
		{
			return Keys.S;
		}
		if (PC_KeyState.D_PressedThisFrame)
		{
			return Keys.D;
		}
		if (PC_KeyState.F_PressedThisFrame)
		{
			return Keys.F;
		}
		if (PC_KeyState.G_PressedThisFrame)
		{
			return Keys.G;
		}
		if (PC_KeyState.H_PressedThisFrame)
		{
			return Keys.H;
		}
		if (PC_KeyState.J_PressedThisFrame)
		{
			return Keys.J;
		}
		if (PC_KeyState.K_PressedThisFrame)
		{
			return Keys.K;
		}
		if (PC_KeyState.L_PressedThisFrame)
		{
			return Keys.L;
		}
		if (PC_KeyState.SemiColon_PressedThisFrame)
		{
			return Keys.OemSemicolon;
		}
		if (PC_KeyState.Quotes_PressedThisFrame)
		{
			return Keys.OemQuotes;
		}
		if (PC_KeyState.Enter_Pressed)
		{
			return Keys.Enter;
		}
		if (PC_KeyState.LShift_PressedThisFrame)
		{
			return Keys.LeftShift;
		}
		if (PC_KeyState.Z_PressedThisFrame)
		{
			return Keys.Z;
		}
		if (PC_KeyState.X_PressedThisFrame)
		{
			return Keys.X;
		}
		if (PC_KeyState.C_PressedThisFrame)
		{
			return Keys.C;
		}
		if (PC_KeyState.V_PressedThisFrame)
		{
			return Keys.V;
		}
		if (PC_KeyState.B_PressedThisFrame)
		{
			return Keys.B;
		}
		if (PC_KeyState.N_PressedThisFrame)
		{
			return Keys.N;
		}
		if (PC_KeyState.M_PressedThisFrame)
		{
			return Keys.M;
		}
		if (PC_KeyState.Comma_PressedThisFrame)
		{
			return Keys.OemComma;
		}
		if (PC_KeyState.FullStopPeriod_PressedThisFrame)
		{
			return Keys.OemPeriod;
		}
		if (PC_KeyState.FwdSlash_PressedThisFrame)
		{
			return Keys.OemQuestion;
		}
		if (PC_KeyState.RShift_PressedThisFrame)
		{
			return Keys.RightShift;
		}
		if (PC_KeyState.Enter_Pressed)
		{
			return Keys.Enter;
		}
		if (PC_KeyState.F1_PressedThisFrame)
		{
			return Keys.F1;
		}
		if (PC_KeyState.F2_PressedThisFrame)
		{
			return Keys.F2;
		}
		if (PC_KeyState.F3_PressedThisFrame)
		{
			return Keys.F3;
		}
		if (PC_KeyState.F4_PressedThisFrame)
		{
			return Keys.F4;
		}
		if (PC_KeyState.F5_PressedThisFrame)
		{
			return Keys.F5;
		}
		if (PC_KeyState.F6_PressedThisFrame)
		{
			return Keys.F6;
		}
		if (PC_KeyState.F7_PressedThisFrame)
		{
			return Keys.F7;
		}
		if (PC_KeyState.F8_PressedThisFrame)
		{
			return Keys.F8;
		}
		if (PC_KeyState.F9_PressedThisFrame)
		{
			return Keys.F9;
		}
		if (PC_KeyState.F10_PressedThisFrame)
		{
			return Keys.F10;
		}
		if (PC_KeyState.F11_PressedThisFrame)
		{
			return Keys.F11;
		}
		if (PC_KeyState.F12_PressedThisFrame)
		{
			return Keys.F12;
		}
		if (PC_KeyState.Insert_PressedThisFrame)
		{
			return Keys.Insert;
		}
		if (PC_KeyState.Home_PressedThisFrame)
		{
			return Keys.Home;
		}
		if (PC_KeyState.Delete_PressedThisFrame)
		{
			return Keys.Delete;
		}
		if (PC_KeyState.End_PressedThisFrame)
		{
			return Keys.End;
		}
		if (PC_KeyState.PageUp_PressedThisFrame)
		{
			return Keys.PageUp;
		}
		if (PC_KeyState.PageDown_PressedThisFrame)
		{
			return Keys.PageDown;
		}
		if (PC_KeyState.NumLock_PressedThisFrame)
		{
			return Keys.NumLock;
		}
		if (PC_KeyState.NumPad0_PressedThisFrame)
		{
			return Keys.NumPad0;
		}
		if (PC_KeyState.NumPad1_PressedThisFrame)
		{
			return Keys.NumPad1;
		}
		if (PC_KeyState.NumPad2_PressedThisFrame)
		{
			return Keys.NumPad2;
		}
		if (PC_KeyState.NumPad3_PressedThisFrame)
		{
			return Keys.NumPad3;
		}
		if (PC_KeyState.NumPad4_PressedThisFrame)
		{
			return Keys.NumPad4;
		}
		if (PC_KeyState.NumPad5_PressedThisFrame)
		{
			return Keys.NumPad5;
		}
		if (PC_KeyState.NumPad6_PressedThisFrame)
		{
			return Keys.NumPad6;
		}
		if (PC_KeyState.NumPad7_PressedThisFrame)
		{
			return Keys.NumPad7;
		}
		if (PC_KeyState.NumPad8_PressedThisFrame)
		{
			return Keys.NumPad8;
		}
		if (PC_KeyState.NumPad9_PressedThisFrame)
		{
			return Keys.NumPad9;
		}
		if (PC_KeyState.Divide_PressedThisFrame)
		{
			return Keys.Divide;
		}
		if (PC_KeyState.Multiply_PressedThisFrame)
		{
			return Keys.Multiply;
		}
		if (PC_KeyState.Subtract_PressedThisFrame)
		{
			return Keys.Subtract;
		}
		if (PC_KeyState.Add_PressedThisFrame)
		{
			return Keys.Add;
		}
		if (PC_KeyState.Decimal_PressedThisFrame)
		{
			return Keys.Decimal;
		}
		if (PC_KeyState.LeftControl_PressedThisFrame)
		{
			return Keys.LeftControl;
		}
		if (PC_KeyState.LeftWindows_PressedThisFrame)
		{
			return Keys.LeftWindows;
		}
		if (PC_KeyState.LeftAlt_PressedThisFrame)
		{
			return Keys.LeftAlt;
		}
		if (PC_KeyState.Spacebar_PressedThisFrame)
		{
			return Keys.Space;
		}
		if (PC_KeyState.RightAlt_PressedThisFrame)
		{
			return Keys.RightAlt;
		}
		if (PC_KeyState.RightWindows_PressedThisFrame)
		{
			return Keys.RightWindows;
		}
		if (PC_KeyState.Apps_PressedThisFrame)
		{
			return Keys.Apps;
		}
		if (PC_KeyState.RightControl_PressedThisFrame)
		{
			return Keys.RightControl;
		}
		return result;
	}
}
