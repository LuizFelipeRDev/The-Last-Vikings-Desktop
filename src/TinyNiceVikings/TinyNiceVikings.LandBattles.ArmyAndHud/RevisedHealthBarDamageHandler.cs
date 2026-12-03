namespace TinyNiceVikings.LandBattles.ArmyAndHud;

internal class RevisedHealthBarDamageHandler
{
	private float PlayerPercentAtStartOfBatte;

	private float EnemyPecentAtStartOfBattle;

	private float percentperenemyKilled;

	private float percentperplayerkilled;

	public RevisedHealthBarDamageHandler(float PlayerPercentPersistant_GoesDownAfterBattle, float PlyerPercentPersistantGoesDOwnOnBattleStart, float EnemyHealthRemainingOnBattleEnd, LBhealthbar playerHealthBar, LBhealthbar EnemyHealthBar, int totalplayerunitsatbattlestaart, int totalenemyunitsatbattlestart)
	{
		PlayerPercentAtStartOfBatte = PlayerPercentPersistant_GoesDownAfterBattle;
		EnemyPecentAtStartOfBattle = 1f;
		playerHealthBar.SetValue_ForRevisedBattl(PlayerPercentPersistant_GoesDownAfterBattle);
		EnemyHealthBar.SetValue_ForRevisedBattl(1f);
		percentperplayerkilled = 1f / (float)totalplayerunitsatbattlestaart;
		percentperenemyKilled = 1f / (float)totalenemyunitsatbattlestart;
	}

	public void ResetAfterBattle(float PlayerPercentPersistant_GoesDownAfterBattle)
	{
		PlayerPercentAtStartOfBatte = PlayerPercentPersistant_GoesDownAfterBattle;
	}

	public void DoDamage(int EnemiesKilled, int PlayersKilled, LBhealthbar playerHealthBar, LBhealthbar EnemyHealthBar, bool PlayerArmyIsDead, bool EnemyArmyIsDead)
	{
		if (PlayersKilled > 0)
		{
			PlayerPercentAtStartOfBatte -= percentperplayerkilled * (float)PlayersKilled;
			if (PlayerArmyIsDead)
			{
				PlayerPercentAtStartOfBatte = 0f;
			}
			playerHealthBar.SetValue_ForRevisedBattl(PlayerPercentAtStartOfBatte);
		}
		if (EnemiesKilled > 0)
		{
			EnemyPecentAtStartOfBattle -= percentperenemyKilled * (float)EnemiesKilled;
			if (EnemyArmyIsDead)
			{
				EnemyPecentAtStartOfBattle = 0f;
			}
			EnemyHealthBar.SetValue_ForRevisedBattl(EnemyPecentAtStartOfBattle);
		}
	}
}
