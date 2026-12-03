using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.BeachBattle.Barricade;

internal class BarricadeSmashData
{
	internal static int GetDefaultBarricadeSmashCounter(TownName townname, int Wave)
	{
		int num = 0;
		num = (int)(townname + 4);
		num = ((townname < TownName.England6) ? ((townname >= TownName.England4) ? 150 : 100) : ((townname < TownName.England11) ? 250 : ((townname < TownName.England16) ? 500 : ((townname >= TownName.England21) ? 2000 : 1000))));
		return num + 2000 * Wave;
	}
}
