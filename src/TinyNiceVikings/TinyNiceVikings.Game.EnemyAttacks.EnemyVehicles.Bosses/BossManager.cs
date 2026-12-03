using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.Bosses;

internal class BossManager
{
	private List<BossContainer> bosscontainers;

	public BossManager()
	{
		bosscontainers = new List<BossContainer>();
	}

	public void UpdateBossManager(float DeltaTime, ingame_BoatManager ingameboatmanager)
	{
		for (int i = 0; i < bosscontainers.Count; i++)
		{
			bosscontainers[i].UpdateBossContainer(DeltaTime, ingameboatmanager);
		}
	}

	public void PreDrawBossManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < bosscontainers.Count; i++)
		{
			bosscontainers[i].PreDrawBossContainer(pointspritebatch);
		}
	}

	public void DrawBossManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < bosscontainers.Count; i++)
		{
			bosscontainers[i].DrawBossContainer(pointspritebatch);
		}
	}
}
