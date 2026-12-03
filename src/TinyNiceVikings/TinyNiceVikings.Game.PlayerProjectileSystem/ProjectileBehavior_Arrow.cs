using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.WaterSplashSystem;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.PlayerProjectileSystem;

internal class ProjectileBehavior_Arrow : ProjectileBehavior
{
	private ContrailEmitter m_ContrailEmitter = new ContrailEmitter();

	private bool m_FirstTimeCalculatingAngle = true;

	private bool m_AllowSpinTakeOverOnce = false;

	private const float m_ArrowFeatherDisplacment = 12f;

	public ProjectileBehavior_Arrow()
	{
		m_FadeOutTime = 2f;
	}

	public override void UpdateBehavior(float deltaTime, PlayerProjectile playerProjectile, Vector2 boatLocation)
	{
		playerProjectile.m_Velocity += deltaTime * playerProjectile.m_Acceleration;
		playerProjectile.vLocation += deltaTime * playerProjectile.m_Velocity;
		float num = 0f;
		if (UtilityFunction.CheckFlagExist(playerProjectile.m_Flag, 4u))
		{
			UtilityFunction.RotateAngle(ref playerProjectile.Rotation, playerProjectile.m_ProjectileData.m_RotationSpeed * deltaTime);
		}
		if (UtilityFunction.CheckFlagExist(playerProjectile.m_Flag, 1u) || UtilityFunction.CheckFlagExist(playerProjectile.m_Flag, 2u))
		{
			num = UtilityFunction.GetAngleFromVector2(playerProjectile.m_Velocity);
			Vector2 vector = -1f * playerProjectile.m_Velocity;
			vector.Normalize();
			vector *= 12f * SceneData.PixelScale;
			playerProjectile.Rotation = num;
			m_ContrailEmitter.UpdateContrailEmitter(deltaTime, playerProjectile.vLocation + boatLocation + vector, num);
		}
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
		playerProjectile.m_Acceleration = Vector2.Zero;
		playerProjectile.m_ProjectileData.m_AttachToBoat = false;
	}

	public override void OnHit_Target(PlayerProjectile playerProjectile)
	{
	}

	public override void OnSpawnProjectile(PlayerProjectile playerProjectile)
	{
		m_ContrailEmitter.LoadContrailEmitterData(playerProjectile.m_ContrailEmitterData);
		playerProjectile.m_ProjectileData.m_IsFacingRight = true;
	}
}
