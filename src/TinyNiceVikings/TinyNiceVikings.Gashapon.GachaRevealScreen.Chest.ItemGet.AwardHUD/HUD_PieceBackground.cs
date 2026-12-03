using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen.Chest.ItemGet.AwardHUD;

internal class HUD_PieceBackground : GameObject
{
	private GameObject EndPiece;

	private GameObject StripPiece;

	private Vector2 Stripvscale;

	private Vector2 vscale;

	private Vector2 vEndscale;

	public HUD_PieceBackground(Vector3 FrameClr, Vector3 BGClr)
	{
		EndPiece = new GameObject();
		EndPiece.DrawRect = new Rectangle(465, 19, 2, 18);
		vEndscale = new Vector2(3f, 3f);
		EndPiece.scale = 3f;
		EndPiece.SetDrawOriginToCentre();
		EndPiece.DrawOrigin.X = 2f;
		StripPiece = new GameObject();
		StripPiece.DrawRect = new Rectangle(465, 0, 1, 18);
		StripPiece.SetDrawOriginToCentre();
		StripPiece.DrawOrigin.X = 1f;
		Stripvscale = new Vector2(512f, 3f);
		StripPiece.vLocation = new Vector2(-6f, 0f);
		EndPiece.SetAllColours(FrameClr);
		StripPiece.SetAllColours(FrameClr);
		DrawRect = Game1.WHitePixelRect;
		SetDrawOriginToCentre();
		DrawOrigin.X = 1f;
		vscale = new Vector2(512f, 42f);
		vLocation = new Vector2(-6f, 0f);
		SetAllColours(BGClr);
	}

	public void DrawHUD_PieceBackground(SpriteBatch pointspritebatch, Vector2 Position)
	{
		StripPiece.Draw(pointspritebatch, AssetContainer.UISheet, Position, Stripvscale);
		EndPiece.Draw(pointspritebatch, AssetContainer.UISheet, Position, vEndscale);
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Position, vscale);
	}
}
