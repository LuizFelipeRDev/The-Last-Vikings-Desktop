using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors.Whale;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.VehicleStates.ActionList;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;

internal class EnemyVehicleWhaleBehaviour : EnemyVehicleBehaviorBase
{
	private new DualSinOscillator m_DualSinOscillator;

	private new EnemyVehicleStateMachine m_StateMachine;

	private Vector2 m_Displacement = new Vector2(200f, -75f);

	private List<Rectangle> m_AttackAnimation;

	private List<Rectangle> m_AttackAnimationFinish;

	private new EnemyVehicleBehaviorBase m_Base;

	private WhaleData m_WhaleDate;

	private SwimUpToLocation m_SwimUp;

	private RiseFromSeaWithSlicing m_RiseWithSlice;

	private MeleePrepAndFinish m_MeleeStart;

	private MoveToLocation m_MeleeActual;

	private MeleePrepAndFinish m_MeleeFinish;

	private SinkIntoSeaWithSlicing m_SinkWithSlice;

	private RiseFromSeaWithSlicing m_RiseWithSliceAfterDeath;

	private MoveToLocation m_SwimAwayAfterDeath;

	private static WhaleData m_WhaleData;

	private EnemyVehicleCosmeticPiece WhaleMouthCosmetic;

	private EnemyVehicleCosmeticPiece WhaleArmorCosmetic;

	private EnemyVehicleCosmeticPiece WhaleHarnessCosmetic;

	private float BehaviorStartDelayTimer;

	private float TimerUntilNextLargeKnockBack;

	private float TimerUntilNextSmallKnockBack;

	private float TimeTillNextThresholdGrab;

	private bool CanDoLargeKnockBack;

	private bool SubHealthIsActive;

	private bool IsCompeltelyDead;

	private bool CanDie;

	private bool HasZoomedOut;

	private Vector2 ThresholdPosition;

	private bool IsKnockedBack;

	public bool CanReturnToNormalSpeed = false;

	private float KnockbackTimer;

	public EnemyVehicleWhaleBehaviour()
	{
		m_Base = this;
		SetHasAttacked(_HasAttacked: false);
		m_ParentReference = null;
		m_DualSinOscillator = new DualSinOscillator((float)Game1.Rnd.Next(20, 50) * 0.01f, (float)Game1.Rnd.Next(20, 50) * 0.01f, SceneData.PixelScale * 1f, SceneData.PixelScale * 1f);
		if (m_WhaleDate == null)
		{
			m_WhaleDate = new WhaleData();
		}
		if (!EnemyVehicleWhaleTargetLocData.HasSetUp)
		{
			EnemyVehicleWhaleTargetLocData.SetUpTargetPos();
		}
		BehaviorStartDelayTimer = 2f;
		HasZoomedOut = false;
		m_WhaleData = new WhaleData();
	}

	public override void InitializeBehavior(EnemyVehicle _Parent, ingame_BoatManager _BoatManager)
	{
		m_ParentReference = _Parent;
		m_SwimUp = new SwimUpToLocation(Vector2.Zero, Vector2.Zero, _BoatManager, 1, m_Base, 0f, _UseDelay: false);
		m_RiseWithSlice = new RiseFromSeaWithSlicing(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_WHALE, 174, m_Base, UseDelay: true, 2f);
		m_RiseWithSlice.UseLerpForRise(0.5f, 0.1f, 1f);
		m_MeleeStart = new MeleePrepAndFinish(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_WHALE_ATTACK, m_Base, Vector2.Zero, BehaviorList.BehaviorType.MeleeStartUp, WhaleData.m_AttackAnimation.ToArray());
		m_MeleeActual = new MoveToLocation(m_Base, new Vector2(-50f, 0f), Vector2.Zero, UseDelay: false);
		m_MeleeFinish = new MeleePrepAndFinish(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_WHALE_ATTACK_FINISH, m_Base, new Vector2(155f, 174f), BehaviorList.BehaviorType.MeleeFinish, WhaleData.m_AttackAnimationFinish.ToArray(), AnimationWillAttack: true, 2, UseDelay: true, 2f);
		m_SinkWithSlice = new SinkIntoSeaWithSlicing(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_WHALE, 0, m_Base, UseDelay: true, Vector2.Zero, new Rectangle(0, 0, 240, 174), 2f, _UseHeightCancel: true);
		m_SinkWithSlice.UseLerpForRise(0.05f, 0.5f, 2f);
		m_RiseWithSliceAfterDeath = new RiseFromSeaWithSlicing(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_WHALE, 174, m_Base, UseDelay: false);
		m_RiseWithSliceAfterDeath.UseLerpForRise(0.5f, 0.1f, 1f);
		m_SwimAwayAfterDeath = new MoveToLocation(m_Base, new Vector2(500f, 0f), new Vector2(3000f, 0f), UseDelay: false);
		m_ParentReference.WaterLineForVehicle = 0;
		WhaleMouthCosmetic = new EnemyVehicleCosmeticPiece(ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_WHALE, Vector3.Zero, 0, DrawsAtBase: false, IsPeak: false);
		WhaleArmorCosmetic = new EnemyVehicleCosmeticPiece(ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_WHALE, Vector3.Zero, 1, DrawsAtBase: false, IsPeak: true);
		WhaleHarnessCosmetic = new EnemyVehicleCosmeticPiece(ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_WHALE, Vector3.Zero, 2, DrawsAtBase: true, IsPeak: false);
		if (m_ParentReference.m_vehicleCosmetics == null)
		{
			m_ParentReference.m_vehicleCosmetics = new List<EnemyVehicleCosmeticPiece>();
		}
		m_ParentReference.m_vehicleCosmetics.Add(WhaleMouthCosmetic);
		m_ParentReference.m_vehicleCosmetics.Add(WhaleHarnessCosmetic);
		m_ParentReference.CurrentState = BehaviorList.BehaviorType.UnderSea;
		CanDoLargeKnockBack = false;
		IsCompeltelyDead = false;
		m_ParentReference.m_Health = 100f;
		m_ParentReference.SetHelth(ref m_ParentReference.m_Health);
		m_ParentReference.m_SubHealthSave = 10f;
		TimeTillNextThresholdGrab = 5f;
		m_ParentReference.HighestObject = true;
		CanDie = true;
		m_ParentReference.m_TextureToDraw = AssetContainer.WhaleFrames;
	}

	public override void Update(float deltaTime, ingame_BoatManager _BoatManager, EnemyVehicle _ParentVehicle, RevisedCameraManager revisedcamera)
	{
		if (!HasZoomedOut)
		{
			revisedcamera.ZoomOutForBoss();
			HasZoomedOut = true;
		}
		WhaleMouthCosmetic.UpdateColours(deltaTime);
		WhaleArmorCosmetic.UpdateColours(deltaTime);
		WhaleHarnessCosmetic.UpdateColours(deltaTime);
		if (BehaviorStartDelayTimer > 0f)
		{
			BehaviorStartDelayTimer -= 1f * deltaTime;
		}
		else if (m_StateMachine == null)
		{
			m_StateMachine = new EnemyVehicleStateMachine(m_SwimUp, m_ParentReference, _BoatManager);
		}
		m_ParentReference.UpdateAnimation(deltaTime);
		m_ParentReference.UpdateColours(deltaTime);
		m_DualSinOscillator.UpdateDualSinOscillator(deltaTime);
		WhaleMouthCosmetic.vLocation = m_ParentReference.vLocation;
		WhaleArmorCosmetic.vLocation = m_ParentReference.vLocation;
		WhaleHarnessCosmetic.vLocation = m_ParentReference.vLocation;
		m_ParentReference.m_Offset = m_DualSinOscillator.CurrentOffset * m_ParentReference.scale / 3f;
		m_ParentReference.m_TargetAtOffset = EnemyVehicleWhaleTargetLocData.WhaleTargetPosition(m_ParentReference.Frame, m_ParentReference.CurrentState);
		if (m_StateMachine != null)
		{
			m_StateMachine.Update(deltaTime, _BoatManager);
		}
		if (m_SwimUp.m_SwimUp != null)
		{
			m_SwimUp.m_SwimUp.UpdateSwimUpBehavior(deltaTime);
		}
		if (m_SwimUp.m_Finished)
		{
			m_ParentReference.CurrentState = BehaviorList.BehaviorType.RiseFromSeaWithSlicing;
			m_StateMachine.ChangeState(m_RiseWithSlice, _BoatManager);
			m_SwimUp.m_Finished = false;
			m_ParentReference.FlipTargetable(Targetable: true);
			for (int i = 0; i < m_ParentReference.m_vehicleRiders.Count; i++)
			{
				m_ParentReference.m_vehicleRiders[i].FlipTargetable(Targetable: true);
			}
			m_ParentReference.IsRising = true;
		}
		if (m_RiseWithSlice.m_Finished)
		{
			m_ParentReference.CurrentState = BehaviorList.BehaviorType.MeleeStartUp;
			m_StateMachine.ChangeState(m_MeleeStart, _BoatManager);
			m_RiseWithSlice.m_Finished = false;
			m_ParentReference.IsRising = false;
		}
		if (m_MeleeStart.m_Finished)
		{
			m_ParentReference.CurrentState = BehaviorList.BehaviorType.MoveToLocation;
			m_StateMachine.ChangeState(m_MeleeActual, _BoatManager);
			m_MeleeStart.m_Finished = false;
			m_ParentReference.FlipTargetable(Targetable: true);
			m_ParentReference.m_SubHealth = m_ParentReference.m_SubHealthSave;
			SubHealthIsActive = true;
		}
		if (m_MeleeActual.m_Finished)
		{
			m_ParentReference.CurrentState = BehaviorList.BehaviorType.MeleeFinish;
			m_StateMachine.ChangeState(m_MeleeFinish, _BoatManager);
			m_MeleeActual.m_Finished = false;
			m_ParentReference.FlipTargetable(Targetable: false);
			SubHealthIsActive = false;
		}
		if (m_MeleeFinish.m_Finished)
		{
			m_ParentReference.CurrentState = BehaviorList.BehaviorType.SinkIntoSeaWithSlicing;
			m_ParentReference.vLocation.Y = 0f;
			m_StateMachine.ChangeState(m_SinkWithSlice, _BoatManager);
			m_ParentReference.FlipTargetable(Targetable: false);
			m_MeleeFinish.m_Finished = false;
		}
		if (m_SinkWithSlice.m_Finished)
		{
			for (int j = 0; j < m_ParentReference.m_vehicleCosmetics.Count; j++)
			{
				m_ParentReference.m_vehicleCosmetics[j].DrawRect = Rectangle.Empty;
			}
			m_ParentReference.CurrentState = BehaviorList.BehaviorType.UnderSea;
			if (!IsCompeltelyDead)
			{
				m_StateMachine.ChangeState(m_SwimUp, _BoatManager);
			}
			else
			{
				m_ParentReference.CurrentState = BehaviorList.BehaviorType.RiseFromSeaWithSlicing;
				m_ParentReference.vLocation.X -= 160f;
				m_ParentReference.m_IsFacingLeft = false;
				m_StateMachine.ChangeState(m_RiseWithSliceAfterDeath, _BoatManager);
			}
			m_SinkWithSlice.m_Finished = false;
		}
		if (!CanDoLargeKnockBack)
		{
			if (TimerUntilNextLargeKnockBack > 0f)
			{
				TimerUntilNextLargeKnockBack -= 1f * deltaTime;
			}
			else
			{
				CanDoLargeKnockBack = true;
			}
		}
		if (m_RiseWithSliceAfterDeath.m_Finished)
		{
			m_ParentReference.CurrentState = BehaviorList.BehaviorType.SwimAway;
			m_StateMachine.ChangeState(m_SwimAwayAfterDeath, _BoatManager);
			m_SwimAwayAfterDeath.MovingAway = true;
			m_RiseWithSliceAfterDeath.m_Finished = false;
		}
		if (m_SwimAwayAfterDeath.m_Finished)
		{
			m_SwimAwayAfterDeath.m_Finished = false;
			m_ParentReference.fAlpha = (m_ParentReference.fTargetAlpha = 0f);
			m_DeathBehaviorComponent.Initialize(m_ParentReference, 0.5f);
			revisedcamera.CancelZoomOutForBoss();
		}
		if (CanReturnToNormalSpeed)
		{
			CanReturnToNormalSpeed = false;
			m_ParentReference.m_Velocity.X = -50f;
		}
		ThresholdPosition = RenderMath.TranslateWorldSpaceToScreenSpace(_BoatManager.ingameboatpositioncontroller.boat.BoatPosition + ThresholdPosition);
		if (TimeTillNextThresholdGrab > 0f)
		{
			TimeTillNextThresholdGrab -= 1f * deltaTime;
		}
		else
		{
			if (m_ParentReference.vLocation.X < ThresholdPosition.X)
			{
				ThresholdPosition = m_ParentReference.vLocation;
			}
			TimeTillNextThresholdGrab = 5f;
		}
		if (TimerUntilNextSmallKnockBack > 0f)
		{
			TimerUntilNextSmallKnockBack -= 1f * deltaTime;
		}
		if (SubHealthIsActive && m_ParentReference.m_SubHealth <= 0f)
		{
			m_ParentReference.CurrentState = BehaviorList.BehaviorType.SinkIntoSeaWithSlicing;
			m_ParentReference.FlipTargetable(Targetable: false);
			m_StateMachine.ChangeState(m_SinkWithSlice, _BoatManager);
			SubHealthIsActive = false;
		}
		if (m_ParentReference.m_Health <= 0f && CanDie)
		{
			m_ParentReference.CurrentState = BehaviorList.BehaviorType.SinkIntoSeaWithSlicing;
			m_StateMachine.ChangeState(m_SinkWithSlice, _BoatManager);
			IsCompeltelyDead = true;
			m_ParentReference.FlipTargetable(Targetable: false);
			m_SinkWithSlice.m_UseLerpForSink = false;
			CanDie = false;
		}
		WhaleMouthCosmetic.Update(deltaTime, m_ParentReference, m_ParentReference.CurrentState);
		WhaleArmorCosmetic.Update(deltaTime, m_ParentReference, m_ParentReference.CurrentState);
		WhaleHarnessCosmetic.Update(deltaTime, m_ParentReference, m_ParentReference.CurrentState);
		if (IsKnockedBack)
		{
			if (KnockbackTimer > 0f)
			{
				KnockbackTimer -= 1f * deltaTime;
				return;
			}
			IsKnockedBack = false;
			m_ParentReference.m_Acceleration.X = 0f;
			m_ParentReference.m_Velocity = Vector2.Zero;
			CanReturnToNormalSpeed = true;
		}
	}

	public override void AfterBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
	}

	public override void BeforeBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
		if (m_SwimUp.m_SwimUp != null)
		{
			m_SwimUp.m_SwimUp.DrawSwimUpBehavior(_SpriteBatch, _Offset);
		}
	}

	public override void DamageReaction(float damageReceived, BehaviorList.BehaviorType myCurrentState)
	{
		m_ParentReference.m_SubHealth -= damageReceived;
		if (myCurrentState == BehaviorList.BehaviorType.MoveToLocation && m_ParentReference.vLocation.X < ThresholdPosition.X)
		{
			if (CanDoLargeKnockBack)
			{
				TimerUntilNextLargeKnockBack = 5f;
				CanDoLargeKnockBack = false;
				Knockback(200f, 0.5f);
			}
			else if (TimerUntilNextSmallKnockBack <= 0f)
			{
				Knockback(60f, 0.5f);
				TimerUntilNextSmallKnockBack = 2f;
			}
		}
	}

	public void Knockback(float KnockBackSpeed, float KnockBackTimeLength)
	{
		m_ParentReference.m_Acceleration.X = KnockBackSpeed;
		KnockbackTimer = KnockBackTimeLength;
		IsKnockedBack = true;
	}
}
