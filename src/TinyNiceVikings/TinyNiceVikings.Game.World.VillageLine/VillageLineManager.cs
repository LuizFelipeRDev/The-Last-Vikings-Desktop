using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Rendering;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.Game.World.VillageLine;

internal class VillageLineManager
{
	private ZDepthDrawSorter zdepthdrawsorter;

	private List<VillageLine> villageline;

	private float NextSpawnPoint;

	public VillageLineManager()
	{
		villageline = new List<VillageLine>();
		for (int i = 0; i < 20; i++)
		{
			VillageLine item = new VillageLine();
			villageline.Add(item);
		}
		zdepthdrawsorter = new ZDepthDrawSorter();
		NextSpawnPoint = 0f;
	}

	public void UpdateVillageLineManager()
	{
		if (WorldLayoutData.CurrentlyActive_VillageLineType != VillageLineType.None && Sengine.WorldOriginandScale.X > NextSpawnPoint)
		{
			float num = Game1.Rnd.Next((int)(WorldData.ClosestVillageLineZDepthMin * 100f), (int)(WorldData.ClosestVillageLineZDepthMax * 100f));
			num *= 0.01f;
			bool flag = false;
			for (int i = 0; i < villageline.Count; i++)
			{
				if (!flag && villageline[i].SetNewVillageLine(WorldLayoutData.CurrentlyActive_VillageLineType, ref NextSpawnPoint, num))
				{
					flag = true;
					zdepthdrawsorter.AddNewEntryToList(i, villageline.Cast<GameObject>().ToList());
				}
			}
		}
		for (int j = 0; j < zdepthdrawsorter.DrawOrder.Count; j++)
		{
			if (villageline[zdepthdrawsorter.DrawOrder[j]].UpdateVillageLine())
			{
				zdepthdrawsorter.RemoveEntryFromListByZDepthListIndex(j);
			}
		}
	}

	public void DrawVillageLineManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < zdepthdrawsorter.DrawOrder.Count; i++)
		{
			villageline[zdepthdrawsorter.DrawOrder[i]].DrawVillageLine(pointspritebatch);
		}
	}
}
