using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.PremiumCurrency.Layout;
using TinyNiceVikings.TownMenu.TextBoxBuutons;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;

internal class BattleButton
{
	public UITextButton button;

	private Vector2 OffsetLastFrame;

	public bool IsActive;

	private MicroStaminaDisplay microstamina;

	public bool IsForAds;

	private Vector2 ButtonOffset;

	public bool DrawStamina;

	private TapReminder tapreminder;

	private bool UseTapReminder;

	private bool IsForHackSilver;

	private bool CanAffordWithHackSIlver;

	private static GameObject GetMoreStamina;

	private bool ShowingGetStaminaText;

	private bool IsFlashing;

	public BattleButton(bool IsForSeaBattle, Player player, RelicStatus relicstatus, bool IsASeaCheckPoint, bool SeaChainIsBroken, int StaminaCost, bool _DrawStamina = true, bool _UseTapReminder = false)
	{
		ShowingGetStaminaText = false;
		if (GetMoreStamina == null)
		{
			GetMoreStamina = new GameObject();
		}
		GetMoreStamina.scale = AssetContainer.TextScaleTwo;
		GetMoreStamina.vLocation.Y = -35f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		GetMoreStamina.SetAllColours(ColourData.GoldTextColour);
		IsFlashing = false;
		UseTapReminder = _UseTapReminder;
		if (UseTapReminder)
		{
			tapreminder = new TapReminder();
		}
		DrawStamina = _DrawStamina;
		string title = Localization.GetText(2099);
		if (IsForSeaBattle)
		{
			title = Localization.GetText(2099);
		}
		float titleSizeMod = 1f;
		if (player.stam.GetCurrentStamina(QuickGet: true) == 0 || player.stam.GetCurrentStamina(QuickGet: true) < StaminaCost)
		{
			IsForAds = true;
			if (!IsForSeaBattle)
			{
				IsForHackSilver = true;
				CanAffordWithHackSIlver = false;
				if (player.inventory.Gipc(VallidateValue: true) >= HackSilverForStaminaLayout.GetCost(player))
				{
					CanAffordWithHackSIlver = true;
				}
			}
			// Desktop: there are no rewarded ads, so both battle types offer the
			// same hacksilver stamina refill instead of "watch advert".
			title = Localization.GetText(460);
			ShowingGetStaminaText = true;
			titleSizeMod = 0.666666f;
		}
		button = new UITextButton(title, titleSizeMod);
		ButtonOffset = Vector2.Zero;
		if (IsForAds)
		{
			ButtonOffset.X = 40f;
		}
		button.vLocation = new Vector2(0f, 600f);
		IsActive = true;
		if (!FlagSettings.AllowAllCheckPoints && !IsForAds)
		{
			if (IsForSeaBattle)
			{
				if (!IsASeaCheckPoint)
				{
					IsActive = false;
				}
				if (SeaChainIsBroken)
				{
					button.SetToGreyedOut();
				}
			}
			else if (!relicstatus.IsLandBattleAvailable())
			{
				button.SetToGreyedOut();
			}
		}
		microstamina = new MicroStaminaDisplay(StaminaCost, player);
	}

	public void SetGreyedOut()
	{
		button.SetToGreyedOut();
	}

	public bool UpdateBattleButton(Player player, Vector2 Offset, float DeltaTime)
	{
		bool flag = false;
		if (IsActive)
		{
			if (OffsetLastFrame == Offset)
			{
				flag = button.IsClickedTapArray(player.player.touchinput, Offset + ButtonOffset, 10f, 20f);
			}
			OffsetLastFrame = Offset;
			if (UseTapReminder)
			{
				tapreminder.UpdateSCreenSpaceTapReminder(DeltaTime, Offset + button.vLocation + new Vector2(0f, -40f));
			}
			if (flag)
			{
				player.player.touchinput.MultiTouchTapArray[0] = new Vector2(-1000f, -1000f);
			}
		}
		return flag;
	}

	public void SetFlashing(bool _IsFlashing)
	{
		IsFlashing = _IsFlashing;
	}

	public void DrawBattleButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (!IsActive)
		{
			return;
		}
		if (ShowingGetStaminaText)
		{
			TextFunctions.DrawJustifiedText(Localization.GetText(2101), GetMoreStamina.scale, Offset + new Vector2(button.vLocation.X, button.vLocation.Y + GetMoreStamina.vLocation.Y), GetMoreStamina.GetColour(), GetMoreStamina.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		}
		if (IsFlashing && !IsForAds)
		{
			button.DrawButton(pointspritebatch, Offset + ButtonOffset, FlashingAlpha.Fast.fAlpha * 0.5f + 0.5f);
		}
		else
		{
			button.DrawButton(pointspritebatch, Offset + ButtonOffset);
		}
		if (DrawStamina)
		{
			if (IsForAds)
			{
				Offset.X += -140f;
			}
			else
			{
				Offset.X += 110f;
			}
			microstamina.DrawMicroStaminaDisplay(pointspritebatch, Offset + button.vLocation);
		}
		if (UseTapReminder)
		{
			tapreminder.DrawTapReminder(pointspritebatch);
		}
	}
}
