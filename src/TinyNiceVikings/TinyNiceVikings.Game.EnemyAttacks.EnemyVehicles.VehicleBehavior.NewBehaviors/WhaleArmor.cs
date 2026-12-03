using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors.Whale;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;

internal class WhaleArmor : EnemyVehicleEquipment
{
	private ENEMY_VEHICLE_BODY_TYPE m_VehicleBodyType;

	private Vector2 _Offset;

	private BehaviorList.BehaviorType currState;

	private int savedframe;

	public bool IsAtBase;

	public bool m_IsPeak;

	public WhaleArmor()
	{
		m_ParentReference = null;
		CanDie = true;
		_Offset = new Vector2(-15f, -15f);
	}

	public override void InitializeBehavior(EnemyVehicle _Parent, ingame_BoatManager _BoatManager)
	{
		m_ParentReference = _Parent;
		m_VehicleBodyType = ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_WHALE_ARMOR_START;
		m_ParentReference.ForceSTopAndResetToFrameZero();
		m_ParentReference.IsAnimating = true;
		ObjectData enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(m_VehicleBodyType);
		m_ParentReference.LoadVehicle(enemyVehicleData, _PlayOnlyOnce: true, WhaleData.WhaleArmorRectsStart.ToArray());
		m_ParentReference.DrawOrigin = new Vector2(m_ParentReference.DrawRect.Width / 2, m_ParentReference.DrawRect.Height);
		m_ParentReference.IsAnimating = false;
		m_ParentReference.DrawRect = Rectangle.Empty;
		m_ParentReference.WaterLineForVehicle = 0;
		m_ParentReference.m_TextureToDraw = AssetContainer.WhaleFrames2;
		m_ParentReference.FlipTargetable(Targetable: true);
		m_ParentReference.m_TargetAtOffset = new Vector2(0f, -200f);
		CanDie = true;
		m_ParentReference.fTargetRed = (m_ParentReference.fRed = 1f);
		m_ParentReference.fTargetGreen = (m_ParentReference.fGreen = 1f);
		m_ParentReference.fTargetBlue = (m_ParentReference.fBlue = 1f);
	}

	public override void Update(float deltaTime, ingame_BoatManager _BoatManager, EnemyVehicle _ParentVehicle, RevisedCameraManager revisedcamera)
	{
		m_ParentReference.UpdateAnimation(deltaTime);
		m_ParentReference.UpdateColours(deltaTime);
		if (m_StateMachine != null)
		{
			m_StateMachine.Update(deltaTime, _BoatManager);
		}
		if (m_ParentReference.AttatchedTo != null)
		{
			if ((savedframe != m_ParentReference.AttatchedTo.Frame || currState != m_ParentReference.AttatchedTo.CurrentState) && m_ParentReference.UseAttatchedFrames)
			{
				m_ParentReference.Frame = m_ParentReference.AttatchedTo.Frame;
				Vector2 DrawOrigin = Vector2.Zero;
				m_ParentReference.DrawRect = EnemyVehicleDrawRectData.GatherCosmeticDrawRect(m_ParentReference.AttatchedTo.m_EnemyVehicleType, 1, m_ParentReference.Frame, m_ParentReference.AttatchedTo.CurrentState, ref DrawOrigin);
				m_ParentReference.DrawOrigin = DrawOrigin;
				currState = m_ParentReference.AttatchedTo.CurrentState;
				savedframe = m_ParentReference.AttatchedTo.Frame;
			}
			m_ParentReference.vLocation = m_ParentReference.AttatchedTo.vLocation + _Offset;
			m_ParentReference.m_Offset = m_ParentReference.AttatchedTo.m_Offset;
		}
	}

	public override void DamageReaction(float damageReceived, BehaviorList.BehaviorType myCurrentState)
	{
		if (m_ParentReference.m_Health <= 0f && CanDie)
		{
			CanDie = false;
			SetDying(ENEMY_VEHICLE_BODY_TYPE.NONE, 0.5f, useLauncher: true);
			m_DeathBehaviorComponent.Initialize(m_ParentReference, 0.5f);
			m_ParentReference.AttatchedTo = null;
			m_ParentReference.fTargetRed = 0.5f;
			m_ParentReference.fTargetBlue = 0.5f;
			m_ParentReference.fTargetGreen = 0.5f;
		}
	}

	public override void AfterBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
	}

	public override void BeforeBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
	}
}
