using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;
using SEngine.Localization;
using TinyNiceVikings.TownMenu.HeadingsManager;

namespace TinyNiceVikings.TownMenu;

internal class menuStateManager
{
	internal static MenuState menustate;

	internal static MenuState lastmenustate;

	private float Timer;

	private MenuPositionHandler menupositionhandler;

	private ScreenHeadingManager screenheadingmanager;

	public menuStateManager(TouchInput touchinput, Player player)
	{
		menupositionhandler = new MenuPositionHandler(touchinput);
		screenheadingmanager = new ScreenHeadingManager();
	}

	public void UpdatemenuStateManager(Player player, float DeltaTime)
	{
		menupositionhandler.UpdateMenuPositionHandler(player.player.touchinput, player, DeltaTime);
		screenheadingmanager.UpdateScreenHeadingManager(DeltaTime);
	}

	public void DrawmenuStateManager(SpriteBatch pointspritebatch)
	{
		screenheadingmanager.DrawScreenHeadingManager(pointspritebatch);
	}

	internal static bool AreTheseTheSameState(MenuState menustateA, MenuState menustateB)
	{
		if (GetThisStateToSetUpState(menustateA) == GetThisStateToSetUpState(menustateB))
		{
			return true;
		}
		return false;
	}

	internal static string GetMenuStateToString(MenuState menustate)
	{
		string result = "";
		switch (menustate)
		{
		case MenuState.CampFire:
			result = Localization.GetText(1477);
			break;
		case MenuState.CampfireSetUp:
			result = Localization.GetText(1477);
			break;
		case MenuState.BoatYard:
			result = Localization.GetText(1478);
			break;
		case MenuState.BoatYardSetUp:
			result = Localization.GetText(1478);
			break;
		case MenuState.Options:
			result = Localization.GetText(1479);
			break;
		case MenuState.OptionsSetUp:
			result = Localization.GetText(1479);
			break;
		case MenuState.TownHub:
			result = Localization.GetText(1480);
			break;
		case MenuState.TownHubSetUp:
			result = Localization.GetText(1480);
			break;
		case MenuState.Pier:
			result = Localization.GetText(1481);
			break;
		case MenuState.PierSetUp:
			result = Localization.GetText(1481);
			break;
		case MenuState.Vault:
			result = Localization.GetText(1482);
			break;
		case MenuState.Valhalla:
			result = Localization.GetText(1483);
			break;
		}
		return result;
	}

	internal static MenuState GetThisStateToSetUpState(MenuState menustate)
	{
		MenuState menuState = MenuState.None;
		switch (menustate)
		{
		case MenuState.CampFire:
			menuState = MenuState.CampfireSetUp;
			break;
		case MenuState.BoatYard:
			menuState = MenuState.BoatYardSetUp;
			break;
		case MenuState.Options:
			menuState = MenuState.OptionsSetUp;
			break;
		case MenuState.Pier:
			menuState = MenuState.PierSetUp;
			break;
		case MenuState.TownHub:
			menuState = MenuState.TownHubSetUp;
			break;
		case MenuState.Vault:
			menuState = MenuState.VaultSetUp;
			break;
		case MenuState.Mercenaries:
			menuState = MenuState.MercenariesSetUp;
			break;
		}
		if (menuState == MenuState.None)
		{
			menuState = menustate;
		}
		return menuState;
	}
}
