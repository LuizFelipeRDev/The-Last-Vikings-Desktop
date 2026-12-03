using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class BoatyardHouse : GameObject
{
	internal static Vector2 BoatHouseLocation;

	internal static Rectangle BoatHouseRect = new Rectangle(666, 261, 95, 59);

	internal static Vector2 LocationOfBoatYard;

	public BoatyardHouse()
	{
		DrawRect = BoatHouseRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = 2400f;
		BoatHouseLocation = vLocation;
		DrawOrigin.Y = DrawRect.Height;
		SetZDepth(SceneData.ZDepthOfFrontTrees);
		LocationOfBoatYard = vLocation + new Vector2(0f, scale * (float)(-DrawRect.Height));
		RenderMath.SetToHorizonRelativeForOffsetZoomOrigin(ref vLocation, GetZDepth());
	}

	public void UpdateBoatyardHouse(float DeltaTime)
	{
	}

	public void DrawBoatyardHouse(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
