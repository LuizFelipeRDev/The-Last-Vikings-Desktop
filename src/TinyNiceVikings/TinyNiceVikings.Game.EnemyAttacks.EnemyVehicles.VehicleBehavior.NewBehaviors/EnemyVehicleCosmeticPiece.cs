using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;

internal class EnemyVehicleCosmeticPiece : AnimatedGameObject
{
	public int m_Index;

	private int m_mySavedFrame;

	private ENEMY_VEHICLE_TYPE m_ParentVehicleType;

	public Texture2D m_TextureToDraw;

	public bool CosmeticSlicingDown;

	public bool CosmeticSlicingUp;

	private bool CanCollectY;

	private bool CanContinueSlicingDown;

	private float ParentYSave;

	private Rectangle RectSave;

	private float DrawOriginYOrig = 0f;

	private BehaviorList.BehaviorType m_currentBehaviorType;

	public bool IsAtBase;

	public bool m_IsPeak;

	public EnemyVehicleCosmeticPiece(ENEMY_VEHICLE_TYPE _ParentVehicleType, Vector3 Colour, int index, bool DrawsAtBase, bool IsPeak)
	{
		m_Index = index;
		m_ParentVehicleType = _ParentVehicleType;
		m_TextureToDraw = EnemyVehicleTextureData.GatherCosmeticTexture2D(_ParentVehicleType, index);
		CosmeticSlicingDown = false;
		CanCollectY = true;
		CanContinueSlicingDown = true;
		CosmeticSlicingUp = false;
		m_currentBehaviorType = BehaviorList.BehaviorType.None;
		scale = SceneData.PixelScale;
		IsAtBase = DrawsAtBase;
		m_IsPeak = IsPeak;
	}

	public void Update(float deltaTime, EnemyVehicle m_ParentReference, BehaviorList.BehaviorType currentBehaviorType)
	{
		if (!CosmeticSlicingDown && !CosmeticSlicingUp && (m_ParentReference.Frame != m_mySavedFrame || m_currentBehaviorType != currentBehaviorType))
		{
			if (m_currentBehaviorType != currentBehaviorType && m_ParentReference.Frame < m_ParentReference.GetMaxFrames())
			{
				Vector2 DrawOrigin = Vector2.Zero;
				DrawRect = EnemyVehicleDrawRectData.GatherCosmeticDrawRect(m_ParentVehicleType, m_Index, m_ParentReference.Frame, currentBehaviorType, ref DrawOrigin);
				base.DrawOrigin = DrawOrigin;
				m_currentBehaviorType = currentBehaviorType;
				vLocation = m_ParentReference.vLocation;
			}
			if (m_ParentReference.Frame < m_ParentReference.GetMaxFrames() || m_ParentReference.GetMaxFrames() == 0)
			{
				Vector2 DrawOrigin2 = Vector2.Zero;
				DrawRect = EnemyVehicleDrawRectData.GatherCosmeticDrawRect(m_ParentVehicleType, m_Index, m_ParentReference.Frame, currentBehaviorType, ref DrawOrigin2);
				base.DrawOrigin = DrawOrigin2;
				m_mySavedFrame = m_ParentReference.Frame;
				vLocation = m_ParentReference.vLocation;
			}
			else
			{
				vLocation = m_ParentReference.vLocation;
			}
		}
		vLocation = m_ParentReference.vLocation;
	}
}
