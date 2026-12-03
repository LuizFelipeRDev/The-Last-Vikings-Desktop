using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Rendering;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.Game.World.DistantMountains;

internal class DistantMountainsManager
{
	private ZDepthDrawSorter zdepthdrawsorter;

	private List<DistantMountains> distantmountains;

	private float NextSpawnPoint;

	public DistantMountainsManager()
	{
		distantmountains = new List<DistantMountains>();
		for (int i = 0; i < 20; i++)
		{
			DistantMountains item = new DistantMountains();
			distantmountains.Add(item);
		}
		zdepthdrawsorter = new ZDepthDrawSorter();
		NextSpawnPoint = 0f;
	}

	public void UpdateDistantMountainsManager()
	{
		if (WorldLayoutData.CurrentlyActive_DistantMountainType != DistantMountainType.None && Sengine.WorldOriginandScale.X > NextSpawnPoint)
		{
			float num = Game1.Rnd.Next((int)(WorldData.BigMountainZDepthMin * 100f), (int)(WorldData.BigMountainZDepthMax * 100f));
			num *= 0.01f;
			bool flag = false;
			for (int i = 0; i < distantmountains.Count; i++)
			{
				if (!flag && distantmountains[i].SetNewDistantMountains(WorldLayoutData.CurrentlyActive_DistantMountainType, ref NextSpawnPoint, num))
				{
					flag = true;
					zdepthdrawsorter.AddNewEntryToList(i, distantmountains.Cast<GameObject>().ToList());
				}
			}
		}
		for (int j = 0; j < zdepthdrawsorter.DrawOrder.Count; j++)
		{
			if (distantmountains[zdepthdrawsorter.DrawOrder[j]].UpdateDistantMountains())
			{
				zdepthdrawsorter.RemoveEntryFromListByZDepthListIndex(j);
			}
		}
	}

	public void DrawDistantMountainsManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < zdepthdrawsorter.DrawOrder.Count; i++)
		{
			distantmountains[zdepthdrawsorter.DrawOrder[i]].DrawDistantMountains(pointspritebatch);
		}
	}
}
