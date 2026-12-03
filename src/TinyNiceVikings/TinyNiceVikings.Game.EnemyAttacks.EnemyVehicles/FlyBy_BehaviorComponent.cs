using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class FlyBy_BehaviorComponent
{
	private enum FLY_BY_STATE
	{
		APPEAR,
		FINISHED
	}

	private EnemyVehicle m_ParentReference;

	private int m_CurrentState;

	private bool m_FinishedFlying;

	public bool FinishedBehavior => m_FinishedFlying;

	public void Initialize(EnemyVehicle parent)
	{
		m_FinishedFlying = false;
		m_ParentReference = parent;
		m_CurrentState = 0;
		Initiate_Appear();
		m_ParentReference.m_PreDraw = true;
		m_ParentReference.FlipTargetable(Targetable: false);
		m_ParentReference.scale = 3f;
	}

	public void Initiate_Appear()
	{
	}

	public void UpdateFlyByBehavior(float deltaTime)
	{
		if (m_CurrentState == 0)
		{
			if (m_ParentReference.vLocation.X > (float)m_ParentReference.DrawRect.Width * SceneData.PixelScale + Sengine.ReferenceScreenRes.X * 1.5f)
			{
				m_ParentReference.m_PreDraw = false;
				m_FinishedFlying = true;
			}
		}
		else if (m_CurrentState == 1)
		{
			m_FinishedFlying = true;
		}
	}
}
