namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class Death_BehaviorComponent
{
	private enum DEATH_STATE
	{
		DYING,
		DEAD
	}

	private EnemyVehicle m_ParentReference;

	private int m_CurrentState;

	private bool m_IsAbsolutelyDead;

	public bool FinishedBehavior => m_IsAbsolutelyDead;

	public void Initialize(EnemyVehicle parent, float _FadeOutTime)
	{
		m_IsAbsolutelyDead = false;
		m_ParentReference = parent;
		m_CurrentState = 0;
		Initiate_Death(_FadeOutTime);
	}

	public void Initiate_Death(float fadeOutTime)
	{
	}

	public void UpdateDeathBehavior(float deltaTime)
	{
		if (m_CurrentState == 0)
		{
			if (m_ParentReference.AnimationFinished)
			{
				m_CurrentState = 1;
			}
		}
		else if (m_CurrentState == 1)
		{
			m_IsAbsolutelyDead = true;
		}
	}
}
