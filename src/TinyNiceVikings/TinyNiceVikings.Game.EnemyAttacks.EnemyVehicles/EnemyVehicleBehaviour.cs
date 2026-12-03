using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal abstract class EnemyVehicleBehaviour
{
	public EnemyVehicle m_ParentReference;

	public int m_TargetIndex = -1;

	public abstract void InitializeBehavior(EnemyVehicle parent, ingame_BoatManager _BoatManager);

	public abstract void Update(float deltaTime, ingame_BoatManager _BoatManager, EnemyVehicle _ParentVehicle, RevisedCameraManager revisedcamera);

	public abstract bool IsAttacking();

	public abstract void BeforeBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition);

	public abstract void AfterBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition);

	public virtual void DamageReaction(float damageReceived, BehaviorList.BehaviorType myCurrentState)
	{
	}
}
