using TinyNiceVikings.BeachBattle.BeachEnvironment;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.BeachBattle.PresetBeachEnvironment;

internal class CheckForPresetEnvironment
{
	internal static bool SetUpPresetEnvironment(ref BeachEnvironmentManager beachenvironment, TownName townname)
	{
		if (townname == (TownName)(-1))
		{
			townname = TownName.England1;
			BeachBattleManager.townnameUnderAttack = TownName.England1;
		}
		beachenvironment.beachsky = new BeachSky(BeachSkyData.GetSky(townname));
		beachenvironment.beach = new Beach(BeachEnvironmentData.GetModulousValue(townname), BeachEnvironmentData.GetBattleFieldGroundType(townname), BeachEnvironmentData.getTopBattleFieldTopEdgeType(townname), BeachEnvironmentData.GetWaterModulousValue(townname));
		beachenvironment.BeachLayerOne = new BGLayerOneManager(BeachBattleManager.townnameUnderAttack);
		bool flag = false;
		if (RouteSelectionManager.currentlyselectedRoute == Route.Mercenaries)
		{
			flag = true;
			Preset_PVPRaid.SetUpPVPRaid(ref beachenvironment);
		}
		else if (RouteSelectionManager.currentlyselectedRoute == Route.MultiPlayer)
		{
			flag = true;
			Preset_PVPRaid.SetUpPVPRaid(ref beachenvironment);
		}
		else
		{
			flag = true;
			Preset_Lindisfarne.SetUpLindisfarne(ref beachenvironment);
			switch (townname)
			{
			case TownName.England1:
				flag = true;
				Preset_Lindisfarne.SetUpLindisfarne(ref beachenvironment);
				break;
			case TownName.England2:
				flag = true;
				Preset_Bamborough.SetUpBamborough(ref beachenvironment);
				break;
			case TownName.England3:
				flag = true;
				Preset_England03.SetUpEngland03(ref beachenvironment);
				break;
			case TownName.England4:
				flag = true;
				Preset_England04.SetUpEngland04(ref beachenvironment);
				break;
			case TownName.England5:
				flag = true;
				Preset_England05.SetUpEngland05(ref beachenvironment);
				break;
			case TownName.England6:
				flag = true;
				Preset_England06.SetUpEngland06(ref beachenvironment);
				break;
			case TownName.England7:
				flag = true;
				Preset_England07.SetUpEngland07(ref beachenvironment);
				break;
			case TownName.England8:
				flag = true;
				Preset_Desert.SetUpDesert(ref beachenvironment);
				break;
			case TownName.England9:
				flag = true;
				Preset_AnthillDesert.SetUpAnthillDesert(ref beachenvironment);
				break;
			case TownName.England10:
				flag = true;
				Preset_Desert2.SetUpDesert2(ref beachenvironment);
				break;
			case TownName.England11:
				flag = true;
				Preset_England11.SetUpEngland11(ref beachenvironment);
				break;
			case TownName.England12:
				flag = true;
				Preset_England12.SetUpEngland12(ref beachenvironment);
				break;
			case TownName.England13:
				flag = true;
				Preset_England13.SetUpEngland13(ref beachenvironment);
				break;
			case TownName.England14:
				flag = true;
				Preset_England14.SetUpEngland14(ref beachenvironment);
				break;
			case TownName.England15:
				flag = true;
				Preset_England15.SetUpEngland15(ref beachenvironment);
				break;
			case TownName.England16:
				flag = true;
				Preset_StiltEuropeanHouses.SetUpStiltEuropeanHouses(ref beachenvironment);
				break;
			case TownName.England17:
				flag = true;
				Preset_ChinaTown.SetUpChinaTown(ref beachenvironment);
				if (WaveWrapManager.CurrentWave == 2)
				{
					Preset_NightGhostTown.SetUpNightGhostTown(ref beachenvironment);
				}
				break;
			case TownName.England18:
				flag = true;
				Preset_PeacefulVillage.SetUpPeacefulVillage(ref beachenvironment);
				break;
			case TownName.England19:
				flag = true;
				Preset_England09.SetUpEngland09(ref beachenvironment);
				break;
			case TownName.England20:
				flag = true;
				Preset_England08.SetUpEngland08(ref beachenvironment);
				break;
			case TownName.England21:
				flag = true;
				Preset_FlowerTown.SetUpFlowerTown(ref beachenvironment);
				break;
			case TownName.England22:
				flag = true;
				Preset_TentTown.SetUpTentTown(ref beachenvironment);
				break;
			case TownName.England23:
				flag = true;
				Preset_StrawYurts.SetUpStrawYurts(ref beachenvironment);
				break;
			case TownName.England24:
				flag = true;
				Preset_England24.SetUpEngland24(ref beachenvironment);
				break;
			case TownName.England25:
				flag = true;
				Preset_TallRoofBuildings.SetUpTallRoofBuildings(ref beachenvironment);
				break;
			}
		}
		return flag;
	}
}
