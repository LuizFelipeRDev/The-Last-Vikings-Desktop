namespace TinyNiceVikings.MissionSystem;

internal class MissionData
{
	public void GetNewDailyMission(Player player)
	{
		MISSIONTYPE mISSIONTYPE = player.playermissions.Daily;
		bool flag = false;
		while (!flag)
		{
			while (player.playermissions.Daily == mISSIONTYPE)
			{
				mISSIONTYPE = (MISSIONTYPE)Game1.Rnd.Next(0, 14);
			}
			if (player.stats.PVPBattlesTotal == 0)
			{
				if (mISSIONTYPE == MISSIONTYPE.PlayXPVPBattles)
				{
					if (player.checkInSystem.TotalUniqueDaysCheckedIn >= 4)
					{
					}
				}
				else if (player.checkInSystem.TotalUniqueDaysCheckedIn % 4 == 0 && player.checkInSystem.TotalUniqueDaysCheckedIn < 13 && player.checkInSystem.TotalUniqueDaysCheckedIn > 0)
				{
					mISSIONTYPE = MISSIONTYPE.PlayXPVPBattles;
				}
			}
			switch (mISSIONTYPE)
			{
			case MISSIONTYPE.RaidSpecificTown:
			{
				player.trophy_andworldprogress.GetStageToPlayForMissions(out var Wave, out var Stage, ForceLandBattle: false);
				player.playermissions.SetRaidSpecificTown(Wave, Stage);
				break;
			}
			case MISSIONTYPE.RaidAnyTown:
				player.playermissions.SetRaidAnyTown();
				break;
			case MISSIONTYPE.ReachSpeedOf:
				player.playermissions.SetReachSpeedOf(player);
				break;
			case MISSIONTYPE.PlayXPVPBattles:
				player.playermissions.SetPVPRaid(player);
				break;
			}
		}
	}
}
