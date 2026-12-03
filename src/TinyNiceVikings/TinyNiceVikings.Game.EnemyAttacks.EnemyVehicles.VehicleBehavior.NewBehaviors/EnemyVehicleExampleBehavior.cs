using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;

internal class EnemyVehicleExampleBehavior : EnemyVehicleBehaviorBase
{
	private ObjectData exampleBodyFlyData;

	private float interval = 1f;

	private float firingTimeElapsed = 0f;

	private bool firedThisFrame = false;

	private bool isDying = false;

	public override void InitializeBehavior(EnemyVehicle _parent, ingame_BoatManager _boatManager)
	{
		m_ParentReference = _parent;
		m_ParentReference.IsAnimating = true;
		exampleBodyFlyData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_EXAMPLE_FLY);
		_parent.m_TextureToDraw = exampleBodyFlyData.m_TextureReference;
		m_ParentReference.LoadVehicle(exampleBodyFlyData, _PlayOnlyOnce: false);
		m_ParentReference.fAlpha = (m_ParentReference.fTargetAlpha = 1f);
		m_ParentReference.vLocation.X = 30f;
		m_ParentReference.vLocation.Y = -400f;
		m_ParentReference.FlipTargetable(Targetable: true);
		Vector2 occupiedSeatLocation = _boatManager.GetOccupiedSeatLocation(0);
		m_ParentReference.ClearFireDisplacement();
		m_ParentReference.AddFireDisplacement(occupiedSeatLocation);
	}

	public override void Update(float _deltaTime, ingame_BoatManager _boatManager, EnemyVehicle _parentVehicle, RevisedCameraManager _revisedCameraManager)
	{
		firingTimeElapsed += _deltaTime;
		if (firingTimeElapsed > interval)
		{
			firedThisFrame = true;
			firingTimeElapsed = 0f;
			_parentVehicle.m_TextureToDraw = exampleBodyFlyData.m_TextureReference;
			m_ParentReference.ClearFireDisplacement();
			m_ParentReference.AddFireDisplacement(Vector2.Zero);
			SetHasAttacked(_HasAttacked: true);
			HandleAttacks(EnemyProjectileType.Enemy_BlackAxe);
		}
	}

	public override bool IsAttacking()
	{
		if (firedThisFrame)
		{
			firedThisFrame = false;
			return true;
		}
		return false;
	}

	public override void BeforeBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
	}

	public override void AfterBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
	}

	public override void DamageReaction(float damageReceived, BehaviorList.BehaviorType myCurrentState)
	{
		m_ParentReference.m_Health -= damageReceived;
		if (m_ParentReference.m_Health <= 0f)
		{
			ObjectData enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_EXAMPLE_DEATH);
			m_ParentReference.m_TextureToDraw = enemyVehicleData.m_TextureReference;
			m_ParentReference.LoadVehicle(enemyVehicleData, _PlayOnlyOnce: true);
			m_ParentReference.fTargetAlpha = 0f;
			m_ParentReference.FlipTargetable(Targetable: false);
			isDying = true;
		}
	}
}
