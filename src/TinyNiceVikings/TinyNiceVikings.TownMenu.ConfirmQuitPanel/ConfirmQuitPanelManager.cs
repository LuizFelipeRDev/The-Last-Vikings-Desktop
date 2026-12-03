using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.ConfirmQuitPanel;

internal class ConfirmQuitPanelManager
{
	private FrameBoxSimpleHeading frame;

	private LerpHandler_Float lerper;

	public bool IsActive;

	private GenericFrame_Revised Simpleframe;

	private UITextButton Cancel;

	private UITextButton OK;

	internal static bool ActivateQuitManager = false;

	private bool EXITING;

	private ScreenFade screenfade;

	private GameObject TextOb;

	public ConfirmQuitPanelManager()
	{
		IsActive = false;
		Simpleframe = new GenericFrame_Revised(400f, 800f, new Vector2(512f, 250f), 0f, 0f);
		Simpleframe.SetHeading(Localization.GetText(2150));
		Cancel = new UITextButton(Localization.GetText(2151), 0.6666f);
		OK = new UITextButton(Localization.GetText(2151), 0.6666f);
		Cancel.SetText(Localization.GetText(1734));
		float y = 530f;
		Cancel.vLocation = new Vector2(312f, y);
		OK.vLocation = new Vector2(712f, y);
		EXITING = false;
		screenfade = new ScreenFade(Game1.WHitePixelRect);
		TextOb = new GameObject();
		TextOb.scale = AssetContainer.TextScaleFour;
		TextOb.vLocation = new Vector2(512f, 400f);
		TextOb.SetAllColours(ColourData.GoldTextColour);
	}

	private void Activate()
	{
		ActivateQuitManager = false;
		if (!IsActive)
		{
			EXITING = false;
			lerper = new LerpHandler_Float();
			lerper.SetLerp(SetStartingSize: true, -600f, 0f, 3f);
			IsActive = true;
			screenfade.BeginCustomFade(FadeToBlack: true, 0.7f);
		}
	}

	private void ExitBackToGame()
	{
		if (!EXITING)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, -800f, 3f);
			EXITING = true;
		}
	}

	private void FullyExit()
	{
		Game1.ForceGameQuit = true;
	}

	public void UpdateConfirmQuitPanelManager(ref float DeltaTime, Player player)
	{
		if (ActivateQuitManager)
		{
			ActivateQuitManager = false;
			Activate();
		}
		if (!IsActive)
		{
			return;
		}
		bool flag = false;
		lerper.UpdateLerpHandler(DeltaTime);
		if (EXITING)
		{
			if (lerper.Value <= -600f)
			{
				IsActive = false;
			}
		}
		else
		{
			if (lerper.Value == 0f)
			{
				flag = Cancel.IsClicked(player.player.touchinput, Vector2.Zero, 10f, 25f);
				bool flag2 = OK.IsClicked(player.player.touchinput, Vector2.Zero, 10f, 25f);
				if (player.inputmap.BackTapped)
				{
					flag = true;
				}
				if (flag2)
				{
					FullyExit();
				}
			}
			if (flag)
			{
				ExitBackToGame();
			}
		}
		screenfade.UpdateScreenFade(DeltaTime);
		player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
		player.inputmap.ConsumBackButton();
		DeltaTime = 0f;
	}

	public void DrawConfirmQuitPanelManager(SpriteBatch pointspritebatch)
	{
		if (IsActive)
		{
			screenfade.DrawFade(pointspritebatch, AssetContainer.SpriteSheet);
			Vector2 vector = new Vector2(0f, lerper.Value);
			Simpleframe.DrawGenericFrame_Revised(pointspritebatch, vector);
			Cancel.DrawButton(pointspritebatch, vector);
			TextFunctions.DrawJustifiedText(Localization.GetText(2152), TextOb.scale, TextOb.vLocation + vector, TextOb.GetColour(), TextOb.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
			OK.DrawButton(pointspritebatch, vector);
		}
	}
}
