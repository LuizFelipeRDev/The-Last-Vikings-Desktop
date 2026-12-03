using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Adverts_Custom.AdWorld;

internal class Advert_Floor : GameObject
{
	private GameObject floorblock;

	private Vector2 Size;

	public Advert_Floor(AD_WORLD_FLOOR adworldfloor, bool IsGrass)
	{
		DrawRect = GetFloorRect(adworldfloor);
		scale = Advert_CustomManager.AdverScale;
		vLocation.Y = Advert_CustomManager.FloorHeightForAdvertWorld;
		floorblock = new GameObject();
		floorblock.DrawRect = Game1.WHitePixelRect;
		floorblock.SetAllColours(0f, 0f, 0f);
		Size = new Vector2(1024f, Sengine.ReferenceScreenRes.Y - Advert_CustomManager.FloorHeightForAdvertWorld);
		floorblock.vLocation = new Vector2(0f, Advert_CustomManager.FloorHeightForAdvertWorld + 1f);
		if (adworldfloor == AD_WORLD_FLOOR.PortSide && !IsGrass)
		{
			DrawOrigin.Y = 34f;
		}
		if (IsGrass)
		{
			DrawRect = new Rectangle(231, 35, 112, 11);
			DrawRect.Y = 3;
		}
	}

	public void DrawAdvert_Floor(SpriteBatch pointspritebatch)
	{
		floorblock.Draw(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero, Size);
		float num;
		for (num = 0f; num < Sengine.ReferenceScreenRes.X; num -= 0.5f)
		{
			Draw(pointspritebatch, AssetContainer.AdvertSheet, new Vector2(num, 0f));
			num += (float)DrawRect.Width * scale;
		}
	}

	private Rectangle GetFloorRect(AD_WORLD_FLOOR floortype)
	{
		Rectangle result = new Rectangle(1, 0, 143, 20);
		switch (floortype)
		{
		case AD_WORLD_FLOOR.Beach:
			result = new Rectangle(146, 0, 80, 20);
			break;
		case AD_WORLD_FLOOR.Decking:
			result = new Rectangle(390, 0, 80, 20);
			break;
		case AD_WORLD_FLOOR.SandyDirt:
			result = new Rectangle(228, 0, 64, 20);
			break;
		case AD_WORLD_FLOOR.Soil:
			result = new Rectangle(294, 0, 64, 20);
			break;
		case AD_WORLD_FLOOR.PortSide:
			result = new Rectangle(245, 54, 349, 54);
			break;
		}
		return result;
	}
}
