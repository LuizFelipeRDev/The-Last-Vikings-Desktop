using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.Game.Tutorial.TeachShooting;

namespace TinyNiceVikings.Game.EnemyAttacks.Projectiles;

internal class TargetCalculator
{
	private Vector2 BoatSeatToHit;

	internal static bool SOmethingCanBeHitWithAProjectile = false;

	internal static bool HasProjectilesToTarget;

	internal static bool HasEnemiesToTarget;

	public void SetUpNewTrajectory(Vector2 BoatSeatPositionInWorldSpace, EnemyProjectile enemyporjectile)
	{
		BoatSeatToHit = BoatSeatPositionInWorldSpace;
		enemyporjectile.DirectionNormalized = BoatSeatPositionInWorldSpace - enemyporjectile.vLocation;
		enemyporjectile.DirectionNormalized.Normalize();
	}

	internal static void SetUpAtStartOfNewGame()
	{
		SOmethingCanBeHitWithAProjectile = false;
		HasProjectilesToTarget = false;
		HasEnemiesToTarget = false;
	}

	public bool UpdateTrajctory(float DeltaTime, EnemyProjectile enemyporjectile, Vector2 BoatPosition)
	{
		bool result = false;
		float num = (BoatSeatToHit - enemyporjectile.vLocation).Length();
		enemyporjectile.vLocation += enemyporjectile.DirectionNormalized * enemyporjectile.Speed * DeltaTime;
		if (enemyporjectile.DirectionNormalized.X < 0f)
		{
			enemyporjectile.Rotation -= enemyporjectile.m_RotationSpeed * DeltaTime;
		}
		else
		{
			enemyporjectile.Rotation += enemyporjectile.m_RotationSpeed * DeltaTime;
		}
		float num2 = (BoatSeatToHit - enemyporjectile.vLocation).Length();
		if (num2 > num)
		{
			result = true;
		}
		if (!enemyporjectile.CanBeHitWithPlayerProjectile)
		{
			Vector2 vector = RenderMath.TranslateWorldSpaceToScreenSpace(BoatPosition + enemyporjectile.vLocation);
			if (vector.Y + ((float)enemyporjectile.DrawRect.Height - enemyporjectile.DrawOrigin.Y) * enemyporjectile.scale > 0f && vector.X < Sengine.ReferenceScreenRes.X)
			{
				enemyporjectile.CanBeHitWithPlayerProjectile = true;
				TeachShootingManager.TargetIsOnScreen = true;
				SOmethingCanBeHitWithAProjectile = true;
			}
		}
		return result;
	}

	internal static void CheckForActiveEnemyProjectiles()
	{
		SOmethingCanBeHitWithAProjectile = false;
	}
}
