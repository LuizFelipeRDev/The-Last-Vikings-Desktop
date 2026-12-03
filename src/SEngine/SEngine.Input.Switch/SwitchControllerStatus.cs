using Microsoft.Xna.Framework;

namespace SEngine.Input.Switch;

public class SwitchControllerStatus
{
	public bool IsConnected;

	public SwitchOrient thisOrient;

	public SwitchConfig thisconfig;

	public SwitchID thisID;

	public int PlayerIndex;

	public int ControllerIndex;

	public byte LedIndex;

	public byte firstMainR;

	public byte firstMainG;

	public byte firstMainB;

	public byte firstMainA;

	public byte secondMainR;

	public byte secondMainG;

	public byte secondMainB;

	public byte secondMainA;

	public byte firstSubR;

	public byte firstSubG;

	public byte firstSubB;

	public byte firstSubA;

	public byte secondSubR;

	public byte secondSubG;

	public byte secondSubB;

	public byte secondSubA;

	public bool isAnyButtonPressed;

	public bool[] switchButtonTypeHeld;

	public Vector2 LeftAxisPos;

	public Vector2 RightAxisPos;

	public SwitchControllerStatus()
	{
		switchButtonTypeHeld = new bool[30];
	}

	public void UpdateSwitchState(int ControllerNum)
	{
	}

	public void UpdateButtonPressed(ref bool buttonHeld, bool buttonState)
	{
		buttonHeld = false;
		if (!buttonHeld && buttonState)
		{
			buttonHeld = true;
		}
	}
}
