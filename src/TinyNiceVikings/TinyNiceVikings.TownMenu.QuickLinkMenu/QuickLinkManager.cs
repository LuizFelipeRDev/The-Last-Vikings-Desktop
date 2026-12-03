using Microsoft.Xna.Framework.Graphics;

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
		if (FlagSettings.UseQuickLinks)
		{
			if (quicklinkplusbutton.UpdateQuickLinkPlusButton(DeltaTime, player, QuickLinkSubMenuIsActive) && !QuickLinkSubMenuIsActive)
			{
				QuickLinkSubMenuIsActive = true;
				submenu = new QuickLinkSubMenu(player);
			}
			if (QuickLinkSubMenuIsActive && submenu.UpdateQuickLinkSubMenu(ref DeltaTime, player))
			{
				QuickLinkSubMenuIsActive = false;
			}
		}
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
