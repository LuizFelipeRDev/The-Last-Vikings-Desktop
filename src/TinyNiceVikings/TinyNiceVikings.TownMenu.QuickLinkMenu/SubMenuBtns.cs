using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;
using SEngine.Localization;
using TinyNiceVikings.TownMenu.CampFire;

namespace TinyNiceVikings.TownMenu.QuickLinkMenu;

internal class SubMenuBtns
{
	private List<MicroButtonContainer> buttons;

	private List<ButtonTypeForSubMeny> buttonsTypes;

	private int FocusIndex;

	/// <summary>
	/// Set when the keyboard / controller confirm button picked the focused
	/// entry, so the submenu can close itself exactly like a tap would.
	/// </summary>
	internal bool FocusConfirmed;

	internal static string GetButtonTypeForSubMenyToName(ButtonTypeForSubMeny buttontype)
	{
		string result = "  ";
		switch (buttontype)
		{
		case ButtonTypeForSubMeny.Barry:
			result = Localization.GetText(1585);
			break;
		case ButtonTypeForSubMeny.BoatShop:
			result = Localization.GetText(1586);
			break;
		case ButtonTypeForSubMeny.getLoot_LootCave:
			result = Localization.GetText(1587);
			break;
		case ButtonTypeForSubMeny.GhostVault:
			result = Localization.GetText(1588);
			break;
		case ButtonTypeForSubMeny.HackSilver:
			result = Localization.GetText(414);
			break;
		case ButtonTypeForSubMeny.Merchant:
			result = Localization.GetText(1589);
			break;
		case ButtonTypeForSubMeny.Pier:
			result = Localization.GetText(1590);
			break;
		case ButtonTypeForSubMeny.RecruitShop:
			result = Localization.GetText(1591);
			break;
		}
		return result;
	}

	public SubMenuBtns(Player player)
	{
		SetButtonCount(player);
		buttons = new List<MicroButtonContainer>();
		for (int i = 0; i < buttonsTypes.Count; i++)
		{
			MicroButtonContainer item = new MicroButtonContainer(i, buttonsTypes[i]);
			buttons.Add(item);
		}
		// The first entry starts selected so opening the menu with Start always
		// shows what a confirm press would pick.
		FocusIndex = 0;
	}

	public void BeginExit()
	{
		int num = 0;
		for (int num2 = buttons.Count - 1; num2 > -1; num2--)
		{
			buttons[num2].StartExit(num);
			num++;
		}
	}

	public ButtonTypeForSubMeny UpdateSubMenuBtns(float DeltaTIme, Player player)
	{
		FocusConfirmed = false;
		QuickButton.AdvanceFocusPulse(DeltaTIme);
		ButtonTypeForSubMeny result = ButtonTypeForSubMeny.None;
		int tappedIndex = -1;
		for (int i = 0; i < buttons.Count; i++)
		{
			if (buttons[i].UpdateMicroButtonContainer(DeltaTIme, player))
			{
				result = buttons[i].buttontype;
				tappedIndex = i;
			}
		}
		if (tappedIndex >= 0)
		{
			// A real tap wins and moves the highlight to what was touched.
			FocusIndex = tappedIndex;
			SetFocusHighlights();
			return result;
		}
		UpdateFocus();
		SetFocusHighlights();
		if (FocusConfirmed && FocusIndex >= 0 && FocusIndex < buttons.Count && buttons[FocusIndex].IsReadyForSelection)
		{
			return buttons[FocusIndex].buttontype;
		}
		FocusConfirmed = false;
		return ButtonTypeForSubMeny.None;
	}

	private void SetFocusHighlights()
	{
		for (int i = 0; i < buttons.Count; i++)
		{
			buttons[i].SetFocused(i == FocusIndex);
		}
	}

	/// <summary>
	/// The arrow keys and the D-pad move one entry at a time; E (or the mapped
	/// Interact button) confirms the highlighted entry. The town menu and the
	/// focus reticle behind this panel are suppressed while it is open.
	/// </summary>
	private void UpdateFocus()
	{
		if (buttons.Count == 0)
		{
			return;
		}
		int step = 0;
		if (PC_KeyState.Down_Pressed || PC_KeyState.Right_Pressed)
		{
			step = 1;
		}
		else if (PC_KeyState.Up_Pressed || PC_KeyState.Left_Pressed)
		{
			step = -1;
		}
		if (step != 0)
		{
			FocusIndex = Math.Clamp(FocusIndex + step, 0, buttons.Count - 1);
		}
		if (PC_KeyState.E_PressedThisFrame)
		{
			FocusConfirmed = true;
		}
	}

	public void DrawSubMenuBtns(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < buttons.Count; i++)
		{
			buttons[i].DrawMicroButtonContainer(pointspritebatch);
		}
	}

	private void SetButtonCount(Player player)
	{
		buttonsTypes = new List<ButtonTypeForSubMeny>();
		int num = 0;
		buttonsTypes.Add(ButtonTypeForSubMeny.Pier);
		if (player.stats.TotalRaidsAttempted > 0)
		{
			buttonsTypes.Add(ButtonTypeForSubMeny.BoatShop);
		}
		if (player.stats.TotalRaidsAttempted > 2)
		{
			buttonsTypes.Add(ButtonTypeForSubMeny.RecruitShop);
			buttonsTypes.Add(ButtonTypeForSubMeny.getLoot_LootCave);
		}
		if (player.stats.PVPIsUnlocked)
		{
			buttonsTypes.Add(ButtonTypeForSubMeny.GhostVault);
		}
		if (TravellingMerchantRevealManager.CanRevealSomething)
		{
			buttonsTypes.Add(ButtonTypeForSubMeny.Merchant);
		}
		if (player.stats.IsNewTutorialShown(NEWTUTORIALS.Town_IntroduceBarry) && GhostMerchantDesktopRules.IsAvailable(player))
		{
			buttonsTypes.Add(ButtonTypeForSubMeny.Barry);
		}
		buttonsTypes.Add(ButtonTypeForSubMeny.HackSilver);
	}
}
