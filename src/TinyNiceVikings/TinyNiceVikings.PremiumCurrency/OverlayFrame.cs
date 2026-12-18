using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.PremiumCurrency.FSM;
using TinyNiceVikings.PremiumCurrency.Layout;

namespace TinyNiceVikings.PremiumCurrency;

internal class OverlayFrame
{
	private IAPType frameType = IAPType.None;

	private FadingBackground fadingBg;

	private LayoutFSM layoutFSM;

	private readonly List<KeyboardFocusTarget> focusTargets = new List<KeyboardFocusTarget>();

	public OverlayFrame()
	{
		fadingBg = new FadingBackground();
		layoutFSM = new LayoutFSM();
	}

	public void ActivateNewFrame(IAPType iaptype, Player player)
	{
		fadingBg.FadeIn();
		frameType = iaptype;
		switch (frameType)
		{
		case IAPType.Mercenaries:
			layoutFSM.InitState(LAYOUT_TYPE.MERCENARIES, player);
			break;
		case IAPType.CannotAffordBoatSeat:
		case IAPType.CannotAffordBoat:
			layoutFSM.InitState(LAYOUT_TYPE.CANNOTAFFORDBOATORSEATS, player);
			break;
		case IAPType.CannotEquipSameWeapon:
			layoutFSM.InitState(LAYOUT_TYPE.CANNOTEQUIPSAMEWEAPON, player);
			break;
		case IAPType.EquipmentInformation:
			layoutFSM.InitState(LAYOUT_TYPE.EQUIPMENTINFORMATION, player);
			break;
		case IAPType.EquipmentMerge:
			layoutFSM.InitState(LAYOUT_TYPE.EQUIPMENTMERGE, player);
			break;
		case IAPType.EquipmentSell:
			layoutFSM.InitState(LAYOUT_TYPE.EQUIPMENTSELL, player);
			break;
		case IAPType.EquipmentBrokenDiscard:
			layoutFSM.InitState(LAYOUT_TYPE.EQUIPMENTBROKENDISCARD, player);
			break;
		case IAPType.BoatNotUnlockedForPurchase:
			layoutFSM.InitState(LAYOUT_TYPE.BOATNOTUNLOCKEDYET, player);
			break;
		case IAPType.BoatSeatsAtMax:
			layoutFSM.InitState(LAYOUT_TYPE.BOATSEATSMAX, player);
			break;
		case IAPType.ConfirmBoatPurchase:
			layoutFSM.InitState(LAYOUT_TYPE.BUYNEWBOAT, player);
			break;
		case IAPType.HeroLevelUp:
			layoutFSM.InitState(LAYOUT_TYPE.LEVELUPHERO, player);
			break;
		case IAPType.HeroEvolve:
			layoutFSM.InitState(LAYOUT_TYPE.EVOLVEHERO, player);
			break;
		case IAPType.IAPOnly:
			layoutFSM.InitState(LAYOUT_TYPE.HACKSILVERPURCHASE, player);
			break;
		case IAPType.AlchemistInfo:
			layoutFSM.InitState(LAYOUT_TYPE.ALCHEMISTINFO, player);
			break;
		case IAPType.ReclaimStaminaForHackSilver:
			layoutFSM.InitState(LAYOUT_TYPE.RECLAIMSTAMINAFORHACKSILVER, player);
			break;
		case IAPType.GoldExchange:
		case IAPType.HasNotDiscoveredBoat:
		case IAPType.ConfirmUseAlchemist:
			break;
		}
	}

	public void Deactivate()
	{
		fadingBg.FadeOut();
	}

	public bool IsFullyDeactivated()
	{
		return fadingBg.HasFadedOut() && HasAllLayoutsLerpedOut();
	}

	public bool HasAllLayoutsLerpedOut()
	{
		return layoutFSM.HaveAllLayoutsLerpedOut();
	}

	public void UpdateKeyboardFocus(Player player)
	{
		focusTargets.Clear();
		if (!PremiumCurrencyManager.PremiumOverlayactive)
		{
			KeyboardFocusManager.UpdateOverlayPanel("PremiumOverlay", player, focusTargets);
			return;
		}
		layoutFSM.AddKeyboardFocusTargets(focusTargets);
		KeyboardFocusManager.UpdateOverlayPanel("PremiumOverlay:" + layoutFSM.CurrentState, player, focusTargets);
	}

	public bool Update(float DeltaTime, Player player, ref BUTTON_RESULT refButtonResult)
	{
		fadingBg.UpdateFadingBackground(DeltaTime);
		if (fadingBg.HasFadedOut() && HasAllLayoutsLerpedOut())
		{
			return false;
		}
		bool closeOverlay = false;
		BUTTON_RESULT bUTTON_RESULT = layoutFSM.Update(DeltaTime, player, out closeOverlay);
		if (bUTTON_RESULT != BUTTON_RESULT.NONE)
		{
			refButtonResult = bUTTON_RESULT;
		}
		if (closeOverlay)
		{
			Deactivate();
		}
		return true;
	}

	public void DrawFrame(SpriteBatch pointspritebatch)
	{
		fadingBg.DrawFadingBackground(pointspritebatch);
		layoutFSM.Draw(pointspritebatch);
	}
}
