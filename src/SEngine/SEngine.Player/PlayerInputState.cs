using SEngine.Input;

namespace SEngine.Player;

public class PlayerInputState
{
	public bool BackbuttonPressed;

	public bool ConfirmPressed;

	public void SetInputMap(GamePadState_PreMap gamepadstates_premapped, int Player_Index, bool KeyboardSupportedForThisPlayer)
	{
		_ = Player_Index == 0 && KeyboardSupportedForThisPlayer;
	}
}
