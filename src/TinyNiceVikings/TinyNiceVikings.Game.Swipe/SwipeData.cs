using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.Swipe;

internal class SwipeData
{
	public enum SPRITE
	{
		PEDAL,
		HAND,
		ARROW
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
		dDrawData = new Dictionary<SPRITE, RectTexturePair>();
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
