using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.MapViewer;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.NewRelicView;

internal class NewRelicViewManager
{
	private MapViewManager mapviewmanager;

	public NewRelicViewManager(Player player)
	{
		mapviewmanager = new MapViewManager(player, MapViewMode.ReturningFromRaidView);
	}

	public void UpdateNewRelicViewManager(float DeltaTime, out bool IsComplete, Player player, ref HSData hsdata)
	{
		mapviewmanager.UpdateMapViewManager(DeltaTime, player, out var _, out IsComplete, out var _, SkipUpdatingNonBackButtons: false, ref hsdata);
	}

	public void DrawNewRelicViewManager(SpriteBatch pointspritebatch, Player player)
	{
		mapviewmanager.DrawMapViewManager(pointspritebatch, player);
	}
}
