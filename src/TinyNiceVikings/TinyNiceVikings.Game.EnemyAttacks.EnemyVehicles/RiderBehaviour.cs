using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.GameBoat.BoatArmy.Behavior;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class RiderBehaviour : EnemyVehicleBehaviour
{
	private enum RIDER_STATE
	{
		PRE_ATTACK,
		IDLE,
		WALK,
		FIRE,
		DYING,
		DEAD
	}

	private int m_CurrentState = 0;

	private bool m_HasThrownWeapon = false;

	private bool m_DetachFromParentVehicle = false;

	private bool m_DrawBeforeBody = true;

	private Character m_RiderCharacter;

	private new EnemyVehicle m_ParentReference;

	private FallFromBoatController m_FallFromBoatController = null;

	private float m_RandomAttackTimer;

	private float m_MinAttackTime = 0.5f;

	private float m_MaxAttackTime = 5f;

	public RiderBehaviour()
	{
		m_ParentReference = null;
	}

	public void SetDying(ingame_BoatManager _BoatManager, EnemyVehicle _ParentVehicle)
	{
		m_CurrentState = 4;
		m_ParentReference.m_Velocity.X = 0f;
		m_ParentReference.m_Velocity.Y = 100f;
		m_ParentReference.m_Acceleration.X = 0f;
		m_ParentReference.m_Acceleration.Y = 1200f;
		m_ParentReference.m_Offset = Vector2.Zero;
		m_ParentReference.AnimationFinished = false;
		m_FallFromBoatController = new FallFromBoatController(m_RiderCharacter, 50f);
		m_FallFromBoatController.FallOffBoat();
		m_RiderCharacter.SetAlpha(AlphaTargetOnly: false, 0f, 1f, 0f);
		DetachFromParent(_BoatManager, _ParentVehicle);
	}

	private void DetachFromParent(ingame_BoatManager _BoatManager, EnemyVehicle _ParentVehicle)
	{
		m_ParentReference.vLocation += _BoatManager.ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset() + _ParentVehicle.GetVehicleLocationWithOffset();
		m_RiderCharacter.vLocation = m_ParentReference.vLocation;
		m_DetachFromParentVehicle = true;
		m_ParentReference.m_VelocityOffset = Vector2.Zero;
		m_ParentReference.m_TargetAtOffset = Vector2.Zero;
	}

	public override void InitializeBehavior(EnemyVehicle parent, ingame_BoatManager _BoatManager)
	{
		m_ParentReference = parent;
		parent.m_Health = 3f;
		parent.SetHelth(ref parent.m_Health);
		ObjectData enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.NONE);
		m_ParentReference.LoadVehicle(enemyVehicleData, _PlayOnlyOnce: false);
		m_CurrentState = 1;
		m_RiderCharacter = GetViking.GetRandomViking(1.5f, useWorldOffsetDraw: true);
		m_ParentReference.vLocation.X = 0f;
		m_ParentReference.vLocation.Y = 0f;
		m_ParentReference.m_IsFacingLeft = false;
		m_ParentReference.m_Velocity = Vector2.Zero;
		m_DetachFromParentVehicle = false;
		m_ParentReference.FlipTargetable(Targetable: false);
		m_ParentReference.ClearFireDisplacement();
		m_ParentReference.AddFireDisplacement(Vector2.Zero);
		m_RandomAttackTimer = UtilityFunction.GetRandomFloatRange(m_MinAttackTime, m_MaxAttackTime);
	}

	private void CheckTargettableByPlayer(Vector2 _Offset)
	{
		m_ParentReference.FlipTargetable(UtilityFunction.CheckWorldSpacePositionWithinScreenSpace(m_ParentReference.vLocation + _Offset));
	}

	public override void Update(float deltaTime, ingame_BoatManager _BoatManager, EnemyVehicle _ParentVehicle, RevisedCameraManager revisedcamera)
	{
		HandleFlashRed();
		m_RiderCharacter.UpdateAnimation(deltaTime);
		m_RiderCharacter.UpdateColours(deltaTime);
		if (m_FallFromBoatController != null)
		{
			if (m_FallFromBoatController.Finished)
			{
				m_ParentReference.fAlpha = (m_ParentReference.fTargetAlpha = 0f);
			}
			m_FallFromBoatController.UpdateFallFromBoatController(deltaTime);
		}
		if (!m_DetachFromParentVehicle)
		{
			m_ParentReference.m_TargetAtOffset = _ParentVehicle.GetVehicleLocationWithOffset();
			m_ParentReference.m_VelocityOffset = _ParentVehicle.m_Velocity;
		}
		if (m_ParentReference.m_Health <= 0f && m_CurrentState != 5 && m_CurrentState != 4)
		{
			SetDying(_BoatManager, _ParentVehicle);
		}
		else
		{
			m_ParentReference.FlipTargetable(_ParentVehicle.m_CanBeTargeted);
			m_ParentReference.m_PreDraw = _ParentVehicle.m_PreDraw;
			if (m_CurrentState == 0)
			{
			}
		}
		if (_ParentVehicle.m_CanBeTargeted)
		{
			if (m_RiderCharacter.scale != SceneData.PixelScale)
			{
				m_RiderCharacter.scale = SceneData.PixelScale;
			}
			if (m_RandomAttackTimer <= 0f)
			{
				m_HasThrownWeapon = true;
				m_RandomAttackTimer = UtilityFunction.GetRandomFloatRange(m_MinAttackTime, m_MaxAttackTime);
			}
			else
			{
				m_RandomAttackTimer -= deltaTime;
			}
			HandleAttacks(_ParentVehicle);
		}
	}

	private void HandleFlashRed()
	{
		if (m_RiderCharacter.fGreen == 0f && m_RiderCharacter.fBlue == 0f)
		{
			m_RiderCharacter.SetColours(TargetColoursOnly: true, 0.1f, 1f, 1f, 1f, 1f, 1f, 1f);
		}
	}

	private void HandleAttacks(EnemyVehicle _ParentVehicle)
	{
		if (IsAttacking())
		{
			List<Vector2> fireLocations = m_ParentReference.GetFireLocations();
			for (int i = 0; i < fireLocations.Count; i++)
			{
				EnemyProjectileLauncher.LaunchEnemyProjectile(EnemyProjectileType.Enemy_BlackAxe, m_ParentReference.GetVehicleLocationWithOffset() + fireLocations[i] + _ParentVehicle.GetVehicleLocationWithOffset(), IsFiredFromSpecificLocation: true);
			}
		}
	}

	public override void AfterBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
		if (!m_DrawBeforeBody)
		{
			Vector2 offset_NoEffectOnWorldOffset = Vector2.Zero;
			if (!m_DetachFromParentVehicle)
			{
				offset_NoEffectOnWorldOffset = _ParentPosition + _Offset;
			}
			m_RiderCharacter.DrawCharacter(_SpriteBatch, AssetContainer.SpriteSheet2, offset_NoEffectOnWorldOffset, _isDrawingBaseObject: true, _isUsingScreenReductionMultiplier: true, WorldOffsetDistanceDrawXOnly: true, WorldOffsetDistanceDrawYOnly: false);
			if (m_FallFromBoatController != null)
			{
				m_FallFromBoatController.DrawTrailAndCharacter(_SpriteBatch, AssetContainer.SpriteSheet2);
			}
		}
	}

	public override void BeforeBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
		if (m_DrawBeforeBody)
		{
			Vector2 offset_NoEffectOnWorldOffset = Vector2.Zero;
			if (!m_DetachFromParentVehicle)
			{
				offset_NoEffectOnWorldOffset = _ParentPosition + _Offset;
			}
			m_RiderCharacter.DrawCharacter(_SpriteBatch, AssetContainer.SpriteSheet2, offset_NoEffectOnWorldOffset, _isDrawingBaseObject: true, _isUsingScreenReductionMultiplier: true, WorldOffsetDistanceDrawXOnly: true, WorldOffsetDistanceDrawYOnly: false);
			if (m_FallFromBoatController != null)
			{
				m_FallFromBoatController.DrawTrailAndCharacter(_SpriteBatch, AssetContainer.SpriteSheet2);
			}
		}
	}

	public override bool IsAttacking()
	{
		if (m_HasThrownWeapon)
		{
			m_HasThrownWeapon = false;
			return true;
		}
		return false;
	}
}
