using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.WaterSplashes;

internal class WaterSplashData
{
	public enum SPRITE
	{
		NIGHT_STAGNANT_LOOP_BACK,
		NIGHT_STAGNANT_LOOP_MIDDLE,
		NIGHT_STAGNANT_LOOP_FRONT
	}

	private class RectTexturePair
	{
		public Rectangle rect;

		public Texture2D texture;

		public RectTexturePair(Rectangle _rect, Texture2D _tex)
		{
			rect = _rect;
			texture = _tex;
		}
	}

	private static Dictionary<SPRITE, RectTexturePair> dDrawData = null;

	private static void Init()
	{
		dDrawData = new Dictionary<SPRITE, RectTexturePair>
		{
			{
				SPRITE.NIGHT_STAGNANT_LOOP_BACK,
				new RectTexturePair(new Rectangle(339, 12, 42, 3), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_STAGNANT_LOOP_MIDDLE,
				new RectTexturePair(new Rectangle(469, 54, 32, 3), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_STAGNANT_LOOP_FRONT,
				new RectTexturePair(new Rectangle(339, 16, 47, 3), AssetContainer.SpriteSheet2)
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
}
