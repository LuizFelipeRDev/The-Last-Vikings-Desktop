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

	internal static Rectangle GetFocusScreenRect()
	{
		float zDepth = SceneData.ZDepthOfFrontTrees;
		Vector2 horizonOffset = Sengine.ZoomOrigin - Sengine.ReferenceScreenRes * 0.5f;
		horizonOffset *= zDepth / (1f - zDepth);
		Vector2 anchor = RenderMath.TranslateWorldOffsetDistanceToScreenSpace(BoatHouseLocation + horizonOffset, 1f - zDepth);
		float scale = SceneData.PixelScale;
		Vector2 drawOrigin = new Vector2((float)BoatHouseRect.Width * 0.5f, BoatHouseRect.Height);
		return new Rectangle((int)(anchor.X - drawOrigin.X * scale), (int)(anchor.Y - drawOrigin.Y * scale), (int)((float)BoatHouseRect.Width * scale), (int)((float)BoatHouseRect.Height * scale));
	}

	public void DrawBoatyardHouse(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
