using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine;

public class GameObjectNineSlice : GameObject
{
	private GameObject[] pieces;

	private float RectSize;

	public GameObjectNineSlice(Rectangle MainRect, int CornerSizeAndEdgeSize, int CenterPieceSize = -1)
	{
		RectSize = CornerSizeAndEdgeSize;
		pieces = new GameObject[9];
		for (int i = 0; i < pieces.Length; i++)
		{
			pieces[i] = new GameObject();
		}
		pieces[0].DrawRect = new Rectangle(MainRect.X, MainRect.Y, CornerSizeAndEdgeSize, CornerSizeAndEdgeSize);
		if (CenterPieceSize == 1)
		{
			pieces[1].DrawRect = new Rectangle(MainRect.X + CornerSizeAndEdgeSize + CornerSizeAndEdgeSize / 2, MainRect.Y, 1, CornerSizeAndEdgeSize);
		}
		else
		{
			pieces[1].DrawRect = new Rectangle(MainRect.X + CornerSizeAndEdgeSize, MainRect.Y, CornerSizeAndEdgeSize, CornerSizeAndEdgeSize);
		}
		pieces[2].DrawRect = new Rectangle(MainRect.X + CornerSizeAndEdgeSize * 2, MainRect.Y, CornerSizeAndEdgeSize, CornerSizeAndEdgeSize);
		if (CenterPieceSize == 1)
		{
			pieces[3].DrawRect = new Rectangle(MainRect.X, MainRect.Y + CornerSizeAndEdgeSize / 2, CornerSizeAndEdgeSize, CenterPieceSize);
		}
		else
		{
			pieces[3].DrawRect = new Rectangle(MainRect.X, MainRect.Y + CornerSizeAndEdgeSize, CornerSizeAndEdgeSize, CornerSizeAndEdgeSize);
		}
		pieces[4].DrawRect = new Rectangle(MainRect.X + CornerSizeAndEdgeSize, MainRect.Y + CornerSizeAndEdgeSize, CornerSizeAndEdgeSize, CornerSizeAndEdgeSize);
		if (CenterPieceSize == 1)
		{
			pieces[5].DrawRect = new Rectangle(MainRect.X + CornerSizeAndEdgeSize * 2, MainRect.Y + CornerSizeAndEdgeSize / 2, CornerSizeAndEdgeSize, CenterPieceSize);
		}
		else
		{
			pieces[5].DrawRect = new Rectangle(MainRect.X + CornerSizeAndEdgeSize * 2, MainRect.Y + CornerSizeAndEdgeSize, CornerSizeAndEdgeSize, CornerSizeAndEdgeSize);
		}
		pieces[6].DrawRect = new Rectangle(MainRect.X, MainRect.Y + CornerSizeAndEdgeSize * 2, CornerSizeAndEdgeSize, CornerSizeAndEdgeSize);
		if (CenterPieceSize == 1)
		{
			pieces[7].DrawRect = new Rectangle(MainRect.X + CornerSizeAndEdgeSize + CornerSizeAndEdgeSize / 2, MainRect.Y + CornerSizeAndEdgeSize * 2, 1, CornerSizeAndEdgeSize);
		}
		else
		{
			pieces[7].DrawRect = new Rectangle(MainRect.X + CornerSizeAndEdgeSize, MainRect.Y + CornerSizeAndEdgeSize * 2, CornerSizeAndEdgeSize, CornerSizeAndEdgeSize);
		}
		pieces[8].DrawRect = new Rectangle(MainRect.X + CornerSizeAndEdgeSize * 2, MainRect.Y + CornerSizeAndEdgeSize * 2, CornerSizeAndEdgeSize, CornerSizeAndEdgeSize);
		pieces[2].SetDrawOriginToPoint(DrawOriginPosition.TopRight);
		pieces[5].SetDrawOriginToPoint(DrawOriginPosition.TopRight);
		pieces[6].SetDrawOriginToPoint(DrawOriginPosition.BottomLeft);
		pieces[7].SetDrawOriginToPoint(DrawOriginPosition.BottomLeft);
		pieces[8].SetDrawOriginToPoint(DrawOriginPosition.BottomRight);
		pieces[4].SetDrawOriginToCentre();
	}

	public void OverrideRectangle(NineSlices sliceType, Rectangle rectangle)
	{
		pieces[(int)sliceType].DrawRect = rectangle;
	}

	public void DrawGameObjectNineSlice(SpriteBatch spritebatch, Texture2D SpriteSheet, Vector2 Offset, Vector2 TotalScale)
	{
		Offset += vLocation;
		float num = 1f;
		if (!Orientation.IsLandscape)
		{
			num = Sengine.BaseUpwardsDifferentialBetweenRotations;
		}
		for (int i = 0; i < pieces.Length; i++)
		{
			pieces[i].scale = scale * num;
			pieces[i].fRed = fRed;
			pieces[i].fBlue = fBlue;
			pieces[i].fGreen = fGreen;
			pieces[i].fAlpha = fAlpha;
		}
		float y = Sengine.ScreenRatioUpwardsMultiplier.Y;
		float num2 = 1f;
		float num3 = 1f;
		float num4 = scale * (float)pieces[0].DrawRect.Width;
		float x = (TotalScale.X - num4 * 2f) / (float)pieces[1].DrawRect.Width;
		if (!Orientation.IsLandscape)
		{
			y = Sengine.Portrait_ScreenRationReductionMultiplier.Y;
			num2 = Sengine.Portrait_ScreenRatioUpwardsMultiplier.Y;
			x = pieces[1].DrawRect.Width;
			x = (TotalScale.X - num4 * Sengine.ScreenRatioUpwardsMultiplier.Y * 2f * Sengine.DifferenceInXWidthWhenInPortrait_ReductionMultiplierEquivilant) / x;
		}
		pieces[0].Draw(spritebatch, SpriteSheet, Offset + TotalScale * -0.5f);
		if (!Orientation.IsLandscape)
		{
			pieces[1].SetDrawOriginToPoint(DrawOriginPosition.CentreTop);
			pieces[1].Draw(spritebatch, SpriteSheet, Offset + new Vector2(0f, TotalScale.Y * -0.5f), new Vector2(x, scale * Sengine.DifferenceInXWidthWhenInPortrait_ReductionMultiplierEquivilant));
		}
		else
		{
			pieces[1].Draw(spritebatch, SpriteSheet, Offset + TotalScale * -0.5f + new Vector2(num4, 0f), new Vector2(x, scale * y));
		}
		pieces[2].Draw(spritebatch, SpriteSheet, Offset + TotalScale * new Vector2(0.5f, -0.5f));
		float y2 = TotalScale.Y * -0.5f + num4 * y;
		float num5 = (TotalScale.Y - num4 * 2f * y) / (RectSize * y) * y;
		if (num5 > 0f)
		{
			float y3 = (TotalScale.Y - num4 * 2f * y) / ((float)pieces[3].DrawRect.Height * y) * y;
			pieces[3].Draw(spritebatch, SpriteSheet, Offset + new Vector2(TotalScale.X * -0.5f, y2), new Vector2(scale * num, y3));
			pieces[4].Draw(spritebatch, SpriteSheet, Offset, new Vector2((TotalScale.X - num4 * 2f) / RectSize, num5));
			pieces[5].Draw(spritebatch, SpriteSheet, Offset + new Vector2(TotalScale.X * 0.5f, y2), new Vector2(scale * num, y3));
		}
		if (!Orientation.IsLandscape)
		{
			pieces[7].SetDrawOriginToPoint(DrawOriginPosition.CentreBottom);
			pieces[7].Draw(spritebatch, SpriteSheet, Offset + new Vector2(0f, TotalScale.Y * 0.5f), new Vector2(x, scale * Sengine.DifferenceInXWidthWhenInPortrait_ReductionMultiplierEquivilant));
		}
		else
		{
			pieces[7].Draw(spritebatch, SpriteSheet, Offset + (new Vector2(TotalScale.X * -0.5f, TotalScale.Y * 0.5f) + new Vector2(num4, 0f)), new Vector2(x, scale * Sengine.ScreenRatioUpwardsMultiplier.Y));
		}
		pieces[6].Draw(spritebatch, SpriteSheet, Offset + new Vector2(TotalScale.X * -0.5f, TotalScale.Y * 0.5f));
		pieces[8].Draw(spritebatch, SpriteSheet, Offset + new Vector2(TotalScale.X * 0.5f, TotalScale.Y * 0.5f));
	}
}
