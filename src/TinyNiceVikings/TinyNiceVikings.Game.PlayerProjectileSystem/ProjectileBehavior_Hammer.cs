using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.WaterSplashSystem;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.PlayerProjectileSystem;

internal class ProjectileBehavior_Hammer : ProjectileBehavior
{
	private ContrailEmitter m_ContrailEmitter = new ContrailEmitter();

	private bool m_FirstTimeCalculatingAngle = true;

	private bool m_AllowSpinTakeOverOnce = false;

	public ProjectileBehavior_Hammer()
	{
		m_FadeOutTime = 2f;
		m_ContrailEmitter.SetEmitterTexture(AssetContainer.SpriteSheet2);
		m_ContrailEmitter.SetEmitterDrawRect(new Rectangle(928, 63, 15, 15));
	}

	public override void UpdateBehavior(float deltaTime, PlayerProjectile playerProjectile, Vector2 boatLocation)
	{
		playerProjectile.m_Velocity += deltaTime * playerProjectile.m_Acceleration;
		playerProjectile.vLocation += deltaTime * playerProjectile.m_Velocity;
		if (UtilityFunction.CheckFlagExist(playerProjectile.m_Flag, 2u))
		{
			float num = 1f;
			if (!playerProjectile.m_ProjectileData.m_IsFacingRight)
			{
				num = -1f;
			}
			Vector2 lhs = num * UtilityFunction.GetVector2FromAngle(playerProjectile.Rotation);
			float num2 = UtilityFunction.GetAngleBetweenVectors(lhs, playerProjectile.m_Velocity);
			if (lhs.X < 0f)
			{
				num2 *= -1f;
			}
			float num3 = 0.5f;
			playerProjectile.m_ProjectileData.m_RotationSpeed = num2 / num3;
			UtilityFunction.RotateAngle(ref playerProjectile.Rotation, playerProjectile.m_ProjectileData.m_RotationSpeed * deltaTime);
		}
		else
		{
			UtilityFunction.RotateAngle(ref playerProjectile.Rotation, playerProjectile.m_ProjectileData.m_RotationSpeed * deltaTime);
			m_ContrailEmitter.UpdateContrailEmitter(deltaTime, playerProjectile.vLocation + boatLocation, playerProjectile.Rotation);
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
		playerProjectile.m_Acceleration *= 0.5f;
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
