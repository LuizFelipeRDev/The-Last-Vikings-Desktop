using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.ParticleSystems;

internal class ParticleData
{
	public enum SPRITE
	{
		WOOD_0,
		WOOD_1,
		WOOD_2,
		WOOD_3,
		WOOD_4,
		WOOD_5,
		WOOD_6,
		WOOD_7,
		WOOD_8,
		WOOD_9,
		WOOD_10,
		WOOD_11,
		WOOD_12,
		WOOD_13,
		WOOD_14,
		WOOD_15,
		WOOD_COUNT,
		WATER_TRAIL,
		CHARACTER_WATER_SPLASH
	}

	public class RectTextureData
	{
		public Rectangle rect;

		public Texture2D texture;

		public RectTextureData(Rectangle _rect, Texture2D _tex)
		{
			rect = _rect;
			texture = _tex;
		}
	}

	private static Dictionary<SPRITE, RectTextureData> dDrawData = null;

	private static void Init()
	{
		dDrawData = new Dictionary<SPRITE, RectTextureData>
		{
			{
				SPRITE.WOOD_0,
				new RectTextureData(new Rectangle(132, 815, 8, 10), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.WOOD_1,
				new RectTextureData(new Rectangle(141, 815, 6, 9), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.WOOD_2,
				new RectTextureData(new Rectangle(148, 815, 8, 8), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.WOOD_3,
				new RectTextureData(new Rectangle(156, 815, 10, 13), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.WOOD_4,
				new RectTextureData(new Rectangle(168, 815, 15, 10), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.WOOD_5,
				new RectTextureData(new Rectangle(132, 826, 6, 10), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.WOOD_6,
				new RectTextureData(new Rectangle(139, 826, 10, 7), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.WOOD_7,
				new RectTextureData(new Rectangle(150, 829, 8, 6), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.WOOD_8,
				new RectTextureData(new Rectangle(159, 829, 8, 4), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.WOOD_9,
				new RectTextureData(new Rectangle(168, 826, 10, 8), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.WOOD_10,
				new RectTextureData(new Rectangle(132, 837, 7, 10), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.WOOD_11,
				new RectTextureData(new Rectangle(140, 836, 11, 7), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.WOOD_12,
				new RectTextureData(new Rectangle(152, 836, 10, 10), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.WOOD_13,
				new RectTextureData(new Rectangle(163, 835, 13, 9), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.WOOD_14,
				new RectTextureData(new Rectangle(140, 844, 11, 4), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.WOOD_15,
				new RectTextureData(new Rectangle(132, 848, 8, 8), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.WATER_TRAIL,
				new RectTextureData(Game1.WHitePixelRect, AssetContainer.SpriteSheet)
			},
			{
				SPRITE.CHARACTER_WATER_SPLASH,
				new RectTextureData(new Rectangle(839, 286, 15, 37), AssetContainer.SpriteSheet2)
			}
		};
	}

	public static Rectangle GetRectangle(SPRITE type)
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
