using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Rendering;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.Game.World.ClosestIsland;

internal class ClosestIslandManager
{
	private ZDepthDrawSorter zdepthdrawsorter;

	private List<CloseIsland> closeislands;

	private float NextSpawnPoint;

	public ClosestIslandManager()
	{
		closeislands = new List<CloseIsland>();
		for (int i = 0; i < 20; i++)
		{
			CloseIsland item = new CloseIsland();
			closeislands.Add(item);
		}
		zdepthdrawsorter = new ZDepthDrawSorter();
		NextSpawnPoint = 0f;
	}

	public void UpdateClosestIslandManager()
	{
		if (WorldLayoutData.CurrentlyActive_ClosestIslandType != ClosestIslandType.None && Sengine.WorldOriginandScale.X > NextSpawnPoint)
		{
			float num = Game1.Rnd.Next((int)(WorldData.ClosestIslandZDepthMin * 100f), (int)(WorldData.ClosestIslandZDepthMax * 100f));
			num *= 0.01f;
			bool flag = false;
			for (int i = 0; i < closeislands.Count; i++)
			{
				if (!flag && closeislands[i].SetNewIsland(WorldLayoutData.CurrentlyActive_ClosestIslandType, ref NextSpawnPoint, num))
				{
					flag = true;
					zdepthdrawsorter.AddNewEntryToList(i, closeislands.Cast<GameObject>().ToList());
				}
			}
		}
		for (int num2 = zdepthdrawsorter.DrawOrder.Count - 1; num2 > -1; num2--)
		{
			if (closeislands[zdepthdrawsorter.DrawOrder[num2]].UpdateCloseIsland())
			{
				zdepthdrawsorter.RemoveEntryFromListByZDepthListIndex(num2);
			}
		}
	}

	public void DrawClosestIslandManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < zdepthdrawsorter.DrawOrder.Count; i++)
		{
			closeislands[zdepthdrawsorter.DrawOrder[i]].DrawCloseIsland(pointspritebatch);
		}
	}
}
