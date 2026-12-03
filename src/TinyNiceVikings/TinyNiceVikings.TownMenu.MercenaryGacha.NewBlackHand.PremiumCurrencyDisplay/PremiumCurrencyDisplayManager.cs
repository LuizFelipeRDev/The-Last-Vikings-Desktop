using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.TextBoxBuutons;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.PremiumCurrencyDisplay;

internal class PremiumCurrencyDisplayManager
{
	private LerpHandler_Float lerper;

	private FrameManager framemanager;

	private TextDisplay textdisplay;

	private Vector2 LocalOffset;

	private bool Active;

	private float Timer;

	private bool DrawActive;

	internal static bool ShowShopHighlight;

	private static TapReminder tapper;

	private static LerpHandler_Float lerperForTapper;

	public PremiumCurrencyDisplayManager()
	{
		ShowShopHighlight = false;
		DrawActive = false;
		Active = false;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -512f, 0f, 2f);
		framemanager = new FrameManager();
		textdisplay = new TextDisplay();
		Timer = 0f;
		LocalOffset = new Vector2(lerper.Value, 0f);
	}

	internal static void ShowShopHighlightNow(bool Activate = true)
	{
		ShowShopHighlight = Activate;
		if (ShowShopHighlight && tapper == null)
		{
			tapper = new TapReminder(_IsHold: false, _IsSideWays: true);
		}
		if (ShowShopHighlight)
		{
			lerperForTapper = new LerpHandler_Float();
			lerperForTapper.SetLerp(SetStartingSize: true, -600f, 0f, 3f);
		}
	}

	public void Activate(bool QuickLerp = false)
	{
		Active = true;
		if (QuickLerp)
		{
			lerper.SetLerp(SetStartingSize: true, -768f, 0f, 3f);
			Timer = 10f;
		}
	}

	public void Exit()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, -512f, 4f);
	}

	public bool UpdatePremiumCurrencyDisplayManager(float DeltaTime, Player player, Vector2 ExtraOffset)
	{
		bool result = false;
		if (Active)
		{
			if (Timer < 1.4f)
			{
				Timer += DeltaTime;
			}
			else
			{
				DrawActive = true;
				lerper.UpdateLerpHandler(DeltaTime);
				LocalOffset = new Vector2(0f, lerper.Value);
				textdisplay.UpdateTextDisplay(DeltaTime, player);
				if (lerper.Value == 0f && player.player.touchinput.MultiTouchTapArray[0].X >= 0f && MathStuff.CheckPointCollision(CollisionFromCentre: true, framemanager.vLocation + ExtraOffset, framemanager.scale, framemanager.DrawRect.Width, framemanager.DrawRect.Height, player.player.touchinput.MultiTouchTapArray[0]))
				{
					player.player.touchinput.MultiTouchTapArray[0] = new Vector2(-10000f, -10000f);
					PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.IAPOnly);
					result = true;
				}
				if (ShowShopHighlight)
				{
					lerperForTapper.UpdateLerpHandler(DeltaTime);
					tapper.UpdateSCreenSpaceTapReminder(DeltaTime, LocalOffset + framemanager.vLocation + new Vector2(160f, 20f + lerperForTapper.Value));
					if (PremiumCurrencyManager.PremiumOverlayactive)
					{
						ShowShopHighlight = false;
					}
				}
			}
		}
		return result;
	}

	public void DrawPremiumCurrencyDisplayManager(SpriteBatch pointspritebatch)
	{
		DrawPremiumCurrencyDisplayManager(pointspritebatch, Vector2.Zero);
	}

	public void DrawPremiumCurrencyDisplayManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (Active && DrawActive)
		{
			framemanager.DrawFrameManager(pointspritebatch, LocalOffset + Offset);
			textdisplay.DrawTextDisplay(pointspritebatch, LocalOffset + framemanager.vLocation + Offset);
			if (ShowShopHighlight)
			{
				tapper.DrawTapReminder(pointspritebatch);
			}
		}
	}
}
