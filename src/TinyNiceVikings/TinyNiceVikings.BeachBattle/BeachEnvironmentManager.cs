using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.BeachEnvironment;
using TinyNiceVikings.TownMenu.Vault;

namespace TinyNiceVikings.BeachBattle;

internal class BeachEnvironmentManager
{
	public Beach beach;

	public BGLayerOneManager BeachLayerOne;

	public BeachSky beachsky;

	public LootVaultManager lootvaultmanager;

	public BeachEnvironmentManager()
	{
		BeachLayerOne = new BGLayerOneManager();
	}

	public void SetUpLoot(PlayerInventory enemyinventory, PlayerStats _playerStats, Player _player)
	{
		lootvaultmanager = new LootVaultManager(enemyinventory, _playerStats, _player);
	}

	public void UpdateBeachEnvironmentManager(float DeltaTime, Player player)
	{
		beachsky.UpdateBeachSky(DeltaTime);
		beach.UpdateBeach(DeltaTime);
		if (lootvaultmanager != null)
		{
			lootvaultmanager.UpdateLootVaultManager(DeltaTime, player);
		}
	}

	public void DrawBeachEnvironmentManager(SpriteBatch pointspritebatch, bool IsWithBarricade)
	{
		beachsky.DrawBeachSky(pointspritebatch);
		BeachLayerOne.DrawBGLayerOneManager(pointspritebatch);
		if (lootvaultmanager != null)
		{
			lootvaultmanager.DrawLootVaultManager(pointspritebatch);
		}
		if (!IsWithBarricade)
		{
			DrawBeachEnvironmentManagerAfterBarricade(pointspritebatch);
		}
	}

	public void DrawBeachEnvironmentManagerAfterBarricade(SpriteBatch pointspritebatch)
	{
		beach.DrawBeach(pointspritebatch);
	}
}
