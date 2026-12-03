using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.VillageData;

namespace TinyNiceVikings.TownMenu.World.Sky;

internal class StarContainer
{
	private List<Star> stars;

	public StarContainer()
	{
		stars = new List<Star>();
		int num = Game1.Rnd.Next(30, 50);
		for (int i = 0; i < num; i++)
		{
			Star item = new Star(LayerZero.GetStarSpawn());
			stars.Add(item);
		}
	}

	public void UpdateStarContainer(float DeltaTime)
	{
		for (int i = 0; i < stars.Count; i++)
		{
			stars[i].UpdateStar(DeltaTime);
		}
	}

	public void DrawStarContainer(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < stars.Count; i++)
		{
			stars[i].DrawStar(pointspritebatch);
		}
	}
}
