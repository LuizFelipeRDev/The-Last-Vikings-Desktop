using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.RowBar.DrawableBar;

internal class DrawableBarBackground : GameObject
{
	internal static Vector2 BarCentre;

	internal static int BarWidth;

	internal static int BarHeight;

	internal static float BarScale;

	private static GameObject FlipPiece;

	public DrawableBarBackground()
	{
		DrawRect = new Rectangle(0, 324, 205, 28);
		SetDrawOriginToCentre();
		scale = SceneData.PixelScale;
		vLocation.Y += 13f;
		DrawOrigin.X = 0f;
		BarCentre = new Vector2(512f, vLocation.Y);
		BarWidth = DrawRect.Width;
		BarHeight = DrawRect.Height;
		BarScale = scale;
		if (FlipPiece == null)
		{
			FlipPiece = new GameObject();
			FlipPiece.DrawRect = new Rectangle(DrawRect.X, DrawRect.Y, 6, DrawRect.Height);
		}
		FlipPiece.scale = scale;
		FlipPiece.vLocation = vLocation;
		FlipPiece.vLocation.X += scale * (float)DrawRect.Width;
		FlipPiece.SetDrawOriginToCentre();
		FlipPiece.DrawOrigin.X = 0f;
	}

	public void SetZone(float StartPoint)
	{
		vLocation.X = StartPoint - 5f * scale;
	}

	public void DoMiss()
	{
		SetColours(TargetColoursOnly: false, 0.3f, 1f, 0f, 0f, 1f, 1f, 1f);
	}

	public void UpdateDrawableBarBackground(float DeltaTime)
	{
		UpdateColours(DeltaTime);
	}

	public void DrawDrawableBarBackground(SpriteBatch pointspritebatch, Vector2 Offset, bool IsLandBattle)
	{
		if (IsLandBattle)
		{
			FlipPiece.Draw(pointspritebatch, AssetContainer.UISheet, Offset, new Vector2(0f - scale, scale));
		}
		Draw(pointspritebatch, AssetContainer.UISheet, Offset, new Vector2(scale, scale));
	}
}
