using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.WorldLayout;

internal class RouteContainer
{
	public TownName[] townsforthisroute;

	public RouteContainer(Route route)
	{
		switch (route)
		{
		case Route.SinglePlayerGame:
		{
			townsforthisroute = new TownName[25];
			for (int j = 0; j < 25; j++)
			{
				townsforthisroute[j] = (TownName)j;
			}
			break;
		}
		case Route.DailyCI:
		{
			townsforthisroute = new TownName[25];
			for (int k = 0; k < 25; k++)
			{
				townsforthisroute[k] = (TownName)(k + 25);
			}
			break;
		}
		case Route.Mission02:
		{
			townsforthisroute = new TownName[25];
			for (int i = 0; i < 25; i++)
			{
				townsforthisroute[i] = (TownName)(i + 50);
			}
			break;
		}
		}
	}
}
