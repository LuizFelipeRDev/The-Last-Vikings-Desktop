using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.WaterSplashSystem;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.PlayerProjectileSystem;

internal class ProjectileBehavior_Mace : ProjectileBehavior
{
	private bool m_FirstTimeCalculatingAngle = true;

	private bool m_AllowSpinTakeOverOnce = false;

	public ProjectileBehavior_Mace()
	{
		m_FadeOutTime = 2f;
	}

	public override void UpdateBehavior(float deltaTime, PlayerProjectile playerProjectile, Vector2 boatLocation)
	{
		playerProjectile.m_Velocity += deltaTime * playerProjectile.m_Acceleration;
		playerProjectile.vLocation += deltaTime * playerProjectile.m_Velocity;
		if (playerProjectile.Get_HasHitOcean())
		{
			float angleFromVector = UtilityFunction.GetAngleFromVector2(playerProjectile.m_Velocity);
			if (m_FirstTimeCalculatingAngle)
			{
				if (playerProjectile.Rotation > angleFromVector)
				{
					m_AllowSpinTakeOverOnce = true;
				}
				m_FirstTimeCalculatingAngle = false;
			}
			if (!m_AllowSpinTakeOverOnce && playerProjectile.Rotation > angleFromVector)
			{
				playerProjectile.Rotation = angleFromVector;
				return;
			}
			if (m_AllowSpinTakeOverOnce && playerProjectile.Rotation <= angleFromVector)
			{
				m_AllowSpinTakeOverOnce = false;
			}
		}
		UtilityFunction.RotateAngle(ref playerProjectile.Rotation, playerProjectile.m_ProjectileData.m_RotationSpeed * deltaTime);
	}

	public override void DrawBehavior(SpriteBatch pointspritebatch, PlayerProjectile playerProjectile, Vector2 boatLocation)
	{
	}

	public override void OnHit_Ocean(PlayerProjectile playerProjectile)
	{
		WaterSplashManagerWorld.Singleton.CreateWaterSplash(playerProjectile.vLocation);
		playerProjectile.SetAlpha(AlphaTargetOnly: false, m_FadeOutTime, 0.5f, 0f);
		playerProjectile.SetColours(TargetColoursOnly: true, m_FadeOutTime, 0f, 0f, 0f, 0.5f, 0.5f, 1f);
		playerProjectile.m_Velocity.X *= 0.25f;
		playerProjectile.m_Velocity.Y *= 0.25f;
		playerProjectile.m_Acceleration *= 0.125f;
		playerProjectile.m_ProjectileData.m_AttachToBoat = false;
	}

	public override void OnHit_Target(PlayerProjectile playerProjectile)
	{
	}

	public override void OnSpawnProjectile(PlayerProjectile playerProjectile)
	{
	}
}
