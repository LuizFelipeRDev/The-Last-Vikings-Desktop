using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Boats;

internal class BoatDecoPiece : GameObject
{
	public BoatDecoPiece(BoatDeco boatdeco, BoatType boattype)
	{
		DrawRect = DecoData.GetDrawRectForDeco(boatdeco.decoType);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation = boatdeco.DecoPosition;
		SetAllColours(boatdeco.DecoColour.X, boatdeco.DecoColour.Y, boatdeco.DecoColour.Z);
		vLocation *= scale;
		DrawRect.Height += DecoData.GetTrimForDeco(boatdeco.decoType, boattype);
	}

	public void UpdateBoatDecoPiece(float DeltaTime)
	{
	}

	public void DrawBoatDecoPiece(SpriteBatch pointspritebatch, Vector2 BoatPosition)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.BoatSpriteSheet, vLocation + BoatPosition, scale * 1.05f, 0f);
	}
}
