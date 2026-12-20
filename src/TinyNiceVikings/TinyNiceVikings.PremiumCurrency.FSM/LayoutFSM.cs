using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using TinyNiceVikings.Boats;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.GenericUI.AlchemistTopUp.AlchemistInfo;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PremiumCurrency.Layout;
using TinyNiceVikings.PremiumCurrency.Strings;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroButtons;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.PremiumCurrency.FSM;

internal class LayoutFSM
{
	private Dictionary<LAYOUT_TYPE, BaseLayout> layouts;

	private Dictionary<LAYOUT_TYPE, LAYOUT_TYPE> layoutToPreviousStatePairs;

	private LAYOUT_TYPE currState = LAYOUT_TYPE.NONE;

	private LAYOUT_TYPE nextState = LAYOUT_TYPE.NONE;

	private LAYOUT_TYPE lerpingOutState = LAYOUT_TYPE.NONE;

	private int innerState = 0;

	private AlchemistInfoManager alchemistinfo;

	public LayoutFSM()
	{
		layouts = new Dictionary<LAYOUT_TYPE, BaseLayout>();
		layoutToPreviousStatePairs = new Dictionary<LAYOUT_TYPE, LAYOUT_TYPE>();
		for (int i = 0; i < 23; i++)
		{
			layoutToPreviousStatePairs.Add((LAYOUT_TYPE)i, LAYOUT_TYPE.NONE);
		}
	}

	public void Reset()
	{
		layouts = new Dictionary<LAYOUT_TYPE, BaseLayout>();
	}

	public LAYOUT_TYPE CurrentState => currState;

	public void AddKeyboardFocusTargets(List<KeyboardFocusTarget> targets)
	{
		if (currState == LAYOUT_TYPE.NONE)
		{
			return;
		}
		if (currState == LAYOUT_TYPE.ALCHEMISTINFO)
		{
			alchemistinfo?.AddKeyboardFocusTargets(targets);
			return;
		}
		BaseLayout layout = GetLayout(currState);
		if (layout != null && layout.IsLerpedIn())
		{
			layout.AddKeyboardFocusTargets(targets);
		}
	}

	public void InitState(LAYOUT_TYPE current, Player player)
	{
		currState = current;
		innerState = 0;
		layoutToPreviousStatePairs[currState] = LAYOUT_TYPE.NONE;
		if (currState == LAYOUT_TYPE.ALCHEMISTINFO)
		{
			alchemistinfo = new AlchemistInfoManager(player);
		}
	}

	private BaseLayout GetLayout(LAYOUT_TYPE type)
	{
		if (!layouts.ContainsKey(type))
		{
			return null;
		}
		return layouts[type];
	}

	private LAYOUT_TYPE GetPreviousLayoutType(LAYOUT_TYPE current)
	{
		return layoutToPreviousStatePairs[current];
	}

	private BaseLayout MakeLayout(LAYOUT_TYPE type, BaseLayout layout)
	{
		if (layouts.ContainsKey(type))
		{
			layouts.Remove(type);
		}
		layouts.Add(type, layout);
		return layout;
	}

	public void GoToNextState(LAYOUT_TYPE current, LAYOUT_TYPE target, Player player, bool checkForHackSilver = false, bool checkForGold = false)
	{
		lerpingOutState = current;
		layouts[current].LerpOut();
		if (checkForHackSilver && player.inventory.Gipc() < LayoutSharedData.hacksilverToSpend)
		{
			nextState = LAYOUT_TYPE.NOTENOUGHHACKSILVER;
		}
		else if (checkForGold && player.inventory.GetItemCount(LootType.Gold) < LayoutSharedData.goldToSpend)
		{
			nextState = LAYOUT_TYPE.NOTENOUGHGOLD;
		}
		else
		{
			nextState = target;
		}
		innerState = 2;
		if (layoutToPreviousStatePairs.ContainsKey(nextState))
		{
			layoutToPreviousStatePairs[nextState] = current;
		}
	}

	public void GoToPreviousStateOfCurrentLayout(LAYOUT_TYPE current)
	{
		lerpingOutState = current;
		layouts[current].LerpOut();
		nextState = layoutToPreviousStatePairs[current];
		innerState = 2;
	}

	private void UpdateLerpingForAllLayouts(float DeltaTime, Player player)
	{
		if (layouts.ContainsKey(lerpingOutState))
		{
			layouts[lerpingOutState].Update(DeltaTime, player);
			if (layouts[lerpingOutState].lerpComplete)
			{
				lerpingOutState = LAYOUT_TYPE.NONE;
			}
		}
		else if (layouts.ContainsKey(currState))
		{
			layouts[currState].Update(DeltaTime, player);
		}
	}

	public bool HaveAllLayoutsLerpedOut()
	{
		bool result = true;
		foreach (KeyValuePair<LAYOUT_TYPE, BaseLayout> layout in layouts)
		{
			if (!layout.Value.lerpComplete)
			{
				return false;
			}
		}
		return result;
	}

	private void HandlePostStateInstructions(out bool closeOverlay)
	{
		BaseLayout layout = GetLayout(currState);
		layout.LerpOut();
		innerState = 0;
		currState = nextState;
		UpdateCloseOverlay(out closeOverlay);
	}

	public BUTTON_RESULT Update(float DeltaTime, Player player, out bool closeOverlay)
	{
		UpdateLerpingForAllLayouts(DeltaTime, player);
		return DoFSM(DeltaTime, player, out closeOverlay);
	}

	public void Draw(SpriteBatch pointspritebatch)
	{
		if (currState == LAYOUT_TYPE.ALCHEMISTINFO)
		{
			alchemistinfo.DrawAlchemistInfoManager(pointspritebatch);
			return;
		}
		foreach (KeyValuePair<LAYOUT_TYPE, BaseLayout> layout in layouts)
		{
			layout.Value.Draw(pointspritebatch);
		}
	}

	public void HandleMercenariesButtons(BUTTON_RESULT btnresult, Player player)
	{
		switch (btnresult)
		{
		case BUTTON_RESULT.BACK:
			GoToPreviousStateOfCurrentLayout(currState);
			break;
		case BUTTON_RESULT.CONFIRMATION_FOR_MERCENARIES:
			GoToNextState(currState, LAYOUT_TYPE.CONFIRMATION_MERCENARIES, player, checkForHackSilver: true);
			break;
		case BUTTON_RESULT.BUY_HACKSILVER:
			GoToNextState(currState, LAYOUT_TYPE.HACKSILVERPURCHASE, player);
			break;
		}
	}

	public void HandleConfirmationButtons(BUTTON_RESULT btnresult, IAPType type, Player player)
	{
		switch (btnresult)
		{
		case BUTTON_RESULT.NO:
			GoToPreviousStateOfCurrentLayout(currState);
			break;
		case BUTTON_RESULT.SPEND_PREMIUM_MONEY:
			PremiumCurrencyManager.iaptype = type;
			GoToNextState(currState, LAYOUT_TYPE.NONE, player);
			break;
		}
	}

	public void HandleNotEnoughHacksilverButtons(BUTTON_RESULT btnresult, Player player)
	{
		switch (btnresult)
		{
		case BUTTON_RESULT.BACK:
			GoToPreviousStateOfCurrentLayout(currState);
			break;
		case BUTTON_RESULT.BUY_HACKSILVER:
			GoToNextState(currState, LAYOUT_TYPE.HACKSILVERPURCHASE, player);
			break;
		}
	}

	public void HandleHacksilverPurchaseButtons(BUTTON_RESULT btnresult, Player player)
	{
		switch (btnresult)
		{
		case BUTTON_RESULT.BACK:
			GoToPreviousStateOfCurrentLayout(currState);
			break;
		case BUTTON_RESULT.SPEND_REAL_MONEY_FOR_HACKSILVER:
			GoToNextState(currState, LAYOUT_TYPE.NONE, player);
			break;
		}
	}

	public void HandleCannotAffordBoatSeatsButtons(BUTTON_RESULT btnresult, Player player)
	{
		switch (btnresult)
		{
		case BUTTON_RESULT.BACK:
			GoToPreviousStateOfCurrentLayout(currState);
			break;
		case BUTTON_RESULT.GO_TO_BLACKHAND:
			GoToNextState(currState, LAYOUT_TYPE.MERCENARIES, player);
			break;
		case BUTTON_RESULT.GET_MORE_GOLD:
			if (!FlagSettings.BlockConvertingCurrenyToGold)
			{
				GoToNextState(currState, LAYOUT_TYPE.GOLDEXCHANGE, player);
			}
			break;
		}
	}

	public void HandleGoldExchangeButtons(BUTTON_RESULT btnresult, Player player)
	{
		switch (btnresult)
		{
		case BUTTON_RESULT.BACK:
			GoToPreviousStateOfCurrentLayout(currState);
			break;
		case BUTTON_RESULT.BUY_HACKSILVER:
			GoToNextState(currState, LAYOUT_TYPE.HACKSILVERPURCHASE, player);
			break;
		case BUTTON_RESULT.CONFIRMATION_FOR_BUYING_SEATS:
			GoToNextState(currState, LAYOUT_TYPE.CONFIRMATION_GOLDEXCHANGE, player);
			break;
		}
	}

	public void HandleEquipmentInfoButtons(BUTTON_RESULT btnresult, Player player)
	{
		switch (btnresult)
		{
		case BUTTON_RESULT.BACK:
			GoToPreviousStateOfCurrentLayout(currState);
			break;
		case BUTTON_RESULT.GO_TO_FORGE_WEAPON:
			GoToNextState(currState, LAYOUT_TYPE.EQUIPMENTMERGE, player);
			break;
		}
	}

	public void HandleEquipmentSellButtons(BUTTON_RESULT btnresult, Player player)
	{
		switch (btnresult)
		{
		case BUTTON_RESULT.BACK:
			GoToPreviousStateOfCurrentLayout(currState);
			break;
		case BUTTON_RESULT.SPECIAL_ACTION:
			GoToNextState(currState, LAYOUT_TYPE.NONE, player);
			break;
		}
	}

	public void HandleHeroLevelUpButtons(BUTTON_RESULT btnResult, Player player)
	{
		switch (btnResult)
		{
		case BUTTON_RESULT.BACK:
			GoToPreviousStateOfCurrentLayout(currState);
			break;
		case BUTTON_RESULT.SPEND_GOLD:
			GoToNextState(currState, LAYOUT_TYPE.NONE, player, checkForHackSilver: false, checkForGold: true);
			break;
		}
	}

	public void HandleHeroEvolveUpButtons(BUTTON_RESULT btnResult, Player player)
	{
		switch (btnResult)
		{
		case BUTTON_RESULT.BACK:
			GoToPreviousStateOfCurrentLayout(currState);
			break;
		case BUTTON_RESULT.SENDHSOUL:
			GoToNextState(currState, LAYOUT_TYPE.NONE, player);
			break;
		}
	}

	public void HandleHackSilverToStamina(BUTTON_RESULT btnResult, Player player)
	{
		switch (btnResult)
		{
		case BUTTON_RESULT.BACK:
			GoToPreviousStateOfCurrentLayout(currState);
			break;
		case BUTTON_RESULT.NotenoughSilverForStamina:
			GoToNextState(currState, LAYOUT_TYPE.HACKSILVERPURCHASE, player);
			break;
		}
	}

	public void HandleEquipmentMergeButtons(BUTTON_RESULT btnresult, Player player)
	{
		switch (btnresult)
		{
		case BUTTON_RESULT.BACK:
			GoToPreviousStateOfCurrentLayout(currState);
			return;
		case BUTTON_RESULT.SPECIAL_ACTION:
			GoToNextState(currState, LAYOUT_TYPE.NONE, player);
			return;
		case BUTTON_RESULT.GET_MORE_GOLD:
			if (!FlagSettings.BlockConvertingCurrenyToGold)
			{
				GoToNextState(currState, LAYOUT_TYPE.GOLDEXCHANGE, player);
				return;
			}
			break;
		}
		if (btnresult == BUTTON_RESULT.GO_TO_BLACKHAND)
		{
			GoToNextState(currState, LAYOUT_TYPE.CANNOTAFFORDTOFORGE, player);
		}
	}

	public void HandleEquipmentDiscardButtons(BUTTON_RESULT btnresult, Player player)
	{
		switch (btnresult)
		{
		case BUTTON_RESULT.BACK:
			GoToPreviousStateOfCurrentLayout(currState);
			break;
		case BUTTON_RESULT.SPECIAL_ACTION:
			GoToNextState(currState, LAYOUT_TYPE.NONE, player);
			break;
		}
	}

	private void UpdateCloseOverlay(out bool closeOverlay)
	{
		closeOverlay = false;
		if (currState == LAYOUT_TYPE.NONE)
		{
			closeOverlay = true;
		}
	}

	public BUTTON_RESULT DoFSM(float DeltaTime, Player player, out bool closeOverlay)
	{
		closeOverlay = false;
		BUTTON_RESULT bUTTON_RESULT = BUTTON_RESULT.NONE;
		switch (currState)
		{
		case LAYOUT_TYPE.ALCHEMISTINFO:
			closeOverlay = alchemistinfo.UpdateAlchemistInfoManager(DeltaTime, player);
			break;
		case LAYOUT_TYPE.MERCENARIES:
			if (innerState == 0)
			{
				if (GhostMerchantDesktopRules.IsAvailable(player))
				{
					TownShortcut_OverrideManager.ForceToBlackHandGhostMerchentMercenary();
				}
				else
				{
					// No appearance: close the overlay instead of teleporting to
					// the mercenaries screen. Latch the state so the fade-out is
					// requested only once instead of restarting every frame.
					closeOverlay = true;
					innerState = 3;
				}
			}
			if (innerState == 1)
			{
				BaseLayout layout15 = GetLayout(currState);
				bUTTON_RESULT = layout15.UpdateButtons(DeltaTime, player);
				HandleMercenariesButtons(bUTTON_RESULT, player);
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.CONFIRMATION_MERCENARIES:
			if (innerState == 0)
			{
				BaseLayout baseLayout12 = GetLayout(currState);
				if (baseLayout12 == null)
				{
					baseLayout12 = MakeLayout(currState, new ConfirmationLayout(StringData.TO_HIRE_THE_BLACK_HAND));
				}
				baseLayout12.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout17 = GetLayout(currState);
				bUTTON_RESULT = layout17.UpdateButtons(DeltaTime, player);
				HandleConfirmationButtons(bUTTON_RESULT, IAPType.Mercenaries, player);
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.CONFIRMATION_GOLDEXCHANGE:
			if (innerState == 0)
			{
				ConfirmationLayout confirmationLayout = GetLayout(currState) as ConfirmationLayout;
				if (confirmationLayout == null)
				{
					confirmationLayout = MakeLayout(currState, new ConfirmationLayout("")) as ConfirmationLayout;
				}
				confirmationLayout.additionalLine = string.Format(Localization.GetText(1401), LayoutSharedData.goldToBeReceived);
				confirmationLayout.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout20 = GetLayout(currState);
				bUTTON_RESULT = layout20.UpdateButtons(DeltaTime, player);
				HandleConfirmationButtons(bUTTON_RESULT, IAPType.GoldExchange, player);
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.CONFIRMATION_EQUIPMENTREPAIR:
			if (innerState == 0)
			{
				BaseLayout baseLayout13 = GetLayout(currState);
				if (baseLayout13 == null)
				{
					baseLayout13 = MakeLayout(currState, new ConfirmationLayout(StringData.TO_REPAIR_YOUR_WEAPON));
				}
				baseLayout13.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout18 = GetLayout(currState);
				bUTTON_RESULT = layout18.UpdateButtons(DeltaTime, player);
				HandleConfirmationButtons(bUTTON_RESULT, IAPType.EquipmentInformation, player);
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.NOTENOUGHHACKSILVER:
			if (innerState == 0)
			{
				NotEnoughHackSilverLayout notEnoughHackSilverLayout = GetLayout(currState) as NotEnoughHackSilverLayout;
				if (notEnoughHackSilverLayout == null)
				{
					notEnoughHackSilverLayout = MakeLayout(currState, new NotEnoughHackSilverLayout("", new string[0])) as NotEnoughHackSilverLayout;
				}
				switch (GetPreviousLayoutType(currState))
				{
				case LAYOUT_TYPE.MERCENARIES:
					notEnoughHackSilverLayout.SetTitle(Localization.GetText(1502));
					notEnoughHackSilverLayout.SetDescription(StringData.NEED_MORE_HACKSILVER_HIRE_BLACKHAND);
					break;
				case LAYOUT_TYPE.CANNOTAFFORDBOATORSEATS:
					notEnoughHackSilverLayout.SetTitle(Localization.GetText(1403));
					notEnoughHackSilverLayout.SetDescription(StringData.NEED_MORE_HACKSILVER_TOEXCHANGE_FOR_GOLD);
					break;
				case LAYOUT_TYPE.EQUIPMENTREPAIR:
					notEnoughHackSilverLayout.SetTitle(Localization.GetText(1382));
					notEnoughHackSilverLayout.SetDescription(StringData.NEED_MORE_HACKSILVER_TO_REPAIR_WEAPON);
					break;
				}
				notEnoughHackSilverLayout.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout6 = GetLayout(currState);
				bUTTON_RESULT = layout6.UpdateButtons(DeltaTime, player);
				HandleNotEnoughHacksilverButtons(bUTTON_RESULT, player);
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.NOTENOUGHGOLD:
			if (innerState == 0)
			{
				GenericMessageLayout genericMessageLayout = GetLayout(currState) as GenericMessageLayout;
				if (genericMessageLayout == null)
				{
					genericMessageLayout = MakeLayout(currState, new GenericMessageLayout()) as GenericMessageLayout;
				}
				genericMessageLayout.SetTitle(Localization.GetText(1404));
				LAYOUT_TYPE previousLayoutType = GetPreviousLayoutType(currState);
				if (previousLayoutType == LAYOUT_TYPE.LEVELUPHERO)
				{
					genericMessageLayout.SetText(StringData.NEED_MORE_GOLD_TO_LEVELUP_HERO);
				}
				genericMessageLayout.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout9 = GetLayout(currState);
				bUTTON_RESULT = layout9.UpdateButtons(DeltaTime, player);
				if (bUTTON_RESULT == BUTTON_RESULT.BACK)
				{
					GoToPreviousStateOfCurrentLayout(currState);
				}
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.HACKSILVERPURCHASE:
		{
			bool flag = false;
			if (innerState == 0)
			{
				BaseLayout baseLayout5 = GetLayout(currState);
				if (baseLayout5 == null)
				{
					baseLayout5 = MakeLayout(currState, new HackSilverPurchaseLayout());
				}
				baseLayout5.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout5 = GetLayout(currState);
				bUTTON_RESULT = layout5.UpdateButtons(DeltaTime, player);
				HandleHacksilverPurchaseButtons(bUTTON_RESULT, player);
				flag = true;
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
				if (closeOverlay)
				{
					PremiumCurrencyManager.IapOnlyStartedExitingThisFrame = true;
				}
				else
				{
					PremiumCurrencyManager.IapOnlyStartedExitingThisFrame = false;
				}
			}
			break;
		}
		case LAYOUT_TYPE.CANNOTAFFORDBOATORSEATS:
			if (innerState == 0)
			{
				if (PremiumCurrencyManager.iaptype == IAPType.CannotAffordBoat)
				{
					CannotAffordBoatSeatLayout.FrameTitle = Localization.GetText(1231);
				}
				else
				{
					CannotAffordBoatSeatLayout.FrameTitle = Localization.GetText(1403);
				}
				BaseLayout baseLayout8 = MakeLayout(currState, new CannotAffordBoatSeatLayout(player));
				baseLayout8.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout10 = GetLayout(currState);
				bUTTON_RESULT = layout10.UpdateButtons(DeltaTime, player);
				HandleCannotAffordBoatSeatsButtons(bUTTON_RESULT, player);
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.CANNOTAFFORDTOFORGE:
			if (innerState == 0)
			{
				CannotAffordBoatSeatLayout.FrameTitle = Localization.GetText(1405);
				BaseLayout baseLayout4 = MakeLayout(currState, new CannotAffordBoatSeatLayout(player));
				baseLayout4.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout4 = GetLayout(currState);
				bUTTON_RESULT = layout4.UpdateButtons(DeltaTime, player);
				HandleCannotAffordBoatSeatsButtons(bUTTON_RESULT, player);
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.GOLDEXCHANGE:
			if (innerState == 0)
			{
				BaseLayout baseLayout7 = GetLayout(currState);
				if (baseLayout7 == null)
				{
					baseLayout7 = MakeLayout(currState, new GoldExchangeLayout());
				}
				baseLayout7.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout8 = GetLayout(currState);
				bUTTON_RESULT = layout8.UpdateButtons(DeltaTime, player);
				HandleGoldExchangeButtons(bUTTON_RESULT, player);
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.CANNOTEQUIPSAMEWEAPON:
			if (innerState == 0)
			{
				GenericMessageLayout genericMessageLayout5 = GetLayout(currState) as GenericMessageLayout;
				if (genericMessageLayout5 == null)
				{
					genericMessageLayout5 = MakeLayout(currState, new GenericMessageLayout()) as GenericMessageLayout;
				}
				genericMessageLayout5.SetTitle("CANNOT EQUIP");
				genericMessageLayout5.SetText(StringData.CANNOT_EQUIP_SAME_WEAPON);
				genericMessageLayout5.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout22 = GetLayout(currState);
				bUTTON_RESULT = layout22.UpdateButtons(DeltaTime, player);
				if (bUTTON_RESULT == BUTTON_RESULT.BACK)
				{
					GoToPreviousStateOfCurrentLayout(currState);
				}
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.BOATNOTUNLOCKEDYET:
			if (innerState == 0)
			{
				GenericMessageLayout genericMessageLayout3 = GetLayout(currState) as GenericMessageLayout;
				if (genericMessageLayout3 == null)
				{
					genericMessageLayout3 = MakeLayout(currState, new GenericMessageLayout()) as GenericMessageLayout;
				}
				genericMessageLayout3.SetTitle(Localization.GetText(1231));
				PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
				bool flag2 = true;
				if (mostRecentlySelectedBoatData.ThisBoatType < BoatType.Count)
				{
					flag2 = player.boatdatamanager.playerboatdata[(int)(mostRecentlySelectedBoatData.ThisBoatType + 1)].IsAvailableForPurchase;
				}
				if (!flag2)
				{
					genericMessageLayout3.SetText(new string[3]
					{
						Localization.GetText(1407),
						Localization.GetText(1408),
						Localization.GetText(1409)
					});
				}
				else
				{
					genericMessageLayout3.SetText(StringData.NEW_BOAT_NOT_UNLOCKED);
				}
				genericMessageLayout3.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout14 = GetLayout(currState);
				bUTTON_RESULT = layout14.UpdateButtons(DeltaTime, player);
				if (bUTTON_RESULT == BUTTON_RESULT.BACK)
				{
					GoToPreviousStateOfCurrentLayout(currState);
				}
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.BOATSEATSMAX:
			if (innerState == 0)
			{
				GenericMessageLayout genericMessageLayout4 = GetLayout(currState) as GenericMessageLayout;
				if (genericMessageLayout4 == null)
				{
					genericMessageLayout4 = MakeLayout(currState, new GenericMessageLayout()) as GenericMessageLayout;
				}
				genericMessageLayout4.SetTitle(Localization.GetText(1410));
				genericMessageLayout4.SetText(StringData.BOAT_SEATS_MAX);
				genericMessageLayout4.lerpDelay = 0.25f;
				genericMessageLayout4.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout21 = GetLayout(currState);
				bUTTON_RESULT = layout21.UpdateButtons(DeltaTime, player);
				if (bUTTON_RESULT == BUTTON_RESULT.BACK)
				{
					GoToPreviousStateOfCurrentLayout(currState);
				}
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.BUYNEWBOAT:
			if (innerState == 0)
			{
				GenericMessageLayout genericMessageLayout2 = GetLayout(currState) as GenericMessageLayout;
				if (genericMessageLayout2 == null)
				{
					genericMessageLayout2 = MakeLayout(currState, new GenericMessageLayout()) as GenericMessageLayout;
				}
				genericMessageLayout2.SetTitle(Localization.GetText(436));
				genericMessageLayout2.SetText(new string[1] { Localization.GetText(1411) });
				genericMessageLayout2.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout12 = GetLayout(currState);
				bUTTON_RESULT = layout12.UpdateButtons(DeltaTime, player);
				if (bUTTON_RESULT == BUTTON_RESULT.BACK)
				{
					GoToPreviousStateOfCurrentLayout(currState);
				}
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.EQUIPMENTREPAIR:
			if (innerState == 0)
			{
				BaseLayout baseLayout3 = MakeLayout(currState, new EquipmentLayout(LayoutSharedData.equipmentSlotIndex_ID, player));
				baseLayout3.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout3 = GetLayout(currState);
				bUTTON_RESULT = layout3.UpdateButtons(DeltaTime, player);
				HandleEquipmentInfoButtons(bUTTON_RESULT, player);
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.EQUIPMENTBROKENDISCARD:
			if (innerState == 0)
			{
				BaseLayout baseLayout11 = MakeLayout(currState, new EquipmentBrokenDiscardLayout(LayoutSharedData.equipmentSlotIndex_ID, player));
				baseLayout11.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout16 = GetLayout(currState);
				bUTTON_RESULT = layout16.UpdateButtons(DeltaTime, player);
				HandleEquipmentDiscardButtons(bUTTON_RESULT, player);
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.EQUIPMENTMERGE:
			if (innerState == 0)
			{
				layouts = new Dictionary<LAYOUT_TYPE, BaseLayout>();
				BaseLayout baseLayout9 = MakeLayout(currState, new EquipmentMergeLayout(LayoutSharedData.equipmentSlotIndex_ID, player, (Weapon)LayoutSharedData.equipmentSlotIndex_ID));
				baseLayout9.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout11 = GetLayout(currState);
				bUTTON_RESULT = layout11.UpdateButtons(DeltaTime, player);
				HandleEquipmentMergeButtons(bUTTON_RESULT, player);
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.EQUIPMENTSELL:
			if (innerState == 0)
			{
				BaseLayout baseLayout2 = MakeLayout(currState, new EquipmentSellLayout(LayoutSharedData.equipmentSlotIndex_ID, player));
				baseLayout2.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout2 = GetLayout(currState);
				bUTTON_RESULT = layout2.UpdateButtons(DeltaTime, player);
				HandleEquipmentSellButtons(bUTTON_RESULT, player);
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.EQUIPMENTINFORMATION:
			if (innerState == 0)
			{
				layouts = new Dictionary<LAYOUT_TYPE, BaseLayout>();
				BaseLayout baseLayout14 = MakeLayout(currState, new EquipmentInfoLayout(LayoutSharedData.equipmentSlotIndex_ID, player));
				baseLayout14.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout19 = GetLayout(currState);
				bUTTON_RESULT = layout19.UpdateButtons(DeltaTime, player);
				HandleEquipmentInfoButtons(bUTTON_RESULT, player);
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
			}
			break;
		case LAYOUT_TYPE.LEVELUPHERO:
			if (innerState == 0)
			{
				layouts = new Dictionary<LAYOUT_TYPE, BaseLayout>();
				BaseLayout baseLayout10 = MakeLayout(currState, new HeroLevelUpLayout(player));
				baseLayout10.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout13 = GetLayout(currState);
				bUTTON_RESULT = layout13.UpdateButtons(DeltaTime, player);
				HandleHeroLevelUpButtons(bUTTON_RESULT, player);
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
				HeroSelectButtonManager.BlockAllInput = false;
			}
			break;
		case LAYOUT_TYPE.EVOLVEHERO:
			if (innerState == 0)
			{
				layouts = new Dictionary<LAYOUT_TYPE, BaseLayout>();
				BaseLayout baseLayout6 = MakeLayout(currState, new HeroEvolveLayout());
				baseLayout6.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout7 = GetLayout(currState);
				bUTTON_RESULT = layout7.UpdateButtons(DeltaTime, player);
				HandleHeroEvolveUpButtons(bUTTON_RESULT, player);
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
				HeroSelectButtonManager.BlockAllInput = false;
			}
			break;
		case LAYOUT_TYPE.RECLAIMSTAMINAFORHACKSILVER:
			if (innerState == 0)
			{
				layouts = new Dictionary<LAYOUT_TYPE, BaseLayout>();
				BaseLayout baseLayout = MakeLayout(currState, new HackSilverForStaminaLayout(player));
				baseLayout.LerpIn();
				innerState = 1;
			}
			if (innerState == 1)
			{
				BaseLayout layout = GetLayout(currState);
				bUTTON_RESULT = layout.UpdateButtons(DeltaTime, player);
				HandleHackSilverToStamina(bUTTON_RESULT, player);
			}
			if (innerState == 2)
			{
				HandlePostStateInstructions(out closeOverlay);
				HeroSelectButtonManager.BlockAllInput = false;
			}
			break;
		}
		return bUTTON_RESULT;
	}
}
