using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow.PixonaSignIn;

internal class PixonaWaitingTextDisplay : GameObject
{
	private float Timer;

	private int IndexForString;

	private GameObject MainText;

	private bool IsComplete;

	private string OtherText;

	private string Heading;

	public PixonaWaitingTextDisplay()
	{
		MainText = new GameObject();
		IndexForString = 1;
		MainText.SetAllColours(ColourData.GoldTextColour);
		IsComplete = false;
		OtherText = "  ";
		Heading = "REGISTERING WITH PIXONA SERVER";
	}

	public void SetSuccess()
	{
		MainText.SetColoursToXNAColours(TargetColoursOnly: false, Color.GreenYellow);
		Heading = "SIGN IN SUCCESS";
	}

	public void UpdatePixonaWaitingTextDisplay(float DeltaTime)
	{
		MainText.AlphaCycle(0.4f, 1f, 0.6f);
		MainText.UpdateColours(DeltaTime);
		Timer += DeltaTime;
		if (Timer > 0.2f)
		{
			switch (IndexForString)
			{
			case 0:
				OtherText = " ";
				break;
			case 1:
				OtherText = "PLEASE WAIT";
				break;
			case 2:
				OtherText = "PLEASE WAIT.";
				break;
			case 3:
				OtherText = "PLEASE WAIT..";
				break;
			case 4:
				OtherText = "PLEASE WAIT...";
				break;
			case 5:
				OtherText = "PLEASE WAIT...";
				break;
			}
			IndexForString++;
			if (IndexForString > 5)
			{
				IndexForString = 0;
			}
			Timer = 0f;
		}
	}

	public void DrawPixonaWaitingTextDisplay(SpriteBatch pointspritebatch, float screenblackfAlpha, Vector2 Offset)
	{
		TextFunctions.DrawJustifiedText(Heading, 6f, new Vector2(512f, 100f) + Offset, MainText.GetColour(), MainText.fAlpha * screenblackfAlpha, AssetContainer.PixelFont, pointspritebatch);
		if (!IsComplete)
		{
			TextFunctions.DrawTextWithDropShadow(OtherText, 4f, new Vector2(600f, 600f) + Offset, MainText.GetColour(), MainText.fAlpha * screenblackfAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
	}
}
