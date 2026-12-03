using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.GameBoat.WaterSplash;

internal class WaterSplashData
{
	public enum SPRITE
	{
		CONSTANT_LOOP_BACK,
		CONSTANT_LOOP_MIDDLE,
		CONSTANT_LOOP_FRONT,
		CONSTANT_TO_BOOST_BACK,
		CONSTANT_TO_BOOST_MIDDLE,
		CONSTANT_TO_BOOST_FRONT,
		CONSTANT_TO_STAGNANT_BACK,
		CONSTANT_TO_STAGNANT_MIDDLE,
		CONSTANT_TO_STAGNANT_FRONT,
		STAGNANT_LOOP_BACK,
		STAGNANT_LOOP_MIDDLE,
		STAGNANT_LOOP_FRONT,
		BOOST_LOOP_BACK,
		BOOST_LOOP_MIDDLE,
		BOOST_LOOP_FRONT,
		BOOST_TO_CONSTANT_BACK,
		BOOST_TO_CONSTANT_MIDDLE,
		BOOST_TO_CONSTANT_FRONT,
		NIGHT_CONSTANT_LOOP_BACK,
		NIGHT_CONSTANT_LOOP_MIDDLE,
		NIGHT_CONSTANT_LOOP_FRONT,
		NIGHT_CONSTANT_TO_BOOST_BACK,
		NIGHT_CONSTANT_TO_BOOST_MIDDLE,
		NIGHT_CONSTANT_TO_BOOST_FRONT,
		NIGHT_CONSTANT_TO_STAGNANT_BACK,
		NIGHT_CONSTANT_TO_STAGNANT_MIDDLE,
		NIGHT_CONSTANT_TO_STAGNANT_FRONT,
		NIGHT_STAGNANT_LOOP_BACK,
		NIGHT_STAGNANT_LOOP_MIDDLE,
		NIGHT_STAGNANT_LOOP_FRONT,
		NIGHT_BOOST_LOOP_BACK,
		NIGHT_BOOST_LOOP_MIDDLE,
		NIGHT_BOOST_LOOP_FRONT,
		NIGHT_BOOST_TO_CONSTANT_BACK,
		NIGHT_BOOST_TO_CONSTANT_MIDDLE,
		NIGHT_BOOST_TO_CONSTANT_FRONT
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
				SPRITE.CONSTANT_LOOP_BACK,
				new RectTexturePair(new Rectangle(129, 767, 25, 10), AssetContainer.vikingIslands)
			},
			{
				SPRITE.CONSTANT_LOOP_MIDDLE,
				new RectTexturePair(new Rectangle(259, 767, 32, 10), AssetContainer.vikingIslands)
			},
			{
				SPRITE.CONSTANT_LOOP_FRONT,
				new RectTexturePair(new Rectangle(424, 767, 24, 10), AssetContainer.vikingIslands)
			},
			{
				SPRITE.CONSTANT_TO_BOOST_BACK,
				new RectTexturePair(new Rectangle(129, 778, 25, 21), AssetContainer.vikingIslands)
			},
			{
				SPRITE.CONSTANT_TO_BOOST_MIDDLE,
				new RectTexturePair(new Rectangle(259, 778, 32, 21), AssetContainer.vikingIslands)
			},
			{
				SPRITE.CONSTANT_TO_BOOST_FRONT,
				new RectTexturePair(new Rectangle(424, 778, 24, 21), AssetContainer.vikingIslands)
			},
			{
				SPRITE.BOOST_LOOP_BACK,
				new RectTexturePair(new Rectangle(129, 800, 25, 21), AssetContainer.vikingIslands)
			},
			{
				SPRITE.BOOST_LOOP_MIDDLE,
				new RectTexturePair(new Rectangle(259, 800, 32, 21), AssetContainer.vikingIslands)
			},
			{
				SPRITE.BOOST_LOOP_FRONT,
				new RectTexturePair(new Rectangle(424, 800, 24, 21), AssetContainer.vikingIslands)
			},
			{
				SPRITE.BOOST_TO_CONSTANT_BACK,
				new RectTexturePair(new Rectangle(129, 822, 25, 21), AssetContainer.vikingIslands)
			},
			{
				SPRITE.BOOST_TO_CONSTANT_MIDDLE,
				new RectTexturePair(new Rectangle(259, 822, 32, 21), AssetContainer.vikingIslands)
			},
			{
				SPRITE.BOOST_TO_CONSTANT_FRONT,
				new RectTexturePair(new Rectangle(424, 822, 24, 21), AssetContainer.vikingIslands)
			},
			{
				SPRITE.CONSTANT_TO_STAGNANT_BACK,
				new RectTexturePair(new Rectangle(129, 844, 25, 10), AssetContainer.vikingIslands)
			},
			{
				SPRITE.CONSTANT_TO_STAGNANT_MIDDLE,
				new RectTexturePair(new Rectangle(259, 844, 32, 10), AssetContainer.vikingIslands)
			},
			{
				SPRITE.CONSTANT_TO_STAGNANT_FRONT,
				new RectTexturePair(new Rectangle(424, 844, 24, 10), AssetContainer.vikingIslands)
			},
			{
				SPRITE.STAGNANT_LOOP_BACK,
				new RectTexturePair(new Rectangle(129, 752, 25, 3), AssetContainer.vikingIslands)
			},
			{
				SPRITE.STAGNANT_LOOP_MIDDLE,
				new RectTexturePair(new Rectangle(259, 752, 32, 3), AssetContainer.vikingIslands)
			},
			{
				SPRITE.STAGNANT_LOOP_FRONT,
				new RectTexturePair(new Rectangle(424, 752, 24, 3), AssetContainer.vikingIslands)
			},
			{
				SPRITE.NIGHT_CONSTANT_LOOP_BACK,
				new RectTexturePair(new Rectangle(339, 69, 25, 10), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_CONSTANT_LOOP_MIDDLE,
				new RectTexturePair(new Rectangle(469, 69, 32, 10), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_CONSTANT_LOOP_FRONT,
				new RectTexturePair(new Rectangle(634, 69, 24, 10), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_CONSTANT_TO_BOOST_BACK,
				new RectTexturePair(new Rectangle(339, 80, 25, 21), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_CONSTANT_TO_BOOST_MIDDLE,
				new RectTexturePair(new Rectangle(469, 80, 32, 21), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_CONSTANT_TO_BOOST_FRONT,
				new RectTexturePair(new Rectangle(634, 80, 24, 21), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_BOOST_LOOP_BACK,
				new RectTexturePair(new Rectangle(339, 102, 25, 21), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_BOOST_LOOP_MIDDLE,
				new RectTexturePair(new Rectangle(469, 102, 32, 21), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_BOOST_LOOP_FRONT,
				new RectTexturePair(new Rectangle(634, 102, 24, 21), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_BOOST_TO_CONSTANT_BACK,
				new RectTexturePair(new Rectangle(339, 124, 25, 21), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_BOOST_TO_CONSTANT_MIDDLE,
				new RectTexturePair(new Rectangle(469, 124, 32, 21), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_BOOST_TO_CONSTANT_FRONT,
				new RectTexturePair(new Rectangle(634, 124, 24, 21), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_CONSTANT_TO_STAGNANT_BACK,
				new RectTexturePair(new Rectangle(339, 146, 25, 10), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_CONSTANT_TO_STAGNANT_MIDDLE,
				new RectTexturePair(new Rectangle(469, 146, 32, 10), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_CONSTANT_TO_STAGNANT_FRONT,
				new RectTexturePair(new Rectangle(634, 146, 24, 10), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_STAGNANT_LOOP_BACK,
				new RectTexturePair(new Rectangle(339, 54, 25, 3), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_STAGNANT_LOOP_MIDDLE,
				new RectTexturePair(new Rectangle(469, 54, 32, 3), AssetContainer.SpriteSheet2)
			},
			{
				SPRITE.NIGHT_STAGNANT_LOOP_FRONT,
				new RectTexturePair(new Rectangle(634, 54, 24, 3), AssetContainer.SpriteSheet2)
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
