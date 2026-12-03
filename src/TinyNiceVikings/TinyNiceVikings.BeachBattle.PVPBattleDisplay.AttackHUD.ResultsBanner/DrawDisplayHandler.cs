using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner.Draw;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner;

internal class DrawDisplayHandler
{
	private TextDisplay texthandler;

	private UITiledFramebox framebox;

	private LerpHandler_Float lerper;

	private Vector2 FramePos;

	private float Timer;

	private bool Exiting;

	private FrameBoxSimpleHeading frameboxheading;

	public DrawDisplayHandler()
	{
		SetUp(DrawTextGetter.GetDrawText());
	}

	public DrawDisplayHandler(string TextToWriteForLoseScreen)
	{
		SetUp(TextToWriteForLoseScreen);
	}

	private void SetUp(string TextForBox)
	{
		texthandler = new TextDisplay(TextForBox);
		framebox = new UITiledFramebox(10, 3, SceneData.PixelScale);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 768f, 0f, 3f);
		FramePos = new Vector2(512f, 500f);
		if (RouteSelectionManager.currentlyselectedRoute != Route.MultiPlayer)
		{
			frameboxheading = new FrameBoxSimpleHeading(framebox, "NEW HERO FOUND");
		}
		else
		{
			frameboxheading = new FrameBoxSimpleHeading(framebox, "PVP BATTLE");
		}
		Exiting = false;
	}

	public bool UpdateDrawDisplayHandler(float DeltaTime, Player player, out bool FullyExitNow)
	{
		bool result = false;
		FullyExitNow = false;
		Timer += DeltaTime;
		lerper.UpdateLerpHandler(DeltaTime);
		texthandler.UpdateTextDisplay(DeltaTime);
		if (player.player.touchinput.ReleaseTapArray[0].X >= 0f || player.inputmap.BackTapped)
		{
			if (!texthandler.paragraph.ParagraphIsComplete)
			{
				texthandler.AutoCompleteParagraph();
			}
			else if (Timer > 0.8f && !Exiting)
			{
				Exiting = true;
				result = true;
				lerper.SetLerp(SetStartingSize: false, 0f, 768f, 3f, ForceResetSpeed: true);
			}
			player.inputmap.ConsumBackButton();
		}
		if (Exiting && lerper.Value == lerper.TargetValue)
		{
			FullyExitNow = true;
		}
		return result;
	}

	public void DrawDrawDisplayHandler(SpriteBatch pointspritebatch, float ExtraVerticalOffset = 0f)
	{
		framebox.DrawFramebox(pointspritebatch, FramePos + new Vector2(0f, lerper.Value + ExtraVerticalOffset));
		frameboxheading.DrawFrameBoxSimpleHeading(FramePos + new Vector2(0f, lerper.Value + ExtraVerticalOffset), pointspritebatch);
		texthandler.DrawTextDisplay(pointspritebatch, FramePos + new Vector2(0f, lerper.Value + 100f + ExtraVerticalOffset));
	}
}
