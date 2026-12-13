using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SpringAdvert;
using TinyNiceVikings.Font;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.Adverrtising.TunnelOfTimeButtonManager;

internal class TunnelOfTimeButtons
{
	private UITextButton BackButton;

	private UITextButton PlayButton;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	private float SCreenTimer;

	private bool GoldMode;

	private bool CanSpin;

	private bool CaveIsRecharging;

	public TunnelOfTimeButtons(bool goldMode)
	{
		GoldMode = goldMode;
		BackButton = ButtonGetter.GetBackButton();
		PlayButton = new UITextButton(Localization.GetText(GoldMode ? (int)StringID.Play : (int)StringID.Watch));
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
		CaveIsRecharging = GoldMode && TunnelOfTimeDesktopRules.IsRecharging(player);
		CanSpin = !GoldMode || (!CaveIsRecharging && player.inventory.GetItemCount(LootType.Gold) >= TunnelOfTimeDesktopRules.SpinCostInGold);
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
			if (GoldMode)
			{
				PressedPlay = CanSpin && PlayButton.IsClicked(player.player.touchinput, Vector2.Zero);
			}
			else if (AdvertManager.ThereAreVideoAdsToShow() || CanPlayInternalAdvert)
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
		if (GoldMode)
		{
			PlayButton.bActive = CanSpin;
			PlayButton.DrawButton(pointspritebatch, Offset);
			DrawGoldSpinCost(pointspritebatch);
			return;
		}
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

	private void DrawGoldSpinCost(SpriteBatch pointspritebatch)
	{
		string text;
		Color color;
		if (CaveIsRecharging)
		{
			text = "CAVE RECHARGING";
			color = new Color(0.95f, 0.72f, 0.25f);
		}
		else
		{
			text = TunnelOfTimeDesktopRules.SpinCostInGold + " " + Localization.GetText((int)StringID.GoldCaps);
			color = (CanSpin ? new Color(0.3f, 0.9f, 0.3f) : new Color(0.9f, 0.3f, 0.3f));
		}
		Vector2 location = Offset + PlayButton.vLocation + new Vector2(0f, 38f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		TextFunctions.DrawJustifiedText(text, 4f * Sengine.UltraWideSreenDownardsMultiplier * FontHolder.PixelFontScaleMod, location, color, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
	}
}
