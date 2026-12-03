using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Objects;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.VehicleStates.ActionList;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors.Serpent;

internal class EnemyVehicleSerpentBehaviour : EnemyVehicleBehaviorBase
{
	private static SerpentData m_SerpentData;

	private ShootFromDistance m_ShootFromDistance;

	private SwimUpToLocation m_SwimUp;

	private RiseFromSeaWithAnimation m_RiseWithAnimation;

	private MeleeChargeAtSpecificFrame m_MeleeCharge;

	private SinkIntoSeaWithAnimation m_SinkDeathAnimation;

	private SinkIntoSeaWithSlicing m_SinkWithSlice;

	private SinkIntoSeaWithSlicing m_SinkWithSliceInBack;

	private EnemyVehicleCosmeticPiece HeadFin;

	private EnemyVehicleCosmeticPiece BodyFin;

	private float BehaviorStartDelayTimer;

	private bool HasSetUp;

	private bool IsDead;

	private bool IsDying;

	private bool HasZoomedOut;

	private bool AttackCanLerp;

	private int currentStateIndex;

	private int BehaviourIndexTargetOn;

	private int BehaviourIndexTargetOff;

	private int MeleeIndex;

	public EnemyVehicleSerpentBehaviour()
	{
		m_Base = this;
		m_DualSinOscillator = new DualSinOscillator((float)Game1.Rnd.Next(20, 50) * 0.01f, (float)Game1.Rnd.Next(20, 50) * 0.01f, SceneData.PixelScale * 2f, SceneData.PixelScale * 2f);
		CameraIsOut = false;
		BehaviorStartDelayTimer = 2f;
		HasSetUp = false;
		IsDead = false;
		IsDying = false;
		if (!EnemyVehicleSerpentTargetLocData.HasSetUp)
		{
			EnemyVehicleSerpentTargetLocData.SetUpTargetPos();
		}
		HasZoomedOut = false;
		AttackCanLerp = false;
		currentStateIndex = 0;
		BehaviourIndexTargetOn = -1;
		BehaviourIndexTargetOff = -1;
		MeleeIndex = -1;
	}

	public override void InitializeBehavior(EnemyVehicle _Parent, ingame_BoatManager _BoatManager)
	{
		m_ParentReference = _Parent;
		HeadFin = new EnemyVehicleCosmeticPiece(ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_SERPENT, Vector3.Zero, 0, DrawsAtBase: true, IsPeak: true);
		BodyFin = new EnemyVehicleCosmeticPiece(ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_SERPENT, Vector3.Zero, 1, DrawsAtBase: true, IsPeak: false);
		if (m_ParentReference.m_vehicleCosmetics == null)
		{
			m_ParentReference.m_vehicleCosmetics = new List<EnemyVehicleCosmeticPiece>();
		}
		m_ParentReference.m_vehicleCosmetics.Add(HeadFin);
		m_ParentReference.m_vehicleCosmetics.Add(BodyFin);
		if (m_SerpentData == null)
		{
			for (int i = 0; i < m_ParentReference.m_vehicleCosmetics.Count; i++)
			{
				if (m_ParentReference.m_vehicleCosmetics[i].m_Index == 0)
				{
					m_SerpentData = new SerpentData(UseFins: true);
					HasSetUp = true;
				}
			}
			if (!HasSetUp)
			{
				m_SerpentData = new SerpentData(UseFins: false);
				HasSetUp = true;
			}
		}
		if (m_ParentReference.m_vehicleStates == null)
		{
			m_ParentReference.m_vehicleStates = new List<EnemyVehicleState>();
		}
		m_ShootFromDistance = new ShootFromDistance(_BoatManager, ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SERPENT_FAR, m_Base, 5, 2f, new Vector2(80f, 0f), new Vector2(30f, -150f), SerpentData.m_RiseFarAnimation.ToArray());
		m_ShootFromDistance.PauseOnFrame(6);
		m_ParentReference.m_vehicleStates.Add(m_ShootFromDistance);
		m_SinkWithSliceInBack = new SinkIntoSeaWithSlicing(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SERPENT, 0, m_Base, UseDelay: true, new Vector2(m_ParentReference.DrawRect.Width / 2, m_ParentReference.DrawRect.Height), SerpentData.m_AttackAnimation[0], 2f);
		m_ParentReference.m_vehicleStates.Add(m_SinkWithSliceInBack);
		m_SwimUp = new SwimUpToLocation(new Vector2(-160f, 0f), new Vector2(0f, -15f), _BoatManager, 1, m_Base, 0f, _UseDelay: false);
		m_ParentReference.m_vehicleStates.Add(m_SwimUp);
		SetTargetable(2);
		m_RiseWithAnimation = new RiseFromSeaWithAnimation(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SERPENT_RISE, m_Base, UseDelay: true, 2f, SerpentData.m_RiseAnimation.ToArray());
		m_ParentReference.m_vehicleStates.Add(m_RiseWithAnimation);
		MeleeLerpAtIndex(3);
		m_MeleeCharge = new MeleeChargeAtSpecificFrame(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SERPENT_MELEE, 4, 6, m_Base, UseDelay: true, 2f, 0f, SerpentData.m_AttackAnimation.ToArray());
		m_ParentReference.m_vehicleStates.Add(m_MeleeCharge);
		SetTargetable(4);
		m_SinkWithSlice = new SinkIntoSeaWithSlicing(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SERPENT, 0, m_Base, UseDelay: true, new Vector2(185f, 171f), SerpentData.m_RiseFarAnimation[1], 2f);
		m_SinkWithSlice.UseLerpForRise(0.1f, 0.2f, 2f);
		m_ParentReference.m_vehicleStates.Add(m_SinkWithSlice);
		m_ParentReference.m_vehicleStates.Add(m_RiseWithAnimation);
		m_ParentReference.m_vehicleStates.Add(m_MeleeCharge);
		m_ParentReference.m_vehicleStates.Add(m_SinkWithSlice);
		m_ParentReference.m_vehicleStates.Add(m_RiseWithAnimation);
		m_ParentReference.m_vehicleStates.Add(m_MeleeCharge);
		m_ParentReference.m_vehicleStates.Add(m_SinkWithSlice);
		m_SinkDeathAnimation = new SinkIntoSeaWithAnimation(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SERPENT_DEATH, m_ParentReference, m_Base, UseDelay: false, 0f, SerpentData.m_DeathAnimation.ToArray());
		m_ParentReference.DyingState = new List<EnemyVehicleState>();
		m_ParentReference.DyingState.Add(m_SinkDeathAnimation);
		m_ParentReference.CurrentState = BehaviorList.BehaviorType.UnderSea;
		m_ParentReference.FlipTargetable(Targetable: false);
		m_ParentReference.m_Health = 10f;
		m_ParentReference.SetHelth(ref m_ParentReference.m_Health);
		m_ParentReference.HighestObject = true;
		m_ParentReference.m_TextureToDraw = AssetContainer.SerpentFrames;
	}

	public override void Update(float deltaTime, ingame_BoatManager _BoatManager, EnemyVehicle _ParentVehicle, RevisedCameraManager revisedcamera)
	{
		if (!HasZoomedOut)
		{
			HasZoomedOut = true;
			revisedcamera.ZoomOutForBoss();
		}
		if (BehaviorStartDelayTimer > 0f)
		{
			BehaviorStartDelayTimer -= 1f * deltaTime;
		}
		else if (m_StateMachine == null)
		{
			m_StateMachine = new EnemyVehicleStateMachine(m_ShootFromDistance, m_ParentReference, _BoatManager);
		}
		if (!IsDead)
		{
			UpdateEssentielsBefore(deltaTime, _BoatManager);
			if (IsDying)
			{
				m_DeathBehaviorComponent.UpdateDeathBehavior(deltaTime);
			}
			if (m_SinkDeathAnimation.m_Finished)
			{
				m_ParentReference.fAlpha = 0f;
				m_ParentReference.fTargetAlpha = 0f;
				m_ParentReference.AnimationFinished = true;
				IsDead = true;
				revisedcamera.CancelZoomOutForBoss();
			}
			if (m_ParentReference.m_Health <= 0f && m_ParentReference.CurrentState != BehaviorList.BehaviorType.SinkIntoSeaWithAnimation)
			{
				m_StateMachine.ChangeState(m_SinkDeathAnimation, _BoatManager);
				m_ParentReference.CurrentState = BehaviorList.BehaviorType.SinkIntoSeaWithAnimation;
				IsDying = true;
				SetDying(ENEMY_VEHICLE_BODY_TYPE.NONE, 0.5f, useLauncher: false);
				m_ParentReference.m_TextureToDraw = AssetContainer.WhaleFrames2;
			}
			if (m_ParentReference.m_vehicleStates[currentStateIndex].m_Finished)
			{
				m_ParentReference.m_vehicleStates[currentStateIndex].m_Finished = false;
				currentStateIndex++;
				if (currentStateIndex < m_ParentReference.m_vehicleStates.Count)
				{
					m_ParentReference.CurrentState = m_ParentReference.m_vehicleStates[currentStateIndex].m_BehaviorType;
				}
				if (currentStateIndex >= m_ParentReference.m_vehicleStates.Count)
				{
					currentStateIndex = 0;
				}
				if (currentStateIndex == BehaviourIndexTargetOn)
				{
					m_ParentReference.FlipTargetable(Targetable: true);
				}
				if (currentStateIndex == BehaviourIndexTargetOff)
				{
					m_ParentReference.FlipTargetable(Targetable: false);
				}
				if (currentStateIndex == MeleeIndex && AttackCanLerp)
				{
					Vector2 occupiedSeatLocation = _BoatManager.GetOccupiedSeatLocation(m_ParentReference.TargetIndex);
					float num = Math.Abs(m_ParentReference.vLocation.X - 500f - occupiedSeatLocation.X);
					m_MeleeCharge.UseLerpForMelee(0.5f, 0.5f, num / 1000f);
				}
				m_StateMachine.ChangeState(m_ParentReference.m_vehicleStates[currentStateIndex], _BoatManager);
			}
			UpdateEssentielsAfter(deltaTime);
		}
		else
		{
			m_ParentReference.fAlpha = 0f;
			m_ParentReference.fTargetAlpha = 0f;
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

	public void SetTargetable(int index)
	{
		BehaviourIndexTargetOn = index;
	}

	public void SetUnTargetable(int index)
	{
		BehaviourIndexTargetOff = index;
	}

	public void MeleeLerpAtIndex(int index)
	{
		MeleeIndex = index;
		AttackCanLerp = true;
	}

	private void UpdateEssentielsBefore(float deltaTime, ingame_BoatManager _BoatManager)
	{
		if (!IsDead)
		{
			m_ParentReference.UpdateAnimation(deltaTime);
			m_ParentReference.UpdateColours(deltaTime);
			m_DualSinOscillator.UpdateDualSinOscillator(deltaTime);
			m_ParentReference.m_Offset = m_DualSinOscillator.CurrentOffset * m_ParentReference.scale / 3f;
			if (m_StateMachine != null)
			{
				m_StateMachine.Update(deltaTime, _BoatManager);
			}
			if (m_SwimUp.m_SwimUp != null)
			{
				m_SwimUp.m_SwimUp.UpdateSwimUpBehavior(deltaTime);
			}
			if (m_ParentReference.Frame < m_ParentReference.GetMaxFrames())
			{
				m_ParentReference.m_TargetAtOffset = EnemyVehicleSerpentTargetLocData.SerpentTargetPosition(m_ParentReference.Frame, m_ParentReference.CurrentState);
			}
			for (int i = 0; i < m_ParentReference.m_vehicleCosmetics.Count; i++)
			{
				m_ParentReference.m_vehicleCosmetics[i].UpdateColours(deltaTime);
			}
		}
	}

	private void UpdateEssentielsAfter(float deltaTime)
	{
		for (int i = 0; i < m_ParentReference.m_vehicleCosmetics.Count; i++)
		{
			m_ParentReference.m_vehicleCosmetics[i].Update(deltaTime, m_ParentReference, m_ParentReference.CurrentState);
		}
	}
}
