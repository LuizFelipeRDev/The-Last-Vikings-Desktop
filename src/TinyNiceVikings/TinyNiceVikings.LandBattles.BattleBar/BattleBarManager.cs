using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Game.RowBar;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.LandBattles.BattleBar.BattleBarIcons;
using TinyNiceVikings.LandBattles.BattleBar.ChainIcons;
using TinyNiceVikings.LandBattles.LandBattleTutorials;
using TinyNiceVikings.LandBattles.SpecialAttack;

namespace TinyNiceVikings.LandBattles.BattleBar;

internal class BattleBarManager
{
	private RowBarManager rowbarmanager;

	private bool RowBarIsActive;

	private BattleBarIconStatusManager battlebarstatus;

	private LanBatChainIconManager chainmanager;

	public BattleBarManager(Player player)
	{
		RowBarIsActive = false;
		battlebarstatus = new BattleBarIconStatusManager(player);
		CurrentBattleIconStatus.Reset();
		chainmanager = new LanBatChainIconManager();
	}

	public void ActivateOrResumeNewRun(Player player, bool IsResume, bool ThisWaveIsComplete)
	{
		if (ThisWaveIsComplete)
		{
			RowBarIsActive = false;
			return;
		}
		BarGameplayProgressRecord progressrecord = null;
		bool flag = false;
		if (rowbarmanager != null)
		{
			progressrecord = rowbarmanager.progressrecord;
			flag = true;
		}
		rowbarmanager = new RowBarManager(player, _IsForLandBattle: true);
		if (flag)
		{
			rowbarmanager.progressrecord = progressrecord;
		}
		battlebarstatus.DeactivateIconsForBattle(IsLerpOff: false);
		RowBarIsActive = true;
	}

	public void SubRunComplete_DeactivateRowBar(Player player)
	{
		rowbarmanager.LandBattleRunComplete_LerpOff();
		battlebarstatus.DeactivateIconsForBattle(IsLerpOff: true);
	}

	public bool UpdateBattleBarManager(float DeltaTime, Player player)
	{
		bool result = false;
		if (RowBarIsActive)
		{
			if (!landBattkleTutorialManager.BlockRowBarScrollingComponentFromScrollingOnToSCreen)
			{
				TargetZone targetZone = rowbarmanager.UpdateRowBarManager(player, DeltaTime);
				if (targetZone != TargetZone.None)
				{
					rowbarmanager.progressrecord.DoAction(targetZone, StartTheboost: false, IsLandBattleMode: true);
					if (!TutorialForcedItems.SpecialFlagForTutorial_LandBattle_BlockChains)
					{
						result = chainmanager.DoEvent(rowbarmanager.progressrecord);
					}
					else
					{
						rowbarmanager.progressrecord.LastTargetZoneHit = TargetZone.None;
					}
					battlebarstatus.TargetZoneSelected(targetZone);
				}
			}
			battlebarstatus.UpdateBattleBarIconStatusManager(DeltaTime);
			chainmanager.UpdateLanBatChainIconManager(DeltaTime);
		}
		return result;
	}

	public void DrawBattleBarManager(SpriteBatch pointspritebatch)
	{
		if (RowBarIsActive)
		{
			if (!landBattkleTutorialManager.BlockRowBarScrollingComponentFromScrollingOnToSCreen)
			{
				rowbarmanager.DrawRowBarManager(pointspritebatch, null);
			}
			battlebarstatus.DrawBattleBarIconStatusManager(pointspritebatch);
			chainmanager.DrawLanBatChainIconManager(pointspritebatch, new Vector2((0f - SpecialAttackManager.SpecialAttackLerperForAllUI) * -300f, 0f));
		}
	}
}
