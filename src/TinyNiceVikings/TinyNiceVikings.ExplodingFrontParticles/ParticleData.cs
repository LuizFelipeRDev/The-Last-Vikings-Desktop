using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Icons;

namespace TinyNiceVikings.ExplodingFrontParticles;

internal class ParticleData
{
	public enum SPRITE
	{
		COIN,
		WOOD,
		CLOTH,
		NAILS,
		ROPE
	}

	public class RectTextureData
	{
		public Rectangle rect;

		public Texture2D texture;

		public int frameCount;

		public float frameInterval;

		public RectTextureData(Rectangle _rect, Texture2D _tex, int _frameCount, float _frameInterval)
		{
			rect = _rect;
			texture = _tex;
			frameCount = _frameCount;
			frameInterval = _frameInterval;
		}
	}

	private static Dictionary<SPRITE, RectTextureData> dDrawData = null;

	private static void Init()
	{
		dDrawData = new Dictionary<SPRITE, RectTextureData>
		{
			{
				SPRITE.COIN,
				new RectTextureData(new Rectangle(271, 15, 9, 8), AssetContainer.UISheet, 6, 0.1f)
			},
			{
				SPRITE.WOOD,
				new RectTextureData(IconData.GetRectange(IconData.SPRITE.WOOD_SMALL), AssetContainer.UISheet, 1, 1f)
			},
			{
				SPRITE.CLOTH,
				new RectTextureData(IconData.GetRectange(IconData.SPRITE.CLOTH_SMALL), AssetContainer.UISheet, 1, 1f)
			},
			{
				SPRITE.NAILS,
				new RectTextureData(IconData.GetRectange(IconData.SPRITE.NAIL_SMALL), AssetContainer.UISheet, 1, 1f)
			},
			{
				SPRITE.ROPE,
				new RectTextureData(IconData.GetRectange(IconData.SPRITE.ROPE_SMALL), AssetContainer.UISheet, 1, 1f)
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

	public static RectTextureData GetData(SPRITE type)
	{
		if (dDrawData == null)
		{
			Init();
		}
		return dDrawData[type];
	}
}
