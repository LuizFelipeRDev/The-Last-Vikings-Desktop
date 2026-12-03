using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.VillageData;

namespace TinyNiceVikings.TownMenu.World.Sky;

internal class GreenStarContainer
{
	private List<GreenStar> greenstars;

	public GreenStarContainer()
	{
		greenstars = new List<GreenStar>();
		int num = Game1.Rnd.Next(30, 35);
		for (int i = 0; i < num; i++)
		{
			GreenStar item = new GreenStar(LayerZero.GetGreenStarSpawn());
			greenstars.Add(item);
		}
	}

	public void UpdateGreenStarContainer(float DeltaTime)
	{
		for (int i = 0; i < greenstars.Count; i++)
		{
			greenstars[i].UpdateGreenStar(DeltaTime);
		}
	}

	public void DrawGreenStarContainer(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < greenstars.Count; i++)
		{
			greenstars[i].DrawGreenStar(pointspritebatch);
		}
	}
}
