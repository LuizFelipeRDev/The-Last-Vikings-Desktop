using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.LandBattles.BattleStart;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;

namespace TinyNiceVikings.LandBattles.LandBattleStartScreen;

internal class LandBattleStartScreenManager
{
	private BattleStartManager battlestartmanager;

	public LandBattleStartScreenManager(Player player)
	{
		battlestartmanager = new BattleStartManager(player);
	}

	public bool UpdateLandBattleStartScreenManager(float DeltaTime, Player player)
	{
		if (LandBattleLocationManager.CurrentStageInLandBattle == 0)
		{
			return battlestartmanager.UpdateBattleStartManager(DeltaTime, player);
		}
		return true;
	}

	public void DrawLandBattleStartScreenManager(SpriteBatch pointspritebatch)
	{
		if (LandBattleLocationManager.CurrentStageInLandBattle == 0)
		{
			battlestartmanager.DrawBattleStartManager(pointspritebatch);
		}
	}
}
