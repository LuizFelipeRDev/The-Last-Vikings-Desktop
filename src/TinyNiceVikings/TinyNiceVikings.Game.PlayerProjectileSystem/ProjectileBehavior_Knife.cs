using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.WaterSplashSystem;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.PlayerProjectileSystem;

internal class ProjectileBehavior_Knife : ProjectileBehavior
{
	public ProjectileBehavior_Knife()
	{
		m_FadeOutTime = 2f;
	}

	public override void UpdateBehavior(float deltaTime, PlayerProjectile playerProjectile, Vector2 boatLocation)
	{
		playerProjectile.m_Velocity += deltaTime * playerProjectile.m_Acceleration;
		playerProjectile.vLocation += deltaTime * playerProjectile.m_Velocity;
		float num = 1f;
		if (!playerProjectile.m_ProjectileData.m_IsFacingRight)
		{
			num = -1f;
		}
		Vector2 lhs = num * UtilityFunction.GetVector2FromAngle(playerProjectile.Rotation);
		float angleBetweenVectors = UtilityFunction.GetAngleBetweenVectors(lhs, playerProjectile.m_Velocity);
		float num2 = 0.125f;
		playerProjectile.m_ProjectileData.m_RotationSpeed = angleBetweenVectors / num2;
		UtilityFunction.RotateAngle(ref playerProjectile.Rotation, num * playerProjectile.m_ProjectileData.m_RotationSpeed * deltaTime);
		float angleFromVector = UtilityFunction.GetAngleFromVector2(playerProjectile.m_Velocity);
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
		playerProjectile.m_ProjectileData.m_AttachToBoat = false;
	}

	public override void OnHit_Target(PlayerProjectile playerProjectile)
	{
	}

	public override void OnSpawnProjectile(PlayerProjectile playerProjectile)
	{
		if (playerProjectile.m_ProjectileData.m_IsFacingRight)
		{
			playerProjectile.Rotation = UtilityFunction.GetAngleFromVector2(-playerProjectile.m_Velocity);
		}
		else
		{
			playerProjectile.Rotation = UtilityFunction.GetAngleFromVector2(playerProjectile.m_Velocity);
		}
	}
}
