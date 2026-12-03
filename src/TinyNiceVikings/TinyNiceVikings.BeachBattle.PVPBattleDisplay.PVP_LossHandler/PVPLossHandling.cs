namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.PVP_LossHandler;

internal class PVPLossHandling
{
	internal static void HandleDraw(Player player)
	{
		player.livestats.WasNemesisLoss = false;
		player.livestats.WasPVPLoss = false;
		player.livestats.WasPVPDraw = true;
	}

	internal static void HandleNemesis(Player player)
	{
		player.livestats.WasNemesisLoss = true;
		player.livestats.WasPVPLoss = false;
		player.livestats.WasPVPDraw = false;
	}

	internal static void HandleLoss(Player player)
	{
		player.livestats.WasPVPLoss = true;
		player.livestats.WasNemesisLoss = false;
		player.livestats.WasPVPDraw = false;
	}

	internal static void HandleAllyVictory(Player player)
	{
		player.livestats.WasPVPDraw = false;
		player.livestats.WasNemesisLoss = false;
		player.livestats.WasPVPLoss = false;
	}

	internal static void OnPVPComplete(Player player)
	{
		if (!player.livestats.WasNemesisLoss)
		{
			if (player.livestats.WasPVPLoss)
			{
				player.playerpvpinfo.SetUpAllyFromCurrentOpponent();
			}
			else
			{
				player.playerpvpinfo.CancelAlly();
			}
		}
	}
}
