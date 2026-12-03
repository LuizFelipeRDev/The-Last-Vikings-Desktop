using SEngine.Localization;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.TownMenu.RoutePicker;

internal class RouteData
{
	internal static string GetRoutNameToString(Route route, Player player)
	{
		string result = "";
		switch (route)
		{
		case Route.SinglePlayerGame:
			result = WorldLayoutData.GetRouteName(player.stats.HighestWaveEverReached);
			break;
		case Route.DailyCI:
			result = player.currentmissions.GetMissionString(0);
			break;
		case Route.Mission02:
			result = player.currentmissions.GetMissionString(1);
			break;
		case Route.MultiPlayer:
			result = Localization.GetText(1523);
			break;
		case Route.WorldBoss:
			result = Localization.GetText(1524);
			break;
		case Route.Mercenaries:
			result = "RENT MERCENARIES";
			break;
		}
		return result;
	}

	internal static string GetDescription(Route route, Player player)
	{
		string text = " ";
		switch (route)
		{
		case Route.MultiPlayer:
			if (FlagSettings.BlockPVP)
			{
				return Localization.GetText(1526);
			}
			return Localization.GetText(1527);
		case Route.Mercenaries:
			return "Ship Of the Dead";
		case Route.DailyCI:
			return player.currentmissions.GetMissionProgressString(0);
		case Route.Mission02:
			return player.currentmissions.GetMissionProgressString(1);
		default:
		{
			int num = player.trophy_andworldprogress.trophiesandprogress_FullWave.Count * 25;
			if (num < 25)
			{
				num = 25;
			}
			int num2 = 0;
			for (int i = 0; i < player.trophy_andworldprogress.trophiesandprogress_FullWave.Count; i++)
			{
				num2 += player.trophy_andworldprogress.GetNumberOfMedalsProgress(route, i);
			}
			return Localization.GetText(1529) + num2 + "/" + num;
		}
		}
	}
}
