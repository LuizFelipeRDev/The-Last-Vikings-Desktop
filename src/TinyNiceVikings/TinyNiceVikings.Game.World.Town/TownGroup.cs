using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.WorldLayout;

namespace TinyNiceVikings.Game.World.Town;

internal class TownGroup
{
	public bool Active;

	private List<Building> buildings;

	private int LastIndex;

	private float LastIndexSize;

	public TownGroup()
	{
		Active = false;
	}

	public void SetUpTownGroup(TownName townname)
	{
		int townLocation = WorldLayoutData.GetTownLocation((int)townname);
		Active = true;
		buildings = new List<Building>();
		BuildingData[] buildingDataForThisTown = TownLoyoutData.GetBuildingDataForThisTown(townname);
		int num = 0;
		foreach (Building building2 in buildings)
		{
			building2.bActive = false;
		}
		for (int i = 0; i < buildingDataForThisTown.Length; i++)
		{
			if (i < buildings.Count)
			{
				buildings[i].SetUpBuilding(buildingDataForThisTown[i], townLocation);
				continue;
			}
			Building building = new Building();
			building.SetUpBuilding(buildingDataForThisTown[i], townLocation);
			buildings.Add(building);
		}
		float num2 = -1000f;
		for (int j = 0; j < buildings.Count; j++)
		{
			if (buildings[j].vLocation.X > num2)
			{
				num2 = buildings[j].vLocation.X;
				LastIndex = j;
			}
		}
		LastIndexSize = buildings[LastIndex].scale * (float)buildings[LastIndex].DrawRect.Width;
	}

	public bool UpdateTownGroup()
	{
		bool result = false;
		if (Active)
		{
			foreach (Building building in buildings)
			{
				building.UpdateBuilding();
			}
			if (RenderMath.TranslateWorldOffsetDistanceToScreenSpace(buildings[LastIndex], XOnly: true).X < 0f - LastIndexSize)
			{
				result = true;
				Active = false;
			}
		}
		return result;
	}

	public void DrawTownGroup(SpriteBatch pointspritebatch)
	{
		if (!Active)
		{
			return;
		}
		foreach (Building building in buildings)
		{
			building.DrawnBuilding(pointspritebatch);
		}
	}
}
