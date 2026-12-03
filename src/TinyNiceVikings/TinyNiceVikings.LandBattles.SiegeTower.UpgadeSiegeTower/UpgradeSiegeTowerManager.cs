using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower;

internal class UpgradeSiegeTowerManager
{
	private SiregeTowerButtonManager buttonmanager;

	private ManageSiegeTowerViewManager managesiegetowermanager;

	public bool ShowingUpgradeView;

	private bool DisableManageButton;

	public UpgradeSiegeTowerManager(Player player)
	{
		ShowingUpgradeView = false;
		if (player.stats.LandBattlesWon == 0 && !FlagSettings.SkipTutorial)
		{
			DisableManageButton = true;
		}
		buttonmanager = new SiregeTowerButtonManager(player);
	}

	public void StartRaid()
	{
		buttonmanager.StartRaid();
		if (ShowingUpgradeView)
		{
			managesiegetowermanager.StartRaid();
		}
	}

	public void UpdateUpgradeSiegeTowerManager(float DeltaTime, Player player, out bool ClickedBack, ref HSData hsdata)
	{
		ClickedBack = false;
		if (!DisableManageButton)
		{
			if (buttonmanager.UpdateSiregeTowerButtonManager(DeltaTime, player, ShowingUpgradeView, out ClickedBack) && !ShowingUpgradeView)
			{
				ShowingUpgradeView = true;
				managesiegetowermanager = new ManageSiegeTowerViewManager(player);
			}
			if (ShowingUpgradeView && managesiegetowermanager.UpdateManageSiegeTowerViewManager(DeltaTime, player, ref hsdata))
			{
				ShowingUpgradeView = false;
				SiegeTowerManager.BlockLandBattleRaidButton = false;
				buttonmanager.ResetAfterViewingSUbPage();
			}
		}
	}

	public void DrawUpgradeSiegeTowerManager(SpriteBatch pointspritebatch)
	{
		if (!DisableManageButton)
		{
			buttonmanager.DrawSiregeTowerButtonManager(pointspritebatch);
			if (ShowingUpgradeView)
			{
				managesiegetowermanager.DrawManageSiegeTowerViewManager(pointspritebatch);
			}
		}
	}
}
