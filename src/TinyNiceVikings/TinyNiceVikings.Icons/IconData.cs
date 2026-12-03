using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Icons;

internal class IconData
{
	public enum SPRITE
	{
		HACKSILVER,
		HACKSILVER_NUMEROUS,
		HACKSILVER_BIG_BAG,
		HACKSILVER_SMALL,
		BUY_HACKSILVER,
		BUY_GOLD,
		COINS,
		MORE_COINS,
		ONE_GOLD,
		GOLD_SACK,
		FACEBOOK,
		WOOD,
		CLOTH,
		NAIL,
		ROPE,
		WOOD_SMALL,
		CLOTH_SMALL,
		NAIL_SMALL,
		ROPE_SMALL,
		GREEN_HAMMER,
		FIRSTTIMEBUYERSPACKZERO,
		NONE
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
				SPRITE.HACKSILVER,
				new RectTexturePair(new Rectangle(329, 0, 12, 12), AssetContainer.UISheet)
			},
			{
				SPRITE.HACKSILVER_NUMEROUS,
				new RectTexturePair(new Rectangle(353, 0, 20, 17), AssetContainer.UISheet)
			},
			{
				SPRITE.HACKSILVER_BIG_BAG,
				new RectTexturePair(new Rectangle(374, 0, 22, 17), AssetContainer.UISheet)
			},
			{
				SPRITE.HACKSILVER_SMALL,
				new RectTexturePair(new Rectangle(988, 684, 7, 7), AssetContainer.UISheet)
			},
			{
				SPRITE.BUY_HACKSILVER,
				new RectTexturePair(new Rectangle(397, 0, 19, 12), AssetContainer.UISheet)
			},
			{
				SPRITE.BUY_GOLD,
				new RectTexturePair(new Rectangle(397, 12, 16, 9), AssetContainer.UISheet)
			},
			{
				SPRITE.COINS,
				new RectTexturePair(new Rectangle(922, 675, 9, 6), AssetContainer.UISheet)
			},
			{
				SPRITE.MORE_COINS,
				new RectTexturePair(new Rectangle(287, 0, 9, 14), AssetContainer.UISheet)
			},
			{
				SPRITE.ONE_GOLD,
				new RectTexturePair(new Rectangle(297, 0, 12, 12), AssetContainer.UISheet)
			},
			{
				SPRITE.GOLD_SACK,
				new RectTexturePair(new Rectangle(271, 0, 12, 13), AssetContainer.UISheet)
			},
			{
				SPRITE.FACEBOOK,
				new RectTexturePair(new Rectangle(102, 124, 25, 25), AssetContainer.UISheet)
			},
			{
				SPRITE.WOOD,
				new RectTexturePair(new Rectangle(234, 52, 20, 10), AssetContainer.UISheet)
			},
			{
				SPRITE.CLOTH,
				new RectTexturePair(new Rectangle(213, 52, 20, 12), AssetContainer.UISheet)
			},
			{
				SPRITE.NAIL,
				new RectTexturePair(new Rectangle(200, 51, 12, 12), AssetContainer.UISheet)
			},
			{
				SPRITE.ROPE,
				new RectTexturePair(new Rectangle(197, 66, 15, 13), AssetContainer.UISheet)
			},
			{
				SPRITE.WOOD_SMALL,
				new RectTexturePair(new Rectangle(957, 657, 10, 5), AssetContainer.UISheet)
			},
			{
				SPRITE.CLOTH_SMALL,
				new RectTexturePair(new Rectangle(957, 663, 10, 6), AssetContainer.UISheet)
			},
			{
				SPRITE.NAIL_SMALL,
				new RectTexturePair(new Rectangle(957, 670, 6, 6), AssetContainer.UISheet)
			},
			{
				SPRITE.ROPE_SMALL,
				new RectTexturePair(new Rectangle(957, 677, 8, 6), AssetContainer.UISheet)
			},
			{
				SPRITE.GREEN_HAMMER,
				new RectTexturePair(new Rectangle(971, 762, 15, 13), AssetContainer.UISheet)
			},
			{
				SPRITE.FIRSTTIMEBUYERSPACKZERO,
				new RectTexturePair(new Rectangle(474, 0, 33, 31), AssetContainer.UISheet)
			}
		};
		if (FlagSettings.BlockConvertingCurrenyToGold)
		{
			dDrawData[SPRITE.BUY_GOLD].rect = new Rectangle(0, 30, 1, 1);
		}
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

	public static GameObject MakeIcon(SPRITE type)
	{
		GameObject gameObject = new GameObject();
		gameObject.DrawRect = GetRectange(type);
		gameObject.SetDrawOriginToCentre();
		return gameObject;
	}
}
