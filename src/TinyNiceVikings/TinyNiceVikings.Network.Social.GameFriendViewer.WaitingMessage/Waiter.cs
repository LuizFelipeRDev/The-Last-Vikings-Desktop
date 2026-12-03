using SEngine.Localization;

namespace TinyNiceVikings.Network.Social.GameFriendViewer.WaitingMessage;

internal class Waiter
{
	private float FrameTimer;

	private int frame;

	public string WaitText;

	public string tripledot;

	public Waiter()
	{
		WaitText = Localization.GetText(727);
		tripledot = "";
	}

	public void UpdateWaiter(float DeltaTime)
	{
		FrameTimer += DeltaTime;
		if (FrameTimer > 0.2f)
		{
			FrameTimer = 0f;
			frame++;
			if (frame > 4)
			{
				frame = 0;
			}
			switch (frame)
			{
			case 0:
				tripledot = "";
				break;
			case 1:
				tripledot = ".";
				break;
			case 2:
				tripledot = "..";
				break;
			case 3:
				tripledot = "...";
				break;
			case 4:
				tripledot = "  ";
				break;
			}
		}
	}
}
