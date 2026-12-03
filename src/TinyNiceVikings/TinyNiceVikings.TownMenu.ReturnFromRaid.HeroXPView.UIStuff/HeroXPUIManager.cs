using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff.RouteProgress;
using TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff.XPDisplay;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff;

internal class HeroXPUIManager
{
	private RouteProgressManager RouteProgressManager;

	private XPBarManager xpbarmanager;

	private LevelledUpUcon levelupicon;

	public HeroXPUIManager(Player player)
	{
		RouteProgressManager = new RouteProgressManager(player);
		xpbarmanager = new XPBarManager(player, player.herostatusinfo.PrimarySelectedHeroID, (int)RouteProgressManager.header.numberlerper.CurrentTransitioningValue);
		if (player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].CheckIsreadyToLevelUp(player.herostatusinfo.PrimarySelectedHeroID))
		{
			levelupicon = new LevelledUpUcon(512f);
		}
	}

	public void UpdateHeroXPUIManager(float DeltaTime, Vector2 Offset, XPStateManager xpstatemanager, Player player)
	{
		RouteProgressManager.UpdateRouteProgressManager(Offset, DeltaTime, xpstatemanager);
		if (xpbarmanager.UpdateXPBarManager(RouteProgressManager.header.Percentage, (int)RouteProgressManager.header.numberlerper.CurrentTransitioningValue, DeltaTime, player) && levelupicon == null)
		{
			levelupicon = new LevelledUpUcon(512f);
		}
		if (levelupicon != null)
		{
			levelupicon.UpdateLevelledUpUcon(DeltaTime);
		}
	}

	public void DrawHeroXPUIManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		RouteProgressManager.DrawRouteProgressManager(pointspritebatch, Offset);
		xpbarmanager.DrawXPBarManager(pointspritebatch, Offset);
		if (levelupicon != null)
		{
			levelupicon.DrawLevelUpIcon(pointspritebatch, Offset);
		}
	}
}
