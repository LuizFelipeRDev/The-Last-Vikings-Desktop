using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.ArmyBoatAndBattle;
using TinyNiceVikings.Economy;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.HeroInfo.HeroSpecials;
using TinyNiceVikings.LandBattles.ArmyAndHud;
using TinyNiceVikings.LandBattles.LandBattleCombat;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.LandBattles.RevisedBattleController;
using TinyNiceVikings.LandBattles.SpecialAttack.AttackRender;
using TinyNiceVikings.LandBattles.SpecialAttack.CriticalPowerDisplay;
using TinyNiceVikings.LandBattles.SpecialAttack.SpecialButton;
using TinyNiceVikings.LandBattles.SpecialAttack.SpecialQueue;
using TinyNiceVikings.LandBattles.XPDrop;

namespace TinyNiceVikings.LandBattles.SpecialAttack;

internal class SpecialAttackManager
{
	internal static int MaximumQueuLength = 4;

	private AttackButtonManager_Internal attackbuttonmanager;

	private SpecialQueueManager specialqueuemanager;

	private AttackRenderer attackrenderer;

	private ClashRenderer clashrenderer;

	internal static bool SpecialAttackIsActive;

	internal static bool SpecialAttackJustFinished;

	public bool BattleIsActive;

	internal static List<HeroSkillAndLevelPair> SkillsWaitingToBeRendered;

	internal static float SpecialAttackLerperForAllUI;

	private LerpHandler_Float lerper_forExternalUI;

	private float SpawnWaitTimer;

	private XPDropManager xpdropmanager;

	public SpecialAttackManager(Player player)
	{
		clashrenderer = new ClashRenderer();
		SpawnWaitTimer = 0f;
		lerper_forExternalUI = new LerpHandler_Float();
		SpecialAttackLerperForAllUI = 0f;
		attackbuttonmanager = new AttackButtonManager_Internal(player);
		specialqueuemanager = new SpecialQueueManager();
		attackrenderer = new AttackRenderer();
		BattleIsActive = false;
		SkillsWaitingToBeRendered = new List<HeroSkillAndLevelPair>();
	}

	public void PlayerArmySetUp(AttackingGroupController playerAttackingGroupController)
	{
		xpdropmanager = new XPDropManager(playerAttackingGroupController);
	}

	public void SetAttackState(bool IsAttacking)
	{
		BattleIsActive = true;
		lerper_forExternalUI.SetLerp(SetStartingSize: true, 0f, 1f, 3f, ForceResetSpeed: true);
	}

	public void StartGame()
	{
		if (!FlagSettings.BlockNewLandBattleModifierBubbles)
		{
			attackbuttonmanager.StartGame();
		}
		SpecialAttackIsActive = false;
		SpecialAttackJustFinished = false;
	}

	public void ChainComplete()
	{
		if (!FlagSettings.BlockNewLandBattleModifierBubbles)
		{
			attackbuttonmanager.AddChain();
		}
	}

	internal static void AddAttacksFromQueue(List<HeroSkillAndLevelPair> attacks, SpecialAttackManager specialattackmanager)
	{
		if (TutorialForcedItems.SpecialFlagForTutorial_LandBattle_BlockChains)
		{
			return;
		}
		for (int i = 0; i < attacks.Count; i++)
		{
			SkillsWaitingToBeRendered.Add(attacks[i]);
			if (i == 0)
			{
				specialattackmanager.SetAttackState(IsAttacking: true);
			}
		}
	}

	public void ArmiesStartedFiringNow()
	{
		SpecialAttackIsActive = true;
	}

	private void CheckNewAttack()
	{
	}

	public void UpdateSpecialAttackManager(float DeltaTime, Player player, LandBattleHistoryContainer_ForSpecials battlehistoryholder, COMBATSTATE combatstate, AttackingGroupController playerAttackingGroupController)
	{
		if (player.stats.LandBattlesWon != 0 || LandBattleLocationManager.CurrentStageInLandBattle == 0)
		{
		}
		if (FlagSettings.BlockNewLandBattleModifierBubbles)
		{
			return;
		}
		HEROSKILL hEROSKILL = attackbuttonmanager.UpdateAttackButtonManager(DeltaTime, player, out var IndexTapped, out var HeroLevel);
		if (hEROSKILL != HEROSKILL.None)
		{
			bool flag = false;
			if (playerAttackingGroupController == null)
			{
				flag = true;
			}
			else if (playerAttackingGroupController.GetNumberOfCharactersAlive() > 0)
			{
				flag = true;
			}
			if (flag)
			{
				if (!specialqueuemanager.AddNewheroskill(hEROSKILL, attackbuttonmanager.Buttons[IndexTapped].vLocation + attackbuttonmanager.ScrollOnOffset + attackbuttonmanager.ButtonCorePosition, HeroLevel))
				{
					attackbuttonmanager.TappOnButtonBlocked(IndexTapped);
				}
				else
				{
					attackbuttonmanager.Activate(IndexTapped);
				}
				if (combatstate != COMBATSTATE.Fighting)
				{
				}
			}
			else
			{
				hEROSKILL = HEROSKILL.None;
			}
		}
		if (combatstate == COMBATSTATE.Fighting && !RevisedBattleHandler.BattleIsDone)
		{
			AddAttacksFromQueue(specialqueuemanager.GetQueuedAttacks(Consume: true), this);
		}
		if (!TutorialForcedItems.SpecialFlagForTutorial_LandBattle_BlockChains)
		{
			SpawnWaitTimer -= DeltaTime;
		}
		if ((SpecialAttackIsActive || combatstate == COMBATSTATE.Fighting) && SkillsWaitingToBeRendered.Count > 0 && SpawnWaitTimer <= 0f)
		{
			SpecialAttackIsActive = true;
			SpawnWaitTimer = 1.5f;
			attackrenderer.StartAttack(SkillsWaitingToBeRendered[0].heroskill, SkillsWaitingToBeRendered[0].HeroLevel);
			clashrenderer.SetUpNewAttack(SkillsWaitingToBeRendered[0].heroskill, SkillsWaitingToBeRendered[0].HeroLevel, EnemyArmyManager.PrimaryStrengthForTheCurrentEnemySquad_UsedInBattleCalculator, xpdropmanager, player);
			battlehistoryholder.DoSpecialAttack(SkillsWaitingToBeRendered[0]);
			SkillsWaitingToBeRendered.RemoveAt(0);
		}
		if (xpdropmanager != null)
		{
			xpdropmanager.UpdateXPDropManager(DeltaTime);
		}
		specialqueuemanager.UpdateSpecialQueueManager(DeltaTime);
		bool flag2 = attackrenderer.UpdateAttackRenderer(DeltaTime);
		if (SpecialAttackIsActive && !flag2)
		{
			flag2 = false;
			BattleIsActive = false;
			SpecialAttackIsActive = false;
		}
		if (!TutorialForcedItems.SpecialFlagForTutorial_LandBattle_BlockChains)
		{
			lerper_forExternalUI.UpdateLerpHandler(DeltaTime);
			if (!SpecialAttackIsActive && lerper_forExternalUI.TargetValue != 0f)
			{
				lerper_forExternalUI.SetLerp(SetStartingSize: false, 0f, 0f, 3f);
				lerper_forExternalUI.UpdateLerpHandler(DeltaTime);
			}
		}
		SpecialAttackLerperForAllUI = lerper_forExternalUI.Value;
		clashrenderer.UpdateClashRenderer(DeltaTime);
	}

	public void BattleComplete(LandBattleHistoryContainer_ForSpecials battlehistoryholder, PlayerArmyHolder playerarmyholder, int NumberOfCharactersAliveAtEnd, LB_HealthBars lbhealthbarmanager)
	{
		battlehistoryholder.BattleComplete_ResetUnitHealthFromSpecialAttack(playerarmyholder, NumberOfCharactersAliveAtEnd, lbhealthbarmanager);
	}

	public void DrawSpecialAttackManagerBehindCharacters(SpriteBatch pointspritebatch)
	{
		attackrenderer.DrawAttackRendrererBehindCharacters(pointspritebatch);
	}

	public void DrawSpecialAttackManager(SpriteBatch pointspritebatch)
	{
		if (!FlagSettings.BlockNewLandBattleModifierBubbles && !TutorialForcedItems.SpecialFlagForTutorial_LandBattle_BlockChains)
		{
			specialqueuemanager.DrawSpecialQueueManager(pointspritebatch, attackbuttonmanager.ScrollOnOffset + new Vector2(0f, SpecialAttackLerperForAllUI * 400f));
			attackbuttonmanager.DrawAttackButtonManager(pointspritebatch);
			if (xpdropmanager != null)
			{
				xpdropmanager.DrawXPDropManager(pointspritebatch);
			}
			attackrenderer.DrawAttackRendrere(pointspritebatch);
			clashrenderer.DrawClashRenderer(pointspritebatch);
		}
	}

	public List<HeroSkillAndLevelPair> GetQueuedAttacks(bool Consume)
	{
		return specialqueuemanager.GetQueuedAttacks(Consume);
	}
}
