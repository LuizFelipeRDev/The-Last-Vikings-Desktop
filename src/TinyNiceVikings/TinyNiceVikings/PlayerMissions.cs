using SEngine;
using TinyNiceVikings.MissionSystem;

namespace TinyNiceVikings;

internal class PlayerMissions
{
	public MISSIONTYPE Daily;

	private int ValueZero;

	private int Valueone;

	public PlayerMissions()
	{
		Daily = MISSIONTYPE.None;
	}

	public void SetRaidSpecificTown(int Wave, int Stage)
	{
		Daily = MISSIONTYPE.RaidSpecificTown;
		ValueZero = Wave;
		Valueone = Stage;
	}

	public void SetRaidAnyTown()
	{
		Daily = MISSIONTYPE.RaidSpecificTown;
		Valueone = -1;
		ValueZero = -1;
	}

	public void SetReachSpeedOf(Player player)
	{
		int unvallidatedValue = player.stats.speed.GetUnvallidatedValue();
		Daily = MISSIONTYPE.ReachSpeedOf;
	}

	public void SetPVPRaid(Player player)
	{
		Valueone = 0;
		int num = Game1.Rnd.Next(0, 10);
		int num2 = Game1.Rnd.Next(0, 15);
		if (player.stats.PVPBattlesTotal > 100)
		{
			if (ValueZero < 4)
			{
				ValueZero = 1;
				if (num2 > 6)
				{
					Valueone = 1;
				}
			}
			else if (ValueZero < 9)
			{
				ValueZero = 2;
				if (num2 > 14)
				{
					Valueone = 1;
				}
			}
			else
			{
				ValueZero = 3;
			}
		}
		if (player.stats.PVPBattlesTotal > 30)
		{
			if (ValueZero < 6)
			{
				ValueZero = 1;
				if (num2 > 7)
				{
					Valueone = 1;
				}
			}
			else
			{
				ValueZero = 2;
			}
		}
		else if (player.stats.PVPBattlesTotal > 10)
		{
			if (ValueZero < 8)
			{
				ValueZero = 1;
			}
			else if (ValueZero < 9)
			{
				ValueZero = 2;
			}
		}
		else
		{
			ValueZero = 1;
		}
	}

	public void LoadPlayerMissions(Reader reader)
	{
	}

	public void SavePlayerMissions(Writer writer)
	{
	}
}
