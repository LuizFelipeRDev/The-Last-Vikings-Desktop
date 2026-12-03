using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Economy;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen.BoatAssignmentDisplay.AvaliableHerosGrid;

namespace TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen.BoatAssignmentDisplay;

internal class BoatAssignerManager
{
	private AvailableHeroesManager availableheroesgrid;

	public BoatAssignmentManager boatssigner;

	public int SeatsBuilt;

	public bool ChangedPrimaryCharcters;

	public int MaxSeats;

	private bool IsForBoat;

	public BoatAssignerManager(BoatType boattype, Player player, bool _IsForBoat, ref HSData hsdata, bool IsForLandBattleSiegeTower)
	{
		IsForBoat = _IsForBoat;
		availableheroesgrid = new AvailableHeroesManager(player, IsForBoat, ref hsdata, IsForLandBattleSiegeTower);
		SeatsBuilt = player.boatdatamanager.playerboatdata[(int)boattype].SeatsBuilt;
		MaxSeats = BoatCosts.GetMaximumSeatsForThisBoat(boattype);
		if (!IsForBoat)
		{
			MaxSeats = player.siegetowerstatus.GetNumberOfHeroesThatCanBeDeployed();
			SeatsBuilt = MaxSeats;
		}
		boatssigner = new BoatAssignmentManager(player, boattype, SeatsBuilt, MaxSeats, IsForBoat);
	}

	public bool UpdateBoatAssignerManager(Player player, float DeltaTime, HSData hsdata)
	{
		bool flag = false;
		int num = boatssigner.UpdateBoatAssignmentManager(DeltaTime, player, availableheroesgrid.IsDraggigVerticlaly);
		if (num != -1)
		{
			flag = player.herostatusinfo.UnnasignPVPHero(num, IsForBoat);
		}
		HEROTYPE hEROTYPE = availableheroesgrid.UpdateAvailableHeroesManager(player, DeltaTime, boatssigner.CanDragHorizontally, boatssigner.IsDraggingHorizontally, hsdata);
		if (hEROTYPE != HEROTYPE.None)
		{
			bool AlreadyInList;
			bool flag2 = player.herostatusinfo.TryToAssignThisPVPHero(hEROTYPE, MaxSeats, out AlreadyInList, IsForBoat);
			if (flag2 || AlreadyInList)
			{
				if (AlreadyInList)
				{
					player.herostatusinfo.UnnasignPVPHeroByHeroID((int)hEROTYPE);
				}
				ChangedPrimaryCharcters = true;
				flag = true;
			}
		}
		if (flag)
		{
			availableheroesgrid.ResetIcons(player);
			boatssigner.ResetIcons(player, MaxSeats, SeatsBuilt);
		}
		return flag;
	}

	public void DrawBoatAssignerManager(SpriteBatch pointspritebatch, Vector2 ExitOffset)
	{
		availableheroesgrid.DrawAvailableHeroesManager(pointspritebatch, ExitOffset);
		boatssigner.DrawBoatAssignmentManager(pointspritebatch, ExitOffset);
	}
}
