using TinyNiceVikings.Events.CurrentEvent;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.Bosses.JamesWhaile;

internal class J_Whale_Behaviour : BossBase
{
	public J_Whale_Behaviour(int BossLevel_StartsAtZero)
	{
		TotalHealth = Event_WaveManagerConstructionData.GetHealthForThisBoss(0, BossStats.BossMainHealth);
	}
}
