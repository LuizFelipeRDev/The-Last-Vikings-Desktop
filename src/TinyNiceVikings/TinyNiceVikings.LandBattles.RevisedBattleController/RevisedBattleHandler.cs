using System.Collections.Generic;
using PixelCharacter;
using TinyNiceVikings.Audio;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.ArmyBoatAndBattle;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.Game.GameBoat.BoatArmy.Behavior;
using TinyNiceVikings.LandBattles.ArmyAndHud;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.LandBattles.SpecialAttack;
using TinyNiceVikings.LandBattles.VsHUD;

namespace TinyNiceVikings.LandBattles.RevisedBattleController;

internal class RevisedBattleHandler
{
	private float PlayerArmyKillTimer;

	private float EnemyArmyKillTimer;

	private int EnemyUnitsRemaining;

	private int PlayerUnitsRemaining;

	private float KillPlayerArmyTimeMult;

	private float KillEnemyArmyTimeMult;

	public int EnemiesKilledCounter;

	public int PlayersKilledCounter;

	private float PlayerArmyMissShotTimer;

	private float PlayerArmymissShotMultiplier;

	private float EnemyArmyMissShotTimer;

	private float EnemyArmyMissHotMultipler;

	private bool PlayerArmyWillDie;

	private bool EnemyArmyWillDie;

	private int DeadEnemies_ListCounter;

	private int DeadPlayers_ListCounter;

	public bool PlayerArmyIsDead;

	public bool EnemyArmyIsDead;

	public int EntireEnemyArmySize;

	internal static bool BattleIsDone;

	private int totalPlayerUnitsSetToDie;

	private int TotalPlayerArmySizeAtStart;

	public void SetUpBattle(int _PlayerUnitsRemaining, int _EnemyUnitsRemaining, int NumberOfUnitsInPlayerARmy, int NumberOfUnitsInEnemyArmy)
	{
		PlayerArmyIsDead = false;
		EnemyArmyIsDead = false;
		float approximateBattleLength = 3f;
		EnemyUnitsRemaining = _EnemyUnitsRemaining;
		PlayerUnitsRemaining = _PlayerUnitsRemaining;
		TotalPlayerArmySizeAtStart = NumberOfUnitsInPlayerARmy;
		EnemyArmyWillDie = _EnemyUnitsRemaining == 0;
		PlayerArmyWillDie = _PlayerUnitsRemaining == 0;
		if (PlayerArmyWillDie && EnemyArmyWillDie)
		{
			EnemyUnitsRemaining = 1;
		}
		EnemiesKilledCounter = NumberOfUnitsInEnemyArmy - _EnemyUnitsRemaining;
		PlayersKilledCounter = NumberOfUnitsInPlayerARmy - PlayerUnitsRemaining;
		int num = 0;
		if (EnemyArmyWillDie)
		{
			num = 1;
		}
		KillPlayerArmyTimeMult = SetShotRate(NumberOfUnitsInPlayerARmy - PlayerUnitsRemaining + num, approximateBattleLength);
		num = 0;
		if (PlayerArmyWillDie)
		{
			num = 1;
		}
		KillEnemyArmyTimeMult = SetShotRate(NumberOfUnitsInEnemyArmy - _EnemyUnitsRemaining + num, approximateBattleLength);
		PlayerArmymissShotMultiplier = SetShotRate(NumberOfUnitsInPlayerARmy, approximateBattleLength);
		if (PlayerArmymissShotMultiplier <= 0f)
		{
			PlayerArmymissShotMultiplier = 0.4f;
		}
		EnemyArmyMissHotMultipler = SetShotRate(NumberOfUnitsInEnemyArmy, approximateBattleLength);
		SetPlayerMissTimer();
		SetEnemyMissTimer();
		SetPlayerTimer();
		SetPlayerTimer();
		DeadEnemies_ListCounter = EnemiesKilledCounter;
		DeadPlayers_ListCounter = PlayersKilledCounter;
		EntireEnemyArmySize = NumberOfUnitsInEnemyArmy;
		BattleIsDone = false;
	}

	private float SetShotRate(int UnitsInArmy_OrNumberToBeKilled, float ApproximateBattleLength)
	{
		if (UnitsInArmy_OrNumberToBeKilled == 0)
		{
			return -1f;
		}
		return ApproximateBattleLength / (float)UnitsInArmy_OrNumberToBeKilled * 0.01f;
	}

	public bool UpdateBattle(AttackingGroupController playerAttackingGroupController, AttackingGroupController enemyAttackingGroupController, float DeltaTime, out List<Character> deadEnemies, out List<Character> deadPlayers, out int enemiesSetToDie, out int playerarmyunitssettodie, bool BlockAllFiring, List<FallFromBoatController> fallfromboatcontrollers)
	{
		if (BlockAllFiring)
		{
			DeltaTime = 0f;
		}
		bool result = false;
		int num = 0;
		int num2 = 0;
		if (EnemiesKilledCounter > 0)
		{
			EnemyArmyKillTimer -= DeltaTime;
			if (EnemyArmyKillTimer < 0f && (!PlayerArmyWillDie || enemyAttackingGroupController.aliveCharacters.Count != 1))
			{
				if (PlayerArmyWillDie && playerAttackingGroupController.aliveCharacters.Count == 0)
				{
					EnemiesKilledCounter = 0;
					DeadEnemies_ListCounter = 0;
					result = true;
				}
				else if (EntireEnemyArmySize <= 0)
				{
					EnemiesKilledCounter = 0;
					result = true;
				}
				else
				{
					EnemiesKilledCounter--;
					SetEnemyTimer();
					num = 1;
					EntireEnemyArmySize--;
				}
			}
		}
		if (PlayersKilledCounter > 0)
		{
			PlayerArmyKillTimer -= DeltaTime;
			if (PlayerArmyKillTimer < 0f && (!EnemyArmyWillDie || playerAttackingGroupController.aliveCharacters.Count != 1))
			{
				if (EnemyArmyWillDie && enemyAttackingGroupController.aliveCharacters.Count == 0)
				{
					PlayersKilledCounter = 0;
				}
				else
				{
					PlayersKilledCounter--;
					num2 = 1;
					SetPlayerTimer();
				}
			}
		}
		int fireThisManyShotsToMiss = 0;
		int fireThisManyShotsToMiss2 = 0;
		if (EnemiesKilledCounter != 0 || PlayersKilledCounter != 0)
		{
			PlayerArmyMissShotTimer -= DeltaTime;
			if (PlayerArmyMissShotTimer < 0f)
			{
				if (enemyAttackingGroupController.GetNumberOfCharactersAlive() > 0 && playerAttackingGroupController.aliveCharacters.Count > 0)
				{
					fireThisManyShotsToMiss = 1;
				}
				SetPlayerMissTimer();
			}
			EnemyArmyMissShotTimer -= DeltaTime;
			if (EnemyArmyMissShotTimer < 0f)
			{
				if (playerAttackingGroupController.GetNumberOfCharactersAlive() > 0 && enemyAttackingGroupController.GetNumberOfCharactersAlive() > 0)
				{
					fireThisManyShotsToMiss2 = 1;
				}
				SetEnemyMissTimer();
			}
		}
		int num3 = 0;
		if (SpecialAttackManager.SpecialAttackJustFinished && LandBattleHistoryContainer_ForSpecials.KillThisManyEnemiesNow.Count > 0)
		{
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_ShorttNoise, 0.8f, (float)Game1.Rnd.Next(0, 5) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Generic_PlayProjectileHitEnemy1, 0.8f, (float)Game1.Rnd.Next(0, 5) * 0.01f);
			int num4 = 0;
			SpecialAttackManager.SpecialAttackJustFinished = false;
			for (int i = 0; i < LandBattleHistoryContainer_ForSpecials.KillThisManyEnemiesNow.Count; i++)
			{
				num4 += LandBattleHistoryContainer_ForSpecials.KillThisManyEnemiesNow[i];
			}
			num3 = num4;
			enemyAttackingGroupController.FlashAllRed();
			if (num3 > EntireEnemyArmySize)
			{
			}
			if (num3 > 0)
			{
				EntireEnemyArmySize -= num3;
				if (EntireEnemyArmySize < 0)
				{
					EntireEnemyArmySize = 0;
				}
			}
			LandBattleHistoryContainer_ForSpecials.KillThisManyEnemiesNow = new List<int>();
			if (LandBattleLocationManager.PlayerLostGame && EntireEnemyArmySize <= 0)
			{
				LandBattleLocationManager.PlayerLostGame = false;
				landbattlevsHudManager.WasVictory = true;
				PlayersKilledCounter += num2;
				num2 = 0;
				int num5 = CheckNumberOfAliveUnits(playerAttackingGroupController);
				EnemyArmyWillDie = true;
				PlayerArmyWillDie = false;
				RaidCharacterManager.ArmyUnitsAlive = num5;
				PlayerUnitsRemaining = RaidCharacterManager.ArmyUnitsAlive;
				if (PlayerUnitsRemaining > 0 && EntireEnemyArmySize <= 0)
				{
					if (EntireEnemyArmySize <= 0)
					{
					}
					PlayerArmyWillDie = false;
					EnemyArmyWillDie = true;
					PlayersKilledCounter = 0;
					EnemiesKilledCounter = 0;
					result = true;
					DeadPlayers_ListCounter = 0;
				}
				else if (num5 > 0 && EntireEnemyArmySize > 0)
				{
				}
			}
		}
		if ((num2 > 0 || num > 0) && (enemyAttackingGroupController.aliveCharacters.Count == 0 || playerAttackingGroupController.aliveCharacters.Count == 0))
		{
			if (num2 > 0)
			{
				num2 = 0;
			}
			if (num > 0)
			{
				num = 0;
			}
		}
		playerAttackingGroupController.UpdateAttackingGroupController_ForRevisedBattleSystem(DeltaTime, out deadEnemies, num, fireThisManyShotsToMiss, fallfromboatcontrollers, num3);
		int num6 = 0;
		if ((DeadEnemies_ListCounter == 0 && DeadPlayers_ListCounter == 0) || EnemyArmyIsDead || PlayerArmyIsDead)
		{
			int num7 = CheckNumberOfAliveUnits(playerAttackingGroupController);
			if (LandBattleLocationManager.PlayerLostGame && num7 > 0 && DeadPlayers_ListCounter > 0)
			{
				DeadPlayers_ListCounter--;
				num6 = 1;
			}
		}
		enemyAttackingGroupController.UpdateAttackingGroupController_ForRevisedBattleSystem(DeltaTime, out deadPlayers, num2 + num6, fireThisManyShotsToMiss2, fallfromboatcontrollers, 0);
		if (num6 > 0 && deadPlayers.Count == 0 && playerAttackingGroupController.aliveCharacters.Count > 0)
		{
			deadPlayers.Add(playerAttackingGroupController.aliveCharacters[0]);
		}
		if (deadEnemies.Count > 0 && DeadEnemies_ListCounter > 0)
		{
			DeadEnemies_ListCounter -= deadEnemies.Count;
		}
		if (deadPlayers.Count > 0)
		{
			DeadPlayers_ListCounter -= deadPlayers.Count;
		}
		if (deadEnemies.Count > 0)
		{
		}
		if (deadPlayers.Count > 0)
		{
		}
		if (PlayerArmyWillDie && DeadPlayers_ListCounter == 0 && CheckNumberOfAliveUnits(playerAttackingGroupController) == 0 && !PlayerArmyIsDead)
		{
			PlayerArmyIsDead = true;
		}
		if (!EnemyArmyIsDead && DeadEnemies_ListCounter <= 0 && CheckNumberOfAliveUnits(enemyAttackingGroupController) == 0)
		{
			EnemyArmyIsDead = true;
		}
		if (EnemyArmyWillDie && DeadEnemies_ListCounter <= 0)
		{
			EnemyArmyIsDead = true;
		}
		if ((DeadEnemies_ListCounter == 0 && DeadPlayers_ListCounter == 0) || EnemyArmyIsDead || PlayerArmyIsDead)
		{
			result = true;
			BattleIsDone = true;
		}
		enemiesSetToDie = num;
		totalPlayerUnitsSetToDie += num2;
		playerarmyunitssettodie = num2;
		if (SpecialAttackManager.SpecialAttackIsActive)
		{
			result = false;
		}
		return result;
	}

	private float SetTimer(float Multipler)
	{
		int num = Game1.Rnd.Next(40, 150);
		return (float)num * Multipler;
	}

	private void SetPlayerMissTimer()
	{
		PlayerArmyMissShotTimer = SetTimer(PlayerArmymissShotMultiplier);
	}

	private void SetEnemyMissTimer()
	{
		EnemyArmyMissShotTimer = SetTimer(EnemyArmyMissHotMultipler);
	}

	private void SetPlayerTimer()
	{
		PlayerArmyKillTimer = SetTimer(KillPlayerArmyTimeMult);
	}

	private void SetEnemyTimer()
	{
		EnemyArmyKillTimer = SetTimer(KillEnemyArmyTimeMult);
	}

	private int CheckNumberOfAliveUnits(AttackingGroupController playerAttackingGroupController)
	{
		return playerAttackingGroupController.GetNumberOfCharactersAlive();
	}
}
