using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;

namespace TinyNiceVikings.TownMenu.QuickLinkMenu;

internal class QuickLinkManager
{
	internal static bool QuickLinkSubMenuIsActive = false;

	private QuickLinkPlusButton quicklinkplusbutton;

	private QuickLinkSubMenu submenu;

	public QuickLinkManager()
	{
		if (FlagSettings.UseQuickLinks)
		{
			quicklinkplusbutton = new QuickLinkPlusButton();
		}
	}

	public void UpdateQuickLinkManager(ref float DeltaTime, Player player)
	{
		if (!FlagSettings.UseQuickLinks)
		{
			return;
		}
		bool openedByTap = quicklinkplusbutton.UpdateQuickLinkPlusButton(DeltaTime, player, QuickLinkSubMenuIsActive);
		if (!QuickLinkSubMenuIsActive && (openedByTap || MenuOpensTownMenu()))
		{
			QuickLinkSubMenuIsActive = true;
			submenu = new QuickLinkSubMenu(player);
		}
		if (!QuickLinkSubMenuIsActive)
		{
			return;
		}
		// While the list is open it owns the arrow keys and the D-pad, so the
		// town behind it is not dragged, scrolled or re-focused.
		TouchInput.SuppressArrowDrag = true;
		if (ControllerInput.MenuPressedThisFrame && !InputConfigMenu.IsOpen)
		{
			submenu.RequestExit();
		}
		if (player.inputmap.BackTapped)
		{
			player.inputmap.ConsumBackButton();
			submenu.RequestExit();
		}
		if (submenu.UpdateQuickLinkSubMenu(ref DeltaTime, player))
		{
			QuickLinkSubMenuIsActive = false;
		}
	}

	/// <summary>
	/// The menu action (Start by default, remappable in F1) opens the town
	/// shortcut menu in exactly the states where the + icon would open it. The
	/// F1 overlay consumes everything else, so it never fights the remapping
	/// panel for the button.
	/// </summary>
	private bool MenuOpensTownMenu()
	{
		return ControllerInput.MenuPressedThisFrame && !InputConfigMenu.IsOpen && quicklinkplusbutton.CanOpenFromController;
	}

	public void DrawQuickLinkManager(SpriteBatch pointspritebatch)
	{
		if (FlagSettings.UseQuickLinks)
		{
			quicklinkplusbutton.DrawQuickLinkPlusButton(pointspritebatch);
			if (QuickLinkSubMenuIsActive)
			{
				submenu.DrawQuickLinkSubMenu(pointspritebatch);
			}
		}
	}
}
