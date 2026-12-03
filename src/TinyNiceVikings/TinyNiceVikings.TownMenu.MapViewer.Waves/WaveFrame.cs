using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.MapViewer.SpecialFrame;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves;

internal class WaveFrame : GameObject
{
	private Vector2 vScale;

	private GameObject TopPiece;

	private GameObject BottomPiece;

	private Vector2 PieceScale;

	public WaveFrame(float WaveHeight)
	{
		DrawRect = Game1.WHitePixelRect;
		vScale = new Vector2(100f, WaveHeight);
		DrawOrigin.Y = 0f;
		vLocation.X = 512f;
		DrawOrigin.X = 0.5f;
		vScale.X = FrameTop.FrameBGScale.X;
		TopPiece = new GameObject();
		TopPiece.DrawRect = new Rectangle(469, 186, 1, 2);
		TopPiece.SetDrawOriginToCentre();
		TopPiece.vLocation.X = 512f;
		BottomPiece = new GameObject();
		BottomPiece.DrawRect = new Rectangle(469, 186, 1, 2);
		BottomPiece.SetDrawOriginToCentre();
		BottomPiece.vLocation.Y = WaveHeight;
		BottomPiece.vLocation.X = 512f;
		float num = 0.8f;
		SetAllColours(27f * num / 255f, 87f * num / 255f, 93f * num / 255f);
		SetAlpha(AlphaTargetOnly: false, 0f, 0.3f, 0.3f);
		PieceScale = new Vector2(vScale.X, SceneData.PixelScale);
	}

	public void DrawWaveFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.X = 0f;
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, vScale);
		TopPiece.Draw(pointspritebatch, AssetContainer.UISheet, Offset, PieceScale);
		BottomPiece.Draw(pointspritebatch, AssetContainer.UISheet, Offset, PieceScale);
	}
}
