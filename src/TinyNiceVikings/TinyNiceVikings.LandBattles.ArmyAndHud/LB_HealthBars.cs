using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.LandBattles.SpecialAttack;

namespace TinyNiceVikings.LandBattles.ArmyAndHud;

internal class LB_HealthBars
{
	private LBhealthbar playerHealthBar;

	private LBhealthbar EnemyHealthBar;

	internal static bool HealthBarsAreLerping;

	private bool AllowBarFullnessUpdate;

	private float PlyerPercentPersistantGoesDOwnOnBattleStart;

	private float PlayerPercentPersistant_GoesDownAfterBattle;

	private RevisedHealthBarDamageHandler revised_BarhandlerForNewDamage;

	private float TotalPlayerArmySizeAtVeryStartOfEntireBattle;

	public void StartBattle(GenericAttackUnit PlayerAttackUnitAtStartOfBattle, GenericAttackUnit PlayerBaseUnitAfterBattle, float PercentOfEnemyLeft, float RamainingPlayerARmyAsPercent, int EnemiesThatWillDie, int PlayerArmyUnitsThatWillDie, int _TotalPlayerArmySizeAtVeryStartOfEntireBattle, int EnemyArmySize)
	{
		TotalPlayerArmySizeAtVeryStartOfEntireBattle = _TotalPlayerArmySizeAtVeryStartOfEntireBattle;
		if (playerHealthBar == null)
		{
			playerHealthBar = new LBhealthbar(IsForEnemy: false);
			PlayerPercentPersistant_GoesDownAfterBattle = 1f;
			PlyerPercentPersistantGoesDOwnOnBattleStart = 1f;
		}
		EnemyHealthBar = new LBhealthbar(IsForEnemy: true);
		PlayerPercentPersistant_GoesDownAfterBattle = PlyerPercentPersistantGoesDOwnOnBattleStart;
		PlyerPercentPersistantGoesDOwnOnBattleStart *= Math.Max(RamainingPlayerARmyAsPercent, 0f);
		float total = PlayerAttackUnitAtStartOfBattle.GetTotal();
		float total2 = PlayerBaseUnitAfterBattle.GetTotal();
		if (!FlagSettings.BlockNewLandBattleModifierBubbles)
		{
			playerHealthBar.SetTargetValue(PlyerPercentPersistantGoesDOwnOnBattleStart, 1f);
			EnemyHealthBar.SetTargetValue(Math.Max(0f, PercentOfEnemyLeft), 1f);
		}
		HealthBarsAreLerping = true;
		AllowBarFullnessUpdate = false;
		if (!FlagSettings.BlockNewLandBattleModifierBubbles)
		{
			revised_BarhandlerForNewDamage = new RevisedHealthBarDamageHandler(PlayerPercentPersistant_GoesDownAfterBattle, PlyerPercentPersistantGoesDOwnOnBattleStart, Math.Max(0f, PercentOfEnemyLeft), playerHealthBar, EnemyHealthBar, _TotalPlayerArmySizeAtVeryStartOfEntireBattle, EnemyArmySize);
		}
	}

	public void SetPlayerDead()
	{
		playerHealthBar.SetPlayerDead();
	}

	public void StartFiring()
	{
		AllowBarFullnessUpdate = true;
	}

	public void DoDamage(int EnemiesKilled, int PlayersKilled, bool PlayerArmyIsDead, bool EnemyArmyIsDead)
	{
		revised_BarhandlerForNewDamage.DoDamage(EnemiesKilled, PlayersKilled, playerHealthBar, EnemyHealthBar, PlayerArmyIsDead, EnemyArmyIsDead);
	}

	public void BattleIsCompleteRevallidateAfterSpecials(int NumberOfUnitsAlive)
	{
		PlyerPercentPersistantGoesDOwnOnBattleStart = (float)NumberOfUnitsAlive / TotalPlayerArmySizeAtVeryStartOfEntireBattle;
		PlayerPercentPersistant_GoesDownAfterBattle = PlyerPercentPersistantGoesDOwnOnBattleStart;
		revised_BarhandlerForNewDamage.ResetAfterBattle(PlayerPercentPersistant_GoesDownAfterBattle);
	}

	public void RowBarLerpedOnOrOfff(bool ActivateBarNow, bool DeactivateBarNow)
	{
		if (ActivateBarNow || DeactivateBarNow)
		{
			playerHealthBar.UIBarLerpedOnSetPlayerBarPos(ActivateBarNow);
		}
	}

	public void UpdateLB_HealthBars(float DeltaTime, bool ActivateBarNow, bool DeactivateBarNow)
	{
		if (playerHealthBar != null)
		{
			RowBarLerpedOnOrOfff(ActivateBarNow, DeactivateBarNow);
			playerHealthBar.UpdateLBhealthbar(DeltaTime, AllowBarFullnessUpdate, FlagSettings.UseNewLandBattleSimulator);
		}
		if (EnemyHealthBar != null)
		{
			EnemyHealthBar.UpdateLBhealthbar(DeltaTime, AllowBarFullnessUpdate, FlagSettings.UseNewLandBattleSimulator);
			if (EnemyHealthBar.HasBeenAtTargetValueForThisLong > 1f && EnemyHealthBar.TargetPercentage <= 0f && !EnemyHealthBar.LerpingOff)
			{
				EnemyHealthBar.LerpOff(IsForEnemy: true);
			}
			if (ActivateBarNow)
			{
				EnemyHealthBar.LerpOff(IsForEnemy: true);
			}
		}
		if (HealthBarsAreLerping && playerHealthBar != null && playerHealthBar.Complete && EnemyHealthBar.Complete)
		{
			HealthBarsAreLerping = false;
		}
	}

	public void DrawHealthBars(SpriteBatch pointspritebatch)
	{
		if (EnemyHealthBar != null)
		{
			EnemyHealthBar.DrawHealthBar(pointspritebatch, new Vector2(SpecialAttackManager.SpecialAttackLerperForAllUI * 400f, 0f));
		}
		if (playerHealthBar != null)
		{
			playerHealthBar.DrawHealthBar(pointspritebatch, new Vector2((0f - SpecialAttackManager.SpecialAttackLerperForAllUI) * 400f, 0f));
		}
	}
}
