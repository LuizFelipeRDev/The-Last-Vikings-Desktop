using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.VillageData;

namespace TinyNiceVikings.TownMenu.World.Sky;

internal class Star : GameObject
{
	public Star(Vector2 _Anchor)
	{
		DrawRect = new Rectangle(56, 0, 13, 13);
		SetDrawOriginToCentre();
		scale = SceneData.PixelScale;
		vLocation = LayerZero.GetStarSpawn();
		SetZDepth((float)Game1.Rnd.Next(9, 10) * 0.1f);
	}

	public void UpdateStar(float DeltaTime)
	{
	}

	public void DrawStar(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: true);
	}
}
