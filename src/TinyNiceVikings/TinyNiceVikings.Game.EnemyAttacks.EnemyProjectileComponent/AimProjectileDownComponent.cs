using System;
using Microsoft.Xna.Framework;
using TinyNiceVikings.Game.EnemyAttacks.Projectiles;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class AimProjectileDownComponent
{
	private bool m_FlagForDeletion;

	private EnemyProjectile m_ParentReference;

	private TargetCalculator m_TargetCalculator;

	private bool m_HitTarget;

	public bool FlagForDeletion
	{
		get
		{
			return m_FlagForDeletion;
		}
		set
		{
			m_FlagForDeletion = value;
		}
	}

	public bool HitTarget
	{
		get
		{
			return m_HitTarget;
		}
		set
		{
			m_HitTarget = value;
		}
	}

	public AimProjectileDownComponent()
	{
		m_TargetCalculator = new TargetCalculator();
	}

	public void Initialize(EnemyProjectile parent, Vector2 startLocation, Vector2 directionNormalized, float speed, float rotation, EnemyProjectileType type, ingame_BoatManager boatmanager, ref int arrayIndexForTargetGuy)
	{
		m_FlagForDeletion = false;
		m_ParentReference = parent;
		m_HitTarget = false;
		m_ParentReference.SetZDepth(0f);
		m_ParentReference.vLocation = startLocation;
		m_ParentReference.Speed = speed;
		m_ParentReference.DirectionNormalized = directionNormalized;
		if (arrayIndexForTargetGuy != -1)
		{
			m_TargetCalculator.SetUpNewTrajectory(boatmanager.GetOccupiedSeatLocation(arrayIndexForTargetGuy), m_ParentReference);
		}
		else
		{
			m_TargetCalculator.SetUpNewTrajectory(boatmanager.GetRandomOccupiedSeatLocation(ref arrayIndexForTargetGuy), m_ParentReference);
		}
		m_ParentReference.Rotation = UtilityFunction.GetAngleFromVector2(m_ParentReference.DirectionNormalized);
		m_ParentReference.Rotation = UtilityFunction.AdjustAngleAccordingToScreenSize(m_ParentReference.Rotation);
		m_ParentReference.Rotation -= (float)Math.PI / 2f;
	}

	public void Reset()
	{
		m_ParentReference = null;
		m_FlagForDeletion = true;
	}

	public void UpdateAimProjectileDownComponent(float deltaTime, Vector2 boatPosition)
	{
		m_HitTarget = m_TargetCalculator.UpdateTrajctory(deltaTime, m_ParentReference, boatPosition);
	}
}
