namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class AwaitAnimation_BehaviorComponent
{
	private enum AWAIT_ANIMATION_STATE
	{
		ANIMATING,
		FINISHED_ANIMATING
	}

	private EnemyVehicle m_ParentReference;

	private int m_CurrentState;

	public bool FinishedBehavior => m_ParentReference.AnimationFinished;

	public void Initialize(EnemyVehicle parent, ObjectData animationData)
	{
		m_ParentReference = parent;
		m_CurrentState = 0;
		m_ParentReference.LoadVehicle(animationData, _PlayOnlyOnce: true);
	}

	public void UpdateAwaitAnimationBehavior(float deltaTime)
	{
	}
}
