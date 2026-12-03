using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Events.ClanManagement;
using TinyNiceVikings.Events.PartyManagement.PartyAction;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Events.PartyManagement;

internal class PartyManagementManager
{
	internal static int PartyCapacity = 4;

	public PartyMemberGrid partygrid;

	public PartyActionManager partyactionmanager;

	public PartyManagementManager(Player player)
	{
		MenuCameraManager.SetZoomOriginForMenu();
		MenuCameraManager.SetCameraForLogoScreen();
		partygrid = new PartyMemberGrid(player, new Vector2(768f, 200f));
		partyactionmanager = new PartyActionManager();
	}

	public void UpdateClanManagementManager(Player player, float DeltaTime, out bool TransitionToSubScreen, out bool TransionBackFromSubScreen)
	{
		TransitionToSubScreen = false;
		MenuManager.worldmanager.UpdateWorldManager(DeltaTime, player);
		int num = partygrid.UpdatePartyMemberGrid(DeltaTime, player, partyactionmanager.SidewaysOffset);
		if (num > -1)
		{
			TransitionToSubScreen = true;
			partyactionmanager.ActivatePartyAction(player, num);
		}
		partyactionmanager.UpdatePartyActionManager(player, DeltaTime, out TransionBackFromSubScreen);
	}

	public void DrawClanManagementManager(SpriteBatch pointspritebatch)
	{
		partygrid.DrawPartyMemberGrid(pointspritebatch, partyactionmanager.SidewaysOffset);
		partyactionmanager.DrawPartyActionManager(pointspritebatch, Vector2.Zero);
	}
}
