using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.EnemyAttacks;

internal class ObjectData
{
	public Rectangle m_DrawRect;

	public Vector4 m_Color;

	public int m_AnimationFrameCount;

	public float m_MinAnimationFrameRate;

	public float m_MaxAnimationFrameRate;

	public Texture2D m_TextureReference = AssetContainer.SpriteSheet2;

	public float Alpha
	{
		get
		{
			return m_Color.W;
		}
		set
		{
			m_Color.W = value;
		}
	}

	public ObjectData(Rectangle drawRect, Vector4 color, int animationFrameCount, float minAnimationFrameRate, float maxAnimationFrameRate, Texture2D _Texture)
	{
		m_TextureReference = _Texture;
		m_DrawRect = drawRect;
		m_Color = color;
		m_AnimationFrameCount = animationFrameCount;
		m_MinAnimationFrameRate = minAnimationFrameRate;
		m_MaxAnimationFrameRate = maxAnimationFrameRate;
	}
}
