using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame;

internal class BoatYardBars
{
	private BoatYardBarManager[] barmanagers;

	public bool AllBoatsPurchased;

	public BoatYardBars(PlayerBoatData playerboatdata, PlayerInventory inventory)
	{
		barmanagers = new BoatYardBarManager[2];
		barmanagers[0] = new BoatYardBarManager(IsNewBoatNotSeat: true, playerboatdata, inventory);
		AllBoatsPurchased = barmanagers[0].AllAvailableBoatsPurchased;
		barmanagers[1] = new BoatYardBarManager(IsNewBoatNotSeat: false, playerboatdata, inventory);
	}

	public void UpdateBoatYardBars()
	{
		for (int i = 0; i < barmanagers.Length; i++)
		{
			barmanagers[i].UpdateBoatYardBarManager();
		}
	}

	public void DrawBoatYardBars(SpriteBatch pointspritebatch, Vector2 ParentLocation)
	{
		for (int i = 0; i < barmanagers.Length; i++)
		{
			barmanagers[i].DrawBoatYardBarManager(pointspritebatch, ParentLocation);
		}
	}
}
