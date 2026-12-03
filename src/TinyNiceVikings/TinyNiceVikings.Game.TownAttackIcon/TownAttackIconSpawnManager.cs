using SEngine;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.Game.TownAttackIcon;

internal class TownAttackIconSpawnManager
{
	private TownName nexttown;

	internal static TownName BlockedTown;

	public TownAttackIconSpawnManager()
	{
		nexttown = TownName.None;
		BlockedTown = TownName.None;
		nexttown = WorldLayoutData.getNextTownName(nexttown, RouteSelectionManager.currentlyselectedRoute);
		if (RouteSelectionManager.IsGuardianSpecialStarrt)
		{
			BlockedTown = (TownName)RouteSelectionManager.GetIndexForTown();
		}
		RouteSelectionManager.IsGuardianSpecialStarrt = false;
	}

	public void DoNewWave()
	{
		nexttown = TownName.England1;
		RouteSelectionManager.SetIndexForTown(-1);
	}

	public TownName UpdateTownAttackIconSpawnManager()
	{
		TownName result = TownName.None;
		float num = 2000f + Sengine.WorldOriginandScale.X;
		if (nexttown != TownName.Count && (int)nexttown < WorldLayoutData.GetTownArrayLength() && num > (float)WorldLayoutData.GetTownLocation((int)nexttown))
		{
			result = nexttown;
			nexttown++;
		}
		return result;
	}
}
