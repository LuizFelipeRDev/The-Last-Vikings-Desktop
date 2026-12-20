using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using TinyNiceVikings.TownMenu.CampFire;

namespace TinyNiceVikings.TownMenu.QuickLinkMenu;

internal class SubMenuBtns
{
	private List<MicroButtonContainer> buttons;

	private List<ButtonTypeForSubMeny> buttonsTypes;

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
		ButtonTypeForSubMeny result = ButtonTypeForSubMeny.None;
		bool flag = false;
		for (int i = 0; i < buttons.Count; i++)
		{
			if (buttons[i].UpdateMicroButtonContainer(DeltaTIme, player))
			{
				result = buttons[i].buttontype;
			}
		}
		return result;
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
