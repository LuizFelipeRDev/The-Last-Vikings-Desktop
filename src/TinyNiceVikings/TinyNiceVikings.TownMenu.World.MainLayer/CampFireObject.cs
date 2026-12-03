using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class CampFireObject
{
	private AnimatedGameObject cf;

	public CampFireObject(AnimatedGameObject animatedgameobject)
	{
		cf = animatedgameobject;
		cf.scale = SceneData.PixelScale;
		cf.SetDrawOriginToCentre();
		cf.DrawOrigin.Y = cf.DrawRect.Height;
		cf.vLocation.X += 5f * SceneData.PixelScale;
	}

	public void UpdateCampFireObject(float DeltaTime)
	{
		cf.UpdateAnimation(DeltaTime);
		cf.DrawOrigin.Y = cf.DrawRect.Height;
	}

	public void DrawCampfireObject(SpriteBatch pointspritebatch)
	{
		cf.WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet);
	}
}
