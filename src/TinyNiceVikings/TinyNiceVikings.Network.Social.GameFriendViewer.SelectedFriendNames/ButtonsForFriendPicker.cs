using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Network.Social.GameFriendViewer.SelectedFriendNames;

internal class ButtonsForFriendPicker
{
	private UITextButton backbutton;

	private UITextButton DoBattleButon;

	private LerpHandler_Float backlerper;

	private LerpHandler_Float PlayLeprer;

	public ButtonsForFriendPicker(FRIENDSLISTVIEWERTYPE thismode)
	{
		backbutton = ButtonGetter.GetBackButton();
		backbutton.vLocation.Y = 720f;
		DoBattleButon = new UITextButton(Localization.GetText(1263));
		if (thismode == FRIENDSLISTVIEWERTYPE.SelectNemesis)
		{
			DoBattleButon = new UITextButton(Localization.GetText(1264));
		}
		DoBattleButon.vLocation = new Vector2(874f, 720f);
		backlerper = new LerpHandler_Float();
		backlerper.SetLerp(SetStartingSize: true, -512f, 0f, 3f);
		PlayLeprer = new LerpHandler_Float();
		PlayLeprer.SetLerp(SetStartingSize: true, 512f, 512f, 3f);
	}

	public void SetGoButtonType(string Text)
	{
		DoBattleButon.SetText(Text);
		DoBattleButon = new UITextButton(Text);
		Vector2 vector = SpringFontUtil.MeasureString(Text, AssetContainer.PixelFont);
		DoBattleButon.vLocation = new Vector2(874f, 720f);
		if (vector.X > 30f)
		{
			DoBattleButon.vLocation.X -= 90f;
		}
		PlayLeprer.SetLerp(SetStartingSize: true, 1024f, 0f, 3f, ForceResetSpeed: true);
	}

	public void ActivateGoButton(bool Activate = true)
	{
		if (Activate)
		{
			PlayLeprer.SetLerp(SetStartingSize: false, 512f, 0f, 3f);
		}
		else
		{
			PlayLeprer.SetLerp(SetStartingSize: false, 0f, 512f, 3f);
		}
	}

	public void UpdateButtonsForFriendPicker(float DeltaTime, Player player, out bool GoBack, out bool GoForwards)
	{
		GoBack = false;
		GoForwards = false;
		backlerper.UpdateLerpHandler(DeltaTime);
		if (backlerper.Value == 0f)
		{
			GoBack = backbutton.IsClicked(player.player.touchinput, Vector2.Zero);
			if (player.inputmap.BackTapped)
			{
				GoBack = true;
				player.inputmap.ConsumBackButton();
			}
		}
		PlayLeprer.UpdateLerpHandler(DeltaTime);
		if (PlayLeprer.Value == 0f)
		{
			GoForwards = DoBattleButon.IsClicked(player.player.touchinput, Vector2.Zero);
		}
		if (GoBack | GoForwards)
		{
			PlayLeprer.SetLerp(SetStartingSize: false, 0f, 1024f, 3f);
			backlerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
		}
	}

	public void DrawButtonsForFriendPicker(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (backlerper.Value > -500f)
		{
			backbutton.DrawButton(pointspritebatch, Offset + new Vector2(backlerper.Value, 0f));
		}
		if (PlayLeprer.Value < 512f)
		{
			DoBattleButon.DrawButton(pointspritebatch, Offset + new Vector2(PlayLeprer.Value, 0f));
		}
	}
}
