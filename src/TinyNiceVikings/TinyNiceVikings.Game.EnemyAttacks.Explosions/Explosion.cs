using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.EnemyAttacks.Explosions;

internal class Explosion : AnimatedGameObject
{
	public bool TryToMakeNewExplosion(Vector2 LocationForExplosioninWorldSpace, bool IsGuyInBoat, EnemyProjectileType enemyprojectilestype)
	{
		bool result = false;
		scale = SceneData.PixelScale;
		if (!bActive)
		{
			PlayOnlyOnce = true;
			vLocation = LocationForExplosioninWorldSpace;
			bActive = true;
			result = true;
			if (IsGuyInBoat)
			{
				ObjectData objectData_HitViking = ObjectData_Getter.GetObjectData_HitViking(enemyprojectilestype);
				SetUpAnimation(objectData_HitViking.m_DrawRect, objectData_HitViking.m_AnimationFrameCount, StartOnRandomFrame: false, objectData_HitViking.m_MinAnimationFrameRate, objectData_HitViking.m_MaxAnimationFrameRate, Game1.Rnd);
				SetDrawOriginToCentre();
				DrawOrigin.Y = DrawRect.Height;
			}
			else
			{
				ObjectData objectData_Destroyed = ObjectData_Getter.GetObjectData_Destroyed(enemyprojectilestype);
				SetUpAnimation(objectData_Destroyed.m_DrawRect, objectData_Destroyed.m_AnimationFrameCount, StartOnRandomFrame: false, objectData_Destroyed.m_MinAnimationFrameRate, objectData_Destroyed.m_MaxAnimationFrameRate, Game1.Rnd);
				SetDrawOriginToCentre();
				DrawOrigin.Y = DrawRect.Height;
			}
		}
		return result;
	}

	public void UpdateExplosions(float DeltaTime)
	{
		UpdateAnimation(DeltaTime);
		if (bActive && UpdateAnimation(DeltaTime))
		{
			bActive = false;
		}
	}

	public void DrawExplosion(SpriteBatch pointspritebatch, Vector2 BoatPosition)
	{
		if (bActive)
		{
			WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet2, vLocation + BoatPosition, scale, 0f);
		}
	}
}
