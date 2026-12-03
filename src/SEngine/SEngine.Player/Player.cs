using Microsoft.Xna.Framework;
using SEngine.Input;

namespace SEngine.Player;

public class Player
{
	public static TouchInput TouchInputRef;

	public TouchInput touchinput;

	public InputMap inputmap;

	public int PlayerIndex;

	public GenericInput genericinput;

	private PlayerIndex XnaIndex;

	public Player(int PlayerID, bool UseMobileButtons = true, bool UseController = true)
	{
		PlayerIndex = PlayerID;
		XnaIndex = (PlayerIndex)PlayerID;
		touchinput = new TouchInput();
		genericinput = new GenericInput(UseMobileButtons);
		inputmap = new InputMap();
	}

	public void SetPlayerIndexForController(int NewPlayerID)
	{
		XnaIndex = (PlayerIndex)NewPlayerID;
	}

	public PlayerIndex GetPlayerIndexForController()
	{
		return XnaIndex;
	}

	public void UpdatePlayer(float DeltaTime)
	{
		if (PlayerIndex == 0)
		{
			touchinput.SetTouchInput(DeltaTime);
			TouchInputRef = touchinput;
		}
		genericinput.UpdateGenericInput(XnaIndex);
		inputmap.SetUp(genericinput);
	}
}
