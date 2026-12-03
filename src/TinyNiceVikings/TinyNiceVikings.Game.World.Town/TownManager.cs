using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.Game.World.Town;

internal class TownManager
{
	private List<TownGroup> townmanager;

	private TownName townname;

	public TownManager()
	{
		townname = TownName.None;
		townmanager = new List<TownGroup>();
		for (int i = 0; i < 3; i++)
		{
			townname = WorldLayoutData.getNextTownName(townname, RouteSelectionManager.currentlyselectedRoute);
			TownGroup townGroup = new TownGroup();
			townGroup.SetUpTownGroup(townname);
			townmanager.Add(townGroup);
		}
	}

	public void UpdateTownManager()
	{
		if (RouteSelectionManager.currentlyselectedRoute == Route.WorldBoss)
		{
			return;
		}
		for (int i = 0; i < townmanager.Count; i++)
		{
			if (townmanager[i].UpdateTownGroup())
			{
				townname = WorldLayoutData.getNextTownName(townname, RouteSelectionManager.currentlyselectedRoute);
				townmanager[i].SetUpTownGroup(townname);
			}
		}
	}

	public void DrawTownManager(SpriteBatch pointspritebatch)
	{
		if (RouteSelectionManager.currentlyselectedRoute == Route.WorldBoss)
		{
			return;
		}
		foreach (TownGroup item in townmanager)
		{
			item.DrawTownGroup(pointspritebatch);
		}
	}
}
