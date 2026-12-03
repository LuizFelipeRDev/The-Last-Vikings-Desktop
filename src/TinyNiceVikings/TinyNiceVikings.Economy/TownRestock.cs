using System;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.Economy;

internal class TownRestock
{
	internal static int GetReplenishmentLevelOutOfFive(Player player, TownName townname, int Wave = 0)
	{
		int num = 0;
		if (player.trophy_andworldprogress.trophiesandprogress_FullWave.Count < Wave)
		{
			if (player.trophy_andworldprogress.trophiesandprogress_FullWave[Wave].NumberOfTimeseEachStageRaided[(int)townname] != 0)
			{
				bool WasServerTime = false;
				DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime);
				DateTime dateTime = new DateTime(player.trophy_andworldprogress.trophiesandprogress_FullWave[Wave].relicstatuses[(int)townname].TimeOceanLastRaided);
				while (dateTimeNow > dateTime && num < 5)
				{
					num++;
					dateTime = dateTime.AddHours(EconomyData.GetHoursForEachStarRechargeOnTown());
				}
			}
			else
			{
				num = 5;
			}
		}
		return num;
	}
}
