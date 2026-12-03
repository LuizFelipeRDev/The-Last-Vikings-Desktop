using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.WaterSplashSystem;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.PlayerProjectileSystem;

internal class ProjectileBehavior_CannonBall : ProjectileBehavior
{
	private ContrailEmitter m_ContrailEmitter = new ContrailEmitter();

	public ProjectileBehavior_CannonBall()
	{
		m_FadeOutTime = 2f;
	}

	public override void UpdateBehavior(float deltaTime, PlayerProjectile playerProjectile, Vector2 boatLocation)
	{
		playerProjectile.m_Velocity += deltaTime * playerProjectile.m_Acceleration;
		if (playerProjectile.m_Velocity.X < 0f)
		{
			playerProjectile.m_Velocity.X = 0f;
			playerProjectile.m_Acceleration.X = 0f;
		}
		playerProjectile.vLocation += deltaTime * playerProjectile.m_Velocity;
		playerProjectile.Rotation += playerProjectile.m_ProjectileData.m_RotationSpeed * deltaTime;
		float angleFromVector = UtilityFunction.GetAngleFromVector2(playerProjectile.m_Velocity);
		m_ContrailEmitter.UpdateContrailEmitter(deltaTime, playerProjectile.vLocation + boatLocation, angleFromVector);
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
		playerProjectile.m_Acceleration.X = 0f - playerProjectile.m_Velocity.X;
		playerProjectile.m_Acceleration.Y = playerProjectile.m_Velocity.Y;
		playerProjectile.m_ProjectileData.m_RotationSpeed *= 0.0125f;
		playerProjectile.m_ProjectileData.m_AttachToBoat = false;
	}

	public override void OnHit_Target(PlayerProjectile playerProjectile)
	{
	}

	public override void OnSpawnProjectile(PlayerProjectile playerProjectile)
	{
		m_ContrailEmitter.LoadContrailEmitterData(playerProjectile.m_ContrailEmitterData);
	}
}
