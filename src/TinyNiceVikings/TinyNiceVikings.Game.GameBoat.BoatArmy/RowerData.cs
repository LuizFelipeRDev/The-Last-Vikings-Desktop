using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.GameBoat.BoatArmy;

internal class RowerData
{
	public enum SPRITE
	{
		OAR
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
		dDrawData = new Dictionary<SPRITE, RectTexturePair> { 
		{
			SPRITE.OAR,
			new RectTexturePair(new Rectangle(1, 798, 35, 16), AssetContainer.SpriteSheet2)
		} };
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
