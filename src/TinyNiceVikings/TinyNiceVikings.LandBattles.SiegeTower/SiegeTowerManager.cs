using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LandBattles.SiegeTower.SiegeTowerObject;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower;

namespace TinyNiceVikings.LandBattles.SiegeTower;

internal class SiegeTowerManager
{
	private SiegeTower_O siegetowerobject;

	private UpgradeSiegeTowerManager upgrademanager;

	internal static bool BlockLandBattleRaidButton = false;

	public SiegeTowerManager(Player player)
	{
		upgrademanager = new UpgradeSiegeTowerManager(player);
		siegetowerobject = new SiegeTower_O();
	}

	public void StartRaid()
	{
		upgrademanager.StartRaid();
	}

	public void UpdateSiegeTowerManager(float DeltaTime, Player player, out bool ClickedBack, ref HSData hsdata)
	{
		upgrademanager.UpdateUpgradeSiegeTowerManager(DeltaTime, player, out ClickedBack, ref hsdata);
		siegetowerobject.UpdateSiegeTower_O();
	}

	public void DrawSiegeTowerManager(SpriteBatch pointspritebatch)
	{
		siegetowerobject.DrawSiegeTower_O(pointspritebatch);
	}

	public void PostDrawSiegeTowerManager(SpriteBatch pointspritebatch)
	{
		upgrademanager.DrawUpgradeSiegeTowerManager(pointspritebatch);
	}
}
