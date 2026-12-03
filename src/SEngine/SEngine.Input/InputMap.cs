using Microsoft.Xna.Framework.Input;

namespace SEngine.Input;

public class InputMap
{
	public float MovementX;

	public float MovementY;

	public int DigitalMovementX;

	public int DigitalMovementY;

	public void SetUp(GenericInput genericinput)
	{
		DigitalMovementX = 0;
		DigitalMovementY = 0;
		MovementX = 0f;
		MovementY = 0f;
		if (genericinput.currentState.DPad.Left == ButtonState.Pressed)
		{
			DigitalMovementX = -1;
		}
		else if (genericinput.currentState.DPad.Right == ButtonState.Pressed)
		{
			DigitalMovementX = 1;
		}
	}
}
