using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.GameUI.Distance;

namespace TinyNiceVikings.Game.GameUI;

internal class GameUIManager
{
	private DistanceDisplayManager distancedisplay;

	public GameUIManager(Player player)
	{
		distancedisplay = new DistanceDisplayManager(player);
	}

	public void UpdateGameUIManager(Player player, float DeltaTime)
	{
		distancedisplay.UpdateDistanceDisplayManager(DeltaTime, player);
	}

	public void DrawGameUIManager(SpriteBatch pointspritebatch)
	{
		distancedisplay.DrawDistanceDisplayManager(pointspritebatch);
	}
}
