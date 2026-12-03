using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.GameBoat.BoatArmy.Behavior;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;

internal class EnemyVehicleEquipment : EnemyVehicleBehaviorBase
{
	private new EnemyVehicleStateMachine m_StateMachine;

	private new EnemyVehicleBehaviorBase m_Base;

	public bool CanDie;

	public FallFromBoatController FallBoat;

	public EnemyVehicleEquipment()
	{
		m_ParentReference = null;
		CanDie = true;
	}

	public override void InitializeBehavior(EnemyVehicle _Parent, ingame_BoatManager _BoatManager)
	{
		m_ParentReference = _Parent;
		m_ParentReference.WaterLineForVehicle = 0;
		m_ParentReference.UseAttatchedFrames = false;
		m_ParentReference.m_TextureToDraw = AssetContainer.WhaleFrames2;
	}

	public override void Update(float deltaTime, ingame_BoatManager _BoatManager, EnemyVehicle _ParentVehicle, RevisedCameraManager revisedcamera)
	{
		m_ParentReference.UpdateAnimation(deltaTime);
		m_ParentReference.UpdateColours(deltaTime);
		if (m_StateMachine != null)
		{
			m_StateMachine.Update(deltaTime, _BoatManager);
		}
	}

	public override void AfterBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
	}

	public override void BeforeBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
	}
}
