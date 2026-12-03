using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Rendering;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.Game.World.Sky.Clouds;

internal class CloudManager
{
	private ZDepthDrawSorter zdepthdrawsorter;

	private List<Clouds> clouds;

	private float NextSpawnPoint;

	public CloudManager()
	{
		clouds = new List<Clouds>();
		for (int i = 0; i < 20; i++)
		{
			Clouds item = new Clouds();
			clouds.Add(item);
		}
		zdepthdrawsorter = new ZDepthDrawSorter();
		NextSpawnPoint = 0f;
	}

	public void UpdateCloudManager()
	{
		if (WorldLayoutData.CurrentlyActive_Cloudtype != GameCloudType.None && Sengine.WorldOriginandScale.X > NextSpawnPoint)
		{
			float num = Game1.Rnd.Next((int)(WorldData.CloudsZDepthMin * 100f), (int)(WorldData.CloudsZDepthMax * 100f));
			num *= 0.01f;
			bool flag = false;
			for (int i = 0; i < clouds.Count; i++)
			{
				if (!flag && clouds[i].SetNewCloud(WorldLayoutData.CurrentlyActive_Cloudtype, ref NextSpawnPoint, num))
				{
					flag = true;
					zdepthdrawsorter.AddNewEntryToList(i, clouds.Cast<GameObject>().ToList());
				}
			}
		}
		for (int j = 0; j < zdepthdrawsorter.DrawOrder.Count; j++)
		{
			if (clouds[zdepthdrawsorter.DrawOrder[j]].UpdateClouds())
			{
				zdepthdrawsorter.RemoveEntryFromListByZDepthListIndex(j);
			}
		}
	}

	public void DrawCloudManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < zdepthdrawsorter.DrawOrder.Count; i++)
		{
			clouds[zdepthdrawsorter.DrawOrder[i]].DrawClouds(pointspritebatch);
		}
	}
}
