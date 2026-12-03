using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.ReturnFromRaid;

namespace TinyNiceVikings.TownMenu.MapViewer.SpecialFrame;

internal class FrameTop
{
	private GameObject LeftEnd;

	private GameObject Middle;

	private GameObject RightEnd;

	private Vector2 MiddleVscale;

	private static Vector2 BonusPieceVscale;

	private static Vector2 BottomPiecevScale;

	private FrameSides framesides;

	private HeadingForSpecialFrame hesdingforframe;

	internal static Vector2 FrameBGScale;

	internal static GameObject FrameBG;

	private GameObject BonusTopPieceToCoverUpLazynessForScrolling;

	internal static GameObject BottomPiece;

	public float MiddlePieceBottomEdge => Middle.vLocation.Y + MiddleVscale.Y * (float)Middle.DrawRect.Height;

	public float RightPieceRightEdge => RightEnd.vLocation.X + (RightEnd.scale * (float)RightEnd.DrawRect.Width * 0.5f + 512f);

	public FrameTop(float Width, RETURNFROMRAID_STATE _returnfromraidstate)
	{
		LeftEnd = new GameObject();
		LeftEnd.DrawRect = new Rectangle(228, 307, 28, 18);
		LeftEnd.scale = SceneData.PixelScale;
		RightEnd = new GameObject();
		RightEnd.DrawRect = new Rectangle(392, 307, 28, 18);
		RightEnd.scale = SceneData.PixelScale;
		Middle = new GameObject();
		Middle.DrawRect = new Rectangle(257, 307, 134, 18);
		MiddleVscale = new Vector2(Width - 56f * RightEnd.scale, RightEnd.scale * Sengine.ScreenRatioUpwardsMultiplier.Y);
		MiddleVscale.X /= Middle.DrawRect.Width;
		Middle.SetDrawOriginToCentre();
		LeftEnd.DrawOrigin.X = LeftEnd.DrawRect.Width;
		LeftEnd.vLocation.X = (Width * 0.5f - LeftEnd.scale * (float)LeftEnd.DrawRect.Width) * -1f;
		Middle.DrawOrigin.Y = 0f;
		RightEnd.DrawOrigin.X = 0f;
		RightEnd.vLocation.X = LeftEnd.vLocation.X * -1f;
		BonusTopPieceToCoverUpLazynessForScrolling = new GameObject();
		BonusTopPieceToCoverUpLazynessForScrolling.DrawRect = new Rectangle(239, 320, 170, 5);
		BonusTopPieceToCoverUpLazynessForScrolling.SetDrawOriginToCentre();
		BonusTopPieceToCoverUpLazynessForScrolling.DrawOrigin.Y = 0f;
		BonusPieceVscale.Y = SceneData.PixelScale;
		BonusPieceVscale.X = (Width - 22f * SceneData.PixelScale) / (float)BonusTopPieceToCoverUpLazynessForScrolling.DrawRect.Width;
		RightEnd.vLocation.Y += (float)BonusTopPieceToCoverUpLazynessForScrolling.DrawRect.Height * SceneData.PixelScale;
		LeftEnd.vLocation.Y = RightEnd.vLocation.Y;
		Middle.vLocation.Y = RightEnd.vLocation.Y;
		framesides = new FrameSides(Width, RightEnd.DrawRect.Height + BonusTopPieceToCoverUpLazynessForScrolling.DrawRect.Height);
		if (BottomPiece == null)
		{
			BottomPiece = new GameObject();
			BottomPiece.DrawRect = new Rectangle(242, 474, 162, 24);
			BottomPiece.SetDrawOriginToCentre();
			BottomPiece.DrawOrigin.Y = BottomPiece.DrawRect.Height;
			BottomPiece.scale = SceneData.PixelScale;
			BottomPiecevScale = new Vector2((Width - 30f * SceneData.PixelScale) / (float)BottomPiece.DrawRect.Width, SceneData.PixelScale);
			BottomPiece.vLocation.Y = Sengine.ReferenceScreenRes.Y;
		}
		if (FrameBG == null)
		{
			FrameBG = new GameObject();
			FrameBG.DrawRect = new Rectangle(246, 464, 1, 1);
			FrameBGScale = new Vector2(Width - 30f * SceneData.PixelScale, Sengine.ReferenceScreenRes.Y);
			FrameBG.SetDrawOriginToCentre();
			FrameBG.DrawOrigin.Y = 0f;
		}
		hesdingforframe = new HeadingForSpecialFrame(_returnfromraidstate);
	}

	public void PreDrawFrameTop(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		FrameBG.Draw(pointspritebatch, AssetContainer.UISheet, Offset, FrameBGScale);
	}

	public void DrawFrameTop(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.X = 512f;
		framesides.DrawFrameSides(pointspritebatch, Offset);
		BonusTopPieceToCoverUpLazynessForScrolling.Draw(pointspritebatch, AssetContainer.UISheet, Offset, BonusPieceVscale);
		LeftEnd.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		RightEnd.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		Middle.Draw(pointspritebatch, AssetContainer.UISheet, Offset, MiddleVscale);
		BottomPiece.Draw(pointspritebatch, AssetContainer.UISheet, Offset, BottomPiecevScale);
		hesdingforframe.DrawHeadingForSpecialFrame(pointspritebatch, Offset);
	}
}
