using TinyNiceVikings.BeachBattle.PVPBattleDisplay.PVP_LossHandler;

namespace TinyNiceVikings.Annalytics.Flurry;

internal class OnFinishPVP
{
	internal static void DoFinishPVP(Player player)
	{
		PVPLossHandling.OnPVPComplete(player);
	}
}
