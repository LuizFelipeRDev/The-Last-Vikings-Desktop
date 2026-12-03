using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.Bosses.JamesWhaile;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.Bosses;

internal class BossContainer
{
	private int BossLevel_StartsAtZero;

	private J_Whale_Behaviour j_whale;

	public BossContainer()
	{
		BossLevel_StartsAtZero = 0;
		j_whale = new J_Whale_Behaviour(BossLevel_StartsAtZero);
	}

	public void UpdateBossContainer(float DeltaTime, ingame_BoatManager ingameboatmanager)
	{
	}

	public void PreDrawBossContainer(SpriteBatch pointspritebatch)
	{
	}

	public void DrawBossContainer(SpriteBatch pointspritebatch)
	{
	}
}
