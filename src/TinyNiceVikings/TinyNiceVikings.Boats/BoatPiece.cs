using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Boats;

internal class BoatPiece : GameObject
{
	public BoatPiece(BoatPieceType piecetype, ref float XPosition, BoatType boattype)
	{
		scale = SceneData.PixelScale;
		if (piecetype == BoatPieceType.Stern)
		{
			DrawRect = BoatData.GetSternRect(boattype);
		}
		if (piecetype == BoatPieceType.Bow)
		{
			DrawRect = BoatData.GetBowRect(boattype);
		}
		DrawOrigin.Y = DrawRect.Height;
		DrawOrigin.X = DrawRect.Width;
		vLocation.X = XPosition;
		XPosition -= scale * (float)DrawRect.Width;
		switch (boattype)
		{
		case BoatType.BlackHand:
			if (piecetype == BoatPieceType.Bow)
			{
				XPosition += 68f * scale;
			}
			break;
		case BoatType.ThirteenthBoat_Hydra:
			if (piecetype == BoatPieceType.Bow)
			{
				XPosition += 1f * scale;
			}
			break;
		}
	}

	public void UpdateBoatPiece(float DeltaTime)
	{
	}

	public void DrawBoatPiece(SpriteBatch pointspritebatch, Vector2 BoatPosition)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.BoatSpriteSheet, vLocation + BoatPosition, scale * 1.05f, 0f);
	}
}
