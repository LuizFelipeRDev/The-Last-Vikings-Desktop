using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Network.Leaderboard;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.LeaderboardView.LeaderBoardModeSelection;

internal class ModeSelectButtonManager
{
	private UITextButton NextButton;

	private string TextToDraw;

	private GameObject TextOb;

	private Vector2 Offset;

	private LerpHandler_Float lerper;

	private Vector2 SideOffset;

	private LerpHandler_Float SwitchViewLerper;

	private bool SwitchingView;

	public Vector2 SlidingOffset;

	public ModeSelectButtonManager()
	{
		SwitchViewLerper = new LerpHandler_Float();
		NextButton = new UITextButton(">>");
		NextButton.vLocation = new Vector2(874f, 715f);
		TextToDraw = "Friends";
		TextOb = new GameObject();
		TextOb.SetAllColours(ColourData.GoldTextColour);
		TextOb.vLocation = new Vector2(774f, 690f);
		TextOb.vLocation.X = 512f;
		TextOb.scale = AssetContainer.TextScaleSix;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
		SideOffset = new Vector2(lerper.Value, 0f);
	}

	public bool UpdateModeSelectButtonManager(float DeltaTime, Player player, LEADERBOARDTYPE leaderboardtype)
	{
		bool flag = false;
		lerper.UpdateLerpHandler(DeltaTime);
		SwitchViewLerper.UpdateLerpHandler(DeltaTime);
		if (lerper.Value == 0f && SwitchViewLerper.Value == 0f)
		{
			flag = NextButton.IsClicked(player.player.touchinput, Offset);
			if (flag)
			{
				SwitchingView = true;
				SwitchViewLerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
			}
		}
		SideOffset = new Vector2(lerper.Value, 0f);
		SwitchViewLerper.UpdateLerpHandler(DeltaTime);
		if (SwitchingView && SwitchViewLerper.Value < -1000f)
		{
			switch (leaderboardtype)
			{
			case LEADERBOARDTYPE.Friends:
				TextToDraw = "Friends";
				break;
			case LEADERBOARDTYPE.AllPlayers:
				TextToDraw = "All";
				break;
			default:
				TextToDraw = "Best";
				break;
			}
			SwitchViewLerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
		}
		SlidingOffset = new Vector2(SwitchViewLerper.Value, 0f);
		return flag;
	}

	public void Exit()
	{
		lerper.SetLerp(SetStartingSize: true, 0f, 1024f, 3f);
	}

	public void DrawModeSelectButtonManager(SpriteBatch pointspritebatch)
	{
		NextButton.DrawButton(pointspritebatch, Offset + SideOffset + SlidingOffset);
		TextFunctions.DrawTextWithDropShadow(TextToDraw, TextOb.scale, TextOb.vLocation + SideOffset + SlidingOffset, TextOb.GetColour(), TextOb.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: true);
	}
}
