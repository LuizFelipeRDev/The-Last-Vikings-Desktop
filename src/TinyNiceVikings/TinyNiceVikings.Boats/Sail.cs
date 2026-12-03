using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Boats;

internal class Sail : GameObject
{
	public Sail(BoatType boattype, float Xpos)
	{
		DrawRect = BoatData.GetSailRect(boattype, SailIsPuffedOut: false, ref DrawOrigin);
		scale = SceneData.PixelScale;
		vLocation = new Vector2(Xpos, 0f);
		vLocation.X = (int)vLocation.X;
	}

	public void UpdateSail(float DeltaTime)
	{
	}

	public void DrawSail(SpriteBatch pointspritebatch, Vector2 BoatPosition)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.BoatSpriteSheet, vLocation + BoatPosition, scale * 1.05f, 0f);
	}
}
