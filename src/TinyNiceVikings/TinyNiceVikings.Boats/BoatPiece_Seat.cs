using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Boats;

internal class BoatPiece_Seat : GameObject
{
	private GameObject oarHole;

	private bool hasOarHole = false;

	private bool griffinBoat = false;

	public new Vector2 vLocation = Vector2.Zero;

	public BoatPiece_Seat(ref float Xpos, BoatType boattype)
	{
		vLocation = new Vector2(Xpos, 0f);
		vLocation.X = (int)vLocation.X;
		int numberOfSeatVariants = BoatData.GetNumberOfSeatVariants(boattype);
		DrawRect = BoatData.GetSeatRect(boattype, Game1.Rnd.Next(0, numberOfSeatVariants));
		scale = SceneData.PixelScale;
		Xpos -= (float)DrawRect.Width * SceneData.PixelScale;
		DrawOrigin.Y = DrawRect.Height;
		DrawOrigin.X = DrawRect.Width;
		if (BoatData.CheckForOarHole(boattype))
		{
			Rectangle rectange = RowerData.GetRectange(RowerData.SPRITE.OAR);
			oarHole = new GameObject();
			oarHole.scale = scale;
			oarHole.DrawRect = new Rectangle(891, 95, 7, 5);
			oarHole.SetDrawOriginToCentre();
			oarHole.DrawOrigin = new Vector2((float)rectange.Width * 0.5f, 0f);
			hasOarHole = true;
		}
		if (boattype == BoatType.FourteenthBoat_Griffin)
		{
			griffinBoat = true;
		}
	}

	public void UPdateBoatPiece_Seat(float DeltaTime)
	{
	}

	public void DrawBoatPiece_Seat(SpriteBatch pointspritebatch, Vector2 BoatPosition)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.BoatSpriteSheet, vLocation + BoatPosition, scale * 1.05f, 0f);
		if (hasOarHole)
		{
			if (!griffinBoat)
			{
				oarHole.WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet2, vLocation + BoatPosition + new Vector2(DrawRect.Width, (float)(-DrawRect.Height) * 2f), scale, 0f);
			}
			else
			{
				oarHole.WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet2, vLocation + BoatPosition + new Vector2(DrawRect.Width, (float)(-DrawRect.Height) * 1.5f), scale, 0f);
			}
		}
	}
}
