using Microsoft.Xna.Framework.Input;

namespace SEngine.Input;

public class MobileButtonState_PreMap
{
	public bool MobileBackButtonIsHeld;

	public bool MobileBackButtonIsTapped;

	public bool MobileBackButtonIsReleased;

	public void SetNewState(GamePadState padstate)
	{
		GamePadState_PreMap.UpdateButtonState(ref MobileBackButtonIsTapped, ref MobileBackButtonIsReleased, ref MobileBackButtonIsHeld, padstate.Buttons.Back == ButtonState.Pressed);
	}
}
