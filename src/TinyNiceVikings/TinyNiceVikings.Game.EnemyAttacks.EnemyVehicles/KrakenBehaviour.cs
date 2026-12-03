using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Objects;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class KrakenBehaviour : EnemyVehicleBehaviour
{
	private enum KRAKEN_STATE
	{
		IDLE,
		WARNING,
		HIDING_IN_OCEAN,
		OUT_OF_OCEAN_ATTACK,
		DYING,
		DEAD
	}

	private int m_CurrentState = 0;

	private bool m_HasAttacked = false;

	private const int m_CarpetBombTimes = 2;

	private bool m_Dying = false;

	private new EnemyVehicle m_ParentReference;

	private DualSinOscillator m_DualSinOscillator;

	private Death_BehaviorComponent m_DeathBehaviorComponent;

	public KrakenBehaviour()
	{
		m_DeathBehaviorComponent = new Death_BehaviorComponent();
		m_DualSinOscillator = new DualSinOscillator((float)Game1.Rnd.Next(20, 50) * 0.01f, (float)Game1.Rnd.Next(20, 50) * 0.01f, SceneData.PixelScale * 3f, SceneData.PixelScale * 3f);
		m_ParentReference = null;
	}

	public void SetDying()
	{
		m_CurrentState = 4;
		m_DeathBehaviorComponent.Initialize(m_ParentReference, 0.5f);
	}

	public override void InitializeBehavior(EnemyVehicle parent, ingame_BoatManager _BoatManager)
	{
		m_TargetIndex = -1;
		m_Dying = false;
		m_ParentReference = parent;
		m_HasAttacked = false;
	}

	public override void Update(float deltaTime, ingame_BoatManager _BoatManager, EnemyVehicle _ParentVehicle, RevisedCameraManager revisedcamera)
	{
		m_DualSinOscillator.UpdateDualSinOscillator(deltaTime);
		m_ParentReference.m_Offset = m_DualSinOscillator.CurrentOffset;
		if (m_CurrentState == 4)
		{
			if (!m_DeathBehaviorComponent.FinishedBehavior)
			{
				m_DeathBehaviorComponent.UpdateDeathBehavior(deltaTime);
			}
		}
		else if (m_CurrentState != 5)
		{
		}
	}

	public override void AfterBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
	}

	public override void BeforeBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
	}

	public override bool IsAttacking()
	{
		if (m_HasAttacked)
		{
			m_HasAttacked = false;
			return true;
		}
		return false;
	}
}
