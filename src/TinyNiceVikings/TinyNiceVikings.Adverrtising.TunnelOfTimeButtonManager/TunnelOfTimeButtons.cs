using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SpringAdvert;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Adverrtising.TunnelOfTimeButtonManager;

internal class TunnelOfTimeButtons
{
	private UITextButton BackButton;

	private UITextButton PlayButton;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	private float SCreenTimer;

	public TunnelOfTimeButtons()
	{
		BackButton = ButtonGetter.GetBackButton();
		PlayButton = new UITextButton(Localization.GetText(7));
		PlayButton.vLocation = new Vector2(768f, 675f);
		lerper = new LerpHandler_Float();
		SCreenTimer = 0f;
	}

	public void BringBackOn()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, 0f, 2f);
	}

	public void UpdateTunnelOfTimeButtons(Player player, ref bool PressedBack, ref bool PressedPlay, float DeltaTime, bool CanPlayInternalAdvert)
	{
		SCreenTimer += DeltaTime;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(lerper.Value, 0f);
		if (Offset.X != 0f)
		{
			return;
		}
		if (!Game1.screenfade.FadeActive)
		{
			PressedBack = BackButton.IsClickedTapArray(player.player.touchinput, Vector2.Zero);
			if (player.inputmap.BackTapped)
			{
				PressedBack = true;
				player.inputmap.ConsumBackButton();
			}
			if (AdvertManager.ThereAreVideoAdsToShow() || CanPlayInternalAdvert)
			{
				PressedPlay = PlayButton.IsClicked(player.player.touchinput, Vector2.Zero);
			}
			if (PressedBack | PressedPlay)
			{
				if (PressedPlay)
				{
				}
				player.player.touchinput.EmptyTouchInput();
			}
		}
		if (Game1.screenfade.FadeActive || SCreenTimer < 0.4f)
		{
			PressedBack = false;
			PressedPlay = false;
		}
	}

	public void LerpOff()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, 512f, 3f);
	}

	public void DrawTunnelOfTimeButtons(SpriteBatch pointspritebatch, bool IsForINternalAdvert)
	{
		BackButton.DrawButton(pointspritebatch, -Offset);
		if (AdvertManager.ThereAreVideoAdsToShow() || IsForINternalAdvert)
		{
			PlayButton.bActive = true;
			PlayButton.DrawButton(pointspritebatch, Offset);
		}
		else
		{
			PlayButton.bActive = false;
			PlayButton.DrawButton(pointspritebatch, Offset);
		}
	}
}
