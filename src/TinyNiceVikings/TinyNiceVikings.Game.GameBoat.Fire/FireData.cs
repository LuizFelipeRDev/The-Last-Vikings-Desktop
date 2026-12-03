using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.GameBoat.Fire;

internal class FireData
{
	public enum SPRITE
	{
		FIRE_HIT,
		FIRE
	}

	public class RectTexturePair
	{
		public Rectangle rect;

		public Texture2D texture;

		public int frameCount;

		public float frameInterval;

		public RectTexturePair(Rectangle _rect, Texture2D _tex, int _frameCount, float _frameInterval)
		{
			rect = _rect;
			texture = _tex;
			frameCount = _frameCount;
			frameInterval = _frameInterval;
		}
	}

	private static Dictionary<SPRITE, RectTexturePair> dDrawData = null;

	private static void Init()
	{
		dDrawData = new Dictionary<SPRITE, RectTexturePair>
		{
			{
				SPRITE.FIRE_HIT,
				new RectTexturePair(new Rectangle(754, 364, 26, 34), AssetContainer.SpriteSheet2, 10, 0.1f)
			},
			{
				SPRITE.FIRE,
				new RectTexturePair(new Rectangle(844, 324, 12, 39), AssetContainer.SpriteSheet2, 5, 0.1f)
			}
		};
	}

	public static Rectangle GetRectange(SPRITE type)
	{
		if (dDrawData == null)
		{
			Init();
		}
		return dDrawData[type].rect;
	}

	public static Texture2D GetTexture(SPRITE type)
	{
		if (dDrawData == null)
		{
			Init();
		}
		return dDrawData[type].texture;
	}

	public static RectTexturePair GetData(SPRITE type)
	{
		if (dDrawData == null)
		{
			Init();
		}
		return dDrawData[type];
	}
}
