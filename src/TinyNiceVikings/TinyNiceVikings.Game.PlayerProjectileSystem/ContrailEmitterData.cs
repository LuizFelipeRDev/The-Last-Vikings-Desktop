using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.PlayerProjectileSystem;

internal class ContrailEmitterData
{
	public Vector4 m_TrailColor;

	public float m_EmissionRate;

	public Vector2 m_ScaleVector;

	public Rectangle m_DrawRect = Game1.WHitePixelRect;

	public Texture2D m_Texture = AssetContainer.SpriteSheet2;

	public float m_ParticleLifeTime = 0.5f;

	public bool m_ParticleWillFadeOut;

	public bool m_ParticleWillScaleDown;
}
