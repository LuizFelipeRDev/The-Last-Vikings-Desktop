using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class EnemyVehicle : AnimatedGameObject
{
	public BehaviorList.BehaviorType CurrentState;

	public List<Vector2> m_FireDisplacementList;

	public bool m_CanBeTargeted;

	public Vector2 m_Acceleration;

	public Vector2 m_Velocity;

	public int m_VehicleID;

	public float m_Health;

	public float m_SubHealth;

	public float m_SubHealthSave;

	private EnemyVehicleBehaviour m_Behaviour = null;

	public ENEMY_VEHICLE_TYPE m_EnemyVehicleType;

	private Texture2D m_TextureSheet = AssetContainer.SpriteSheet2;

	public bool m_FlagForDeletion = false;

	public bool HighestObject = false;

	public Vector2 m_TargetAtOffset;

	public Vector2 m_VelocityOffset;

	private float m_FlashBlendTime;

	private int m_FlashCount;

	public bool m_PreDraw = false;

	public bool m_IsFacingLeft;

	public bool m_TrueDeath = false;

	public bool m_IsFinishedSlicing = false;

	public Vector2 m_Offset;

	public List<EnemyVehicleCosmeticPiece> m_vehicleCosmetics;

	public List<EnemyVehicleState> m_vehicleStates;

	public List<EnemyVehicle> m_vehicleRiders;

	public List<EnemyVehicleState> DyingState;

	public int WaterLineForVehicle;

	public bool UseAttatchedFrames;

	public bool IsRising = false;

	public Texture2D m_TextureToDraw = AssetContainer.SpriteSheet2;

	public EnemyVehicle AttatchedTo;

	private Vector3 postBehaviorDamageReactionTargetColor = Vector3.One;

	private List<Vector3> cosmeticsPostBehaviorDamageReactionTargetColors = new List<Vector3>();

	public int TargetIndex => m_Behaviour.m_TargetIndex;

	public EnemyVehicleBehaviour Behaviour => m_Behaviour;

	public bool IsDying => m_Health <= 0f;

	public EnemyVehicle()
	{
		m_FireDisplacementList = new List<Vector2>();
		ResetVehicle();
	}

	public void SetAttatchedTo(EnemyVehicle parent)
	{
		AttatchedTo = parent;
	}

	public void SetHelth(ref float health)
	{
		health *= WaveWrapManager.VehicleDMod;
		health += WaveWrapManager.VehicleExtraHealth;
	}

	public Vector2 GetVehicleLocationWithOffset()
	{
		return vLocation + m_Offset;
	}

	public List<Vector2> GetFireLocations()
	{
		return m_FireDisplacementList;
	}

	public Vector2 GetTargetAtOffset()
	{
		return m_TargetAtOffset;
	}

	public void ClearFireDisplacement()
	{
		m_FireDisplacementList.Clear();
	}

	public void AddFireDisplacement(Vector2 _FireLocation)
	{
		m_FireDisplacementList.Add(_FireLocation);
	}

	public void ResetVehicle()
	{
		m_PreDraw = false;
		m_FlagForDeletion = false;
		FlipTargetable(Targetable: false);
		bActive = false;
		m_Velocity = Vector2.Zero;
		m_Acceleration = Vector2.Zero;
		m_VehicleID = -1;
		m_IsFacingLeft = true;
		m_Behaviour = null;
		ClearFireDisplacement();
	}

	public void Initialize()
	{
		m_TrueDeath = false;
		m_FlagForDeletion = false;
		FlipTargetable(Targetable: false);
		bActive = true;
		m_Velocity = Vector2.Zero;
		m_Acceleration = Vector2.Zero;
		m_Health = 10f;
		SetHelth(ref m_Health);
		m_IsFacingLeft = true;
		m_PreDraw = false;
		fAlpha = (fTargetAlpha = 1f);
		SetAllColours(1f, 1f, 1f);
		m_Offset = Vector2.Zero;
		m_TargetAtOffset = Vector2.Zero;
		m_VelocityOffset = Vector2.Zero;
		PlayOnlyOnce = false;
		m_vehicleRiders = new List<EnemyVehicle>();
		ClearFireDisplacement();
	}

	public void LoadBehavior(EnemyVehicleBehaviour behavior, ingame_BoatManager _BoatManager)
	{
		m_Behaviour = behavior;
		m_Behaviour.InitializeBehavior(this, _BoatManager);
	}

	public void LoadVehicle(ObjectData data, bool _PlayOnlyOnce)
	{
		UseCustomRectangleList = false;
		PlayOnlyOnce = _PlayOnlyOnce;
		int num = 0;
		if (PlayOnlyOnce)
		{
			num = -1;
		}
		SetUpAnimation(data.m_DrawRect, data.m_AnimationFrameCount + num, StartOnRandomFrame: false, data.m_MinAnimationFrameRate, data.m_MaxAnimationFrameRate, Game1.Rnd);
		m_TextureSheet = data.m_TextureReference;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
	}

	public void LoadVehicle(ObjectData data, bool _PlayOnlyOnce, Rectangle[] Frames)
	{
		UseCustomRectangleList = false;
		PlayOnlyOnce = _PlayOnlyOnce;
		int num = 0;
		if (PlayOnlyOnce)
		{
			num = -1;
		}
		SetToUseCustomRectangles(Frames);
		SetUpAnimation(data.m_DrawRect, data.m_AnimationFrameCount + num, StartOnRandomFrame: false, data.m_MinAnimationFrameRate, data.m_MaxAnimationFrameRate, Game1.Rnd);
		m_TextureSheet = data.m_TextureReference;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
	}

	public void ReceiveDamange(float damageTaken)
	{
		float health = m_Health;
		m_Health -= damageTaken;
		m_Behaviour.DamageReaction(damageTaken, CurrentState);
		SetColours(TargetColoursOnly: false, 0.1f, fRed, fGreen, fBlue, 1f, 0f, 0f);
		if (m_vehicleCosmetics != null)
		{
			cosmeticsPostBehaviorDamageReactionTargetColors.Clear();
			for (int i = 0; i < m_vehicleCosmetics.Count; i++)
			{
				cosmeticsPostBehaviorDamageReactionTargetColors.Add(new Vector3(m_vehicleCosmetics[i].fTargetRed, m_vehicleCosmetics[i].fTargetGreen, m_vehicleCosmetics[i].fTargetBlue));
				m_vehicleCosmetics[i].SetColours(TargetColoursOnly: false, 0.1f, m_vehicleCosmetics[i].fRed, m_vehicleCosmetics[i].fGreen, m_vehicleCosmetics[i].fBlue, 1f, 0f, 0f);
			}
		}
		if (m_Health <= 0f && health > 0f)
		{
			EnemyVehicleManager.DeadEnemies++;
			EnemyProjectile.CheckForCollidableVehicles(EnemyVehicleManager.Singleton.m_EnemyVehicleContainerList);
		}
	}

	public void HandleFlashRed()
	{
		if (fGreen == 0f && fBlue == 0f)
		{
			SetColours(TargetColoursOnly: true, 0.1f, fRed, fGreen, fBlue, postBehaviorDamageReactionTargetColor.X, postBehaviorDamageReactionTargetColor.Y, postBehaviorDamageReactionTargetColor.Z);
		}
		if (m_vehicleCosmetics == null)
		{
			return;
		}
		for (int i = 0; i < m_vehicleCosmetics.Count; i++)
		{
			if (m_vehicleCosmetics[i].fGreen == 0f && m_vehicleCosmetics[i].fBlue == 0f && i < cosmeticsPostBehaviorDamageReactionTargetColors.Count)
			{
				m_vehicleCosmetics[i].SetColours(TargetColoursOnly: true, 0.1f, m_vehicleCosmetics[i].fRed, m_vehicleCosmetics[i].fBlue, m_vehicleCosmetics[i].fGreen, cosmeticsPostBehaviorDamageReactionTargetColors[i].X, cosmeticsPostBehaviorDamageReactionTargetColors[i].Y, cosmeticsPostBehaviorDamageReactionTargetColors[i].Z);
			}
		}
	}

	public void FlipTargetable(bool Targetable)
	{
		if (m_CanBeTargeted != Targetable)
		{
			m_CanBeTargeted = Targetable;
			EnemyProjectile.CheckForCollidableVehicles(EnemyVehicleManager.Singleton.m_EnemyVehicleContainerList);
		}
	}

	public void UpdateEnemyVehicle(float deltaTime, ingame_BoatManager _BoatManager, EnemyVehicle _ParentVehicle, RevisedCameraManager _RevisedCamera)
	{
		if (bActive && m_Health <= 0f)
		{
			bActive = false;
		}
		if (fAlpha == 0f && m_Health <= 0f)
		{
			m_TrueDeath = true;
		}
		else if (m_Behaviour != null)
		{
			m_Behaviour.Update(deltaTime, _BoatManager, _ParentVehicle, _RevisedCamera);
		}
		HandleFlashRed();
		UpdateAnimation(deltaTime);
		UpdateColours(deltaTime);
		if (m_vehicleCosmetics != null)
		{
			for (int i = 0; i < m_vehicleCosmetics.Count; i++)
			{
				m_vehicleCosmetics[i].UpdateColours(deltaTime);
			}
		}
		m_Velocity += m_Acceleration * deltaTime;
		vLocation += m_Velocity * deltaTime;
	}

	public void PreDrawEnemyVehicle(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _ParentPosition)
	{
		Vector2 vector = new Vector2(scale, scale);
		if (!m_IsFacingLeft)
		{
			vector.X = 0f - vector.X;
		}
		m_Behaviour.BeforeBodyDraw(_SpriteBatch, m_Offset + _Offset, vector, _ParentPosition);
		if (m_PreDraw)
		{
			m_Behaviour.BeforeBodyDraw(_SpriteBatch, m_Offset + _Offset, vector, _ParentPosition);
			WorldOffsetDraw(_SpriteBatch, m_TextureSheet, vLocation + _Offset + m_Offset, vector, 0f);
			m_Behaviour.AfterBodyDraw(_SpriteBatch, m_Offset + _Offset, vector, _ParentPosition);
		}
	}

	public void DrawEnemyVehicle(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _ParentPosition)
	{
		if (m_PreDraw)
		{
			return;
		}
		Vector2 vector = new Vector2(scale, scale);
		if (!m_IsFacingLeft)
		{
			vector.X = 0f - vector.X;
		}
		m_Behaviour.BeforeBodyDraw(_SpriteBatch, m_Offset + _Offset, vector, _ParentPosition);
		DrawCull(WaterLineForVehicle, this, _SpriteBatch, _Offset, _ParentPosition, 0, HighestObject, IsNotAtBase: false, m_TextureToDraw);
		if (m_vehicleCosmetics != null)
		{
			for (int i = 0; i < m_vehicleCosmetics.Count; i++)
			{
				DrawCull(WaterLineForVehicle, m_vehicleCosmetics[i], _SpriteBatch, _Offset, _ParentPosition, 0, m_vehicleCosmetics[i].m_IsPeak, m_vehicleCosmetics[i].IsAtBase, m_vehicleCosmetics[i].m_TextureToDraw);
			}
		}
		m_Behaviour.AfterBodyDraw(_SpriteBatch, m_Offset + _Offset, vector, _ParentPosition);
	}

	public bool IsAttacking()
	{
		if (m_Behaviour != null)
		{
			return m_Behaviour.IsAttacking();
		}
		return false;
	}

	public void DrawCull(int WaterLine, GameObject ObjectToCull, SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _ParentPosition, int OffsetCut = 0, bool IsHighPointObject = false, bool IsNotAtBase = false, Texture2D textureToDraw = null)
	{
		Vector2 vector = new Vector2(scale, scale);
		if (!m_IsFacingLeft)
		{
			vector.X = 0f - vector.X;
		}
		if (!IsRising)
		{
			OffsetCut *= 2;
		}
		float num = 0f;
		if (IsNotAtBase)
		{
			num = (ObjectToCull.DrawOrigin.Y + (float)ObjectToCull.DrawRect.Height) / Sengine.ScreenRationReductionMultiplier.Y;
		}
		if (ObjectToCull.vLocation.Y - num > (float)WaterLine)
		{
			Rectangle drawRect = ObjectToCull.DrawRect;
			int num2 = Math.Abs(WaterLine - (int)ObjectToCull.vLocation.Y + (int)num + OffsetCut);
			float num3 = num2 / (int)ObjectToCull.scale;
			num3 *= Sengine.ScreenRationReductionMultiplier.Y;
			ObjectToCull.DrawRect.Height -= (int)num3;
			if (!IsRising)
			{
				if (ObjectToCull.DrawRect.Height <= 0 && !IsNotAtBase)
				{
					ObjectToCull.DrawRect.Height = 0;
					if (IsHighPointObject)
					{
						m_IsFinishedSlicing = true;
					}
				}
			}
			else if (ObjectToCull.DrawRect.Height >= drawRect.Height && !IsNotAtBase)
			{
				ObjectToCull.DrawRect.Height = drawRect.Height;
				m_IsFinishedSlicing = true;
			}
			if (ObjectToCull.DrawRect.Height <= 0)
			{
				ObjectToCull.DrawRect.Height = 0;
			}
			ObjectToCull.WorldOffsetDraw(_SpriteBatch, textureToDraw, vLocation + _Offset + m_Offset, vector, 0f);
			ObjectToCull.DrawRect = drawRect;
		}
		else
		{
			ObjectToCull.WorldOffsetDraw(_SpriteBatch, textureToDraw, vLocation + _Offset + m_Offset, vector, 0f);
		}
	}
}
