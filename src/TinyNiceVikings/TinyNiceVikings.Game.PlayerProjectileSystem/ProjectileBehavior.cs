using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.PlayerProjectileSystem;

internal abstract class ProjectileBehavior
{
	public float m_FadeOutTime = 2f;

	public abstract void OnSpawnProjectile(PlayerProjectile playerProjectile);

	public abstract void UpdateBehavior(float deltaTime, PlayerProjectile playerProjectile, Vector2 boatLocation);

	public abstract void DrawBehavior(SpriteBatch pointspritebatch, PlayerProjectile playerProjectile, Vector2 boatLocation);

	public abstract void OnHit_Ocean(PlayerProjectile playerProjectile);

	public abstract void OnHit_Target(PlayerProjectile playerProjectile);
}
