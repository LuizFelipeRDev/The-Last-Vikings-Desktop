using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen.BoatAssignmentDisplay;
using TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen.PowerDisplay;

namespace TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen;

internal class PVP_ArmyAssignmentManager
{
	private BoatAssignerManager boatassignmentmanager;

	private PowerDisplayManager powerbars;

	private PowerDisplayManager Allypowerbars;

	private PVP_Buttons pvpbuttonmanager;

	private bool Exiting;

	private bool IsForBoat;

	public PVP_ArmyAssignmentManager(Player player, bool IsBoatArmy, ref HSData hsdata, bool IsForLandBattleSiegeTower = false)
	{
		IsForBoat = IsBoatArmy;
		float largestBar = -1f;
		if (player.playerpvpinfo.HasAlly && IsBoatArmy)
		{
			largestBar = ArmyPowerDisplayBars.GetLongestBarIfUsingHeroAndAlly(player);
		}
		Exiting = false;
		PlayerBoatData mostRecentlySelectedBoatData = player.boatdatamanager.GetMostRecentlySelectedBoatData();
		boatassignmentmanager = new BoatAssignerManager(mostRecentlySelectedBoatData.ThisBoatType, player, IsBoatArmy, ref hsdata, IsForLandBattleSiegeTower);
		powerbars = new PowerDisplayManager(player, boatassignmentmanager.MaxSeats, boatassignmentmanager.SeatsBuilt, _IsAlly: false, largestBar, IsBoatArmy);
		pvpbuttonmanager = new PVP_Buttons(boatassignmentmanager.boatssigner.heroframe.WidthOfIcons > 500f);
		pvpbuttonmanager.CheckPlayButtonAllowed(player, ForceInstant: true);
		if (player.playerpvpinfo.HasAlly)
		{
			Allypowerbars = new PowerDisplayManager(player, boatassignmentmanager.MaxSeats, boatassignmentmanager.SeatsBuilt, _IsAlly: true, largestBar);
		}
		CycleOn();
	}

	private void CycleOn()
	{
		powerbars.LerpOn();
		if (Allypowerbars != null)
		{
			Allypowerbars.LerpOn();
		}
		pvpbuttonmanager.LerpOn();
	}

	public void UpdatePVP_ArmyAssignmentManager(Player player, float DeltaTime, HSData hsdata, out bool PressedBack, out bool IsComplete_GoToNextPhase)
	{
		IsComplete_GoToNextPhase = false;
		bool flag = boatassignmentmanager.UpdateBoatAssignerManager(player, DeltaTime, hsdata);
		powerbars.UpdatePowerDisplayManager(DeltaTime, flag, player, boatassignmentmanager.MaxSeats, boatassignmentmanager.SeatsBuilt, IsForBoat);
		if (flag)
		{
			pvpbuttonmanager.CheckPlayButtonAllowed(player, ForceInstant: false);
		}
		if (Allypowerbars != null)
		{
			Allypowerbars.UpdateAllyPowerBars(DeltaTime);
		}
		pvpbuttonmanager.UpdatePVP_Buttons(DeltaTime, player, out PressedBack, out var PressedPlay, IsForBoat);
		if ((PressedPlay | PressedBack) && !Exiting)
		{
			if (!IsForBoat)
			{
				powerbars.LerpOn(LerpOn: false);
			}
			if (boatassignmentmanager.ChangedPrimaryCharcters)
			{
				player.pvp_ticketsystem.SetUploadArmy();
			}
			Exiting = true;
			if (PressedPlay)
			{
				powerbars.Exit();
				if (Allypowerbars != null)
				{
					Allypowerbars.Exit();
				}
			}
		}
		if (Exiting && powerbars.ExitOffset.X < -1020f)
		{
			IsComplete_GoToNextPhase = true;
		}
	}

	public void DrawPVP_ArmyAssignmentManager(SpriteBatch pointspritebatch)
	{
		powerbars.DrawPowerDisplayBars(pointspritebatch);
		if (Allypowerbars != null)
		{
			Allypowerbars.DrawPowerDisplayBars(pointspritebatch);
		}
		boatassignmentmanager.DrawBoatAssignerManager(pointspritebatch, powerbars.ExitOffset);
		pvpbuttonmanager.DrawPVP_Buttons(pointspritebatch, IsForBoat, powerbars.ExitOffset);
	}
}
