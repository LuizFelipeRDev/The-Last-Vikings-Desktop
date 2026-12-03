using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.SmashFriendRelic;

internal class SmashFriendRelicManager
{
	private SmahRelicStateHandler statehandler;

	private bool Exiting;

	internal static MenuState NextMenuState;

	public SmashFriendRelicManager(Player player)
	{
		Exiting = false;
		MenuCameraManager.SetZoomOriginForMenu();
		MenuCameraManager.SetCameraForLogoScreen();
		statehandler = new SmahRelicStateHandler(player);
	}

	public void UpdateSmashFriendRelicManager(float DeltaTime, Player player)
	{
		MenuManager.worldmanager.UpdateWorldManager(DeltaTime, player);
		if (statehandler.UpdateSmahRelicStateHandler(DeltaTime, player) && !Exiting)
		{
			Exiting = true;
			Game1.screenfade.BeginFade(FadeToBlack: true);
			Game1.nextgamestate = GameState.MenuSetUp;
		}
	}

	public void DrawSmashFriendRelicManager(SpriteBatch pointspritebatch)
	{
		MenuManager.worldmanager.DrawWorldManager(pointspritebatch, Vector2.Zero);
		statehandler.DrawSmahRelicStateHandler(pointspritebatch);
	}
}
