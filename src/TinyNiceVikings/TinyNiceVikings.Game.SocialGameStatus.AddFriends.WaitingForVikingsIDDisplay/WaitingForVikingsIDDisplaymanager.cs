using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow.PixonaSignIn;

namespace TinyNiceVikings.Game.SocialGameStatus.AddFriends.WaitingForVikingsIDDisplay;

internal class WaitingForVikingsIDDisplaymanager
{
	private float FrameTimer;

	private string WaitText;

	private string tripledots;

	private GameObject TextColourForWait;

	private GameObject TextColourheading;

	private int frame;

	private bool isExiting;

	private float ExitTimer;

	private PixonaIcon pixonaicon;

	private UIButton backbutton;

	public WaitingForVikingsIDDisplaymanager()
	{
		isExiting = false;
		pixonaicon = new PixonaIcon();
		pixonaicon.vLocation = new Vector2(512f, 350f);
		pixonaicon.scale = 8f;
		pixonaicon.SetAlpha(AlphaTargetOnly: false, 0.3f, 0f, 1f);
		WaitText = Localization.GetText(727);
		tripledots = "";
		TextColourheading = new GameObject();
		TextColourheading.SetAllColours(ColourData.GoldTextColour);
		TextColourheading.scale = 6f;
		TextColourheading.vLocation = new Vector2(512f, 100f);
		TextColourForWait = new GameObject();
		TextColourForWait.SetAllColours(0.5f, 0.5f, 0.5f);
		backbutton = ButtonGetter.GetBackButton();
	}

	public void StartExit()
	{
		if (!isExiting)
		{
			ExitTimer = 1f;
		}
	}

	public bool UpdateWaitingForVikingsIDDisplaymanager(float DeltaTime, Player player)
	{
		bool result = false;
		if (isExiting && ExitTimer > 0f)
		{
			ExitTimer -= DeltaTime;
			if (ExitTimer <= 0f || player.inputmap.BackTapped || player.player.touchinput.ReleaseTapArray[0].X > 0f)
			{
				player.inputmap.ConsumBackButton();
				pixonaicon.SetAlpha(AlphaTargetOnly: false, 0.2f, 1f, 0f);
			}
		}
		pixonaicon.UpdateColours(DeltaTime);
		TextColourheading.AlphaCycle(0.3f, 1f, 0.5f);
		TextColourheading.UpdateColours(DeltaTime);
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
				tripledots = "";
				break;
			case 1:
				tripledots = ".";
				break;
			case 2:
				tripledots = "..";
				break;
			case 3:
				tripledots = "...";
				break;
			case 4:
				tripledots = "  ";
				break;
			}
		}
		if (isExiting && pixonaicon.fAlpha == 0f)
		{
			result = true;
		}
		return result;
	}

	public void DrawWaitingForVikingsIDDisplaymanager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		pixonaicon.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		TextFunctions.DrawJustifiedText("GETTING FRIEND INFO FROM PIXONA SERVER", 5f, TextColourheading.vLocation + Offset, TextColourheading.GetColour(), TextColourheading.fAlpha * pixonaicon.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		TextFunctions.DrawTextWithDropShadow(WaitText + tripledots, 4f, new Vector2(800f, 700f) + Offset, TextColourForWait.GetColour(), TextColourForWait.fAlpha * pixonaicon.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
