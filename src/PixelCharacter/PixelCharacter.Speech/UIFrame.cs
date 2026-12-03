using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace PixelCharacter.Speech;

internal class UIFrame : GameObject
{
	private Vector2 Size;

	private GameObject TopLeftCorner;

	private GameObject TopRightCorner;

	private GameObject BottomLeftCorner;

	private GameObject BottomRightCorner;

	private GameObject FrameLeftEdge;

	private GameObject FrameRightEdge;

	private GameObject FrameTopEdge;

	private GameObject FrameBottomEdge;

	private Vector2 ScaleSideEdge;

	private Vector2 ScaleTopEdge;

	private GameObject WhitePixelBG;

	private Vector2 WhitePixelScale;

	public UIFrame(Vector2 TopLeftPos, Vector2 _Size)
	{
		TopLeftCorner = new GameObject();
		TopLeftCorner.DrawRect = new Rectangle(49, 21, 4, 4);
		TopRightCorner = new GameObject();
		TopRightCorner.DrawRect = new Rectangle(55, 21, 4, 4);
		TopRightCorner.DrawOrigin = new Vector2(4f, 0f);
		BottomLeftCorner = new GameObject();
		BottomLeftCorner.DrawRect = new Rectangle(49, 27, 4, 4);
		BottomLeftCorner.DrawOrigin = new Vector2(0f, 4f);
		BottomRightCorner = new GameObject();
		BottomRightCorner.DrawRect = new Rectangle(55, 27, 4, 4);
		BottomRightCorner.DrawOrigin = new Vector2(4f, 4f);
		FrameLeftEdge = new GameObject();
		FrameLeftEdge.DrawRect = new Rectangle(49, 25, 3, 1);
		FrameLeftEdge.DrawOrigin = new Vector2(0f, 0f);
		FrameRightEdge = new GameObject();
		FrameRightEdge.DrawRect = new Rectangle(56, 25, 3, 1);
		FrameRightEdge.DrawOrigin = new Vector2(3f, 0f);
		FrameTopEdge = new GameObject();
		FrameTopEdge.DrawRect = new Rectangle(53, 21, 1, 3);
		FrameTopEdge.DrawOrigin = new Vector2(0f, 0f);
		FrameBottomEdge = new GameObject();
		FrameBottomEdge.DrawRect = new Rectangle(53, 28, 1, 3);
		FrameBottomEdge.DrawOrigin = new Vector2(0f, 3f);
		float num = 2f;
		TopLeftCorner.scale = num;
		TopRightCorner.scale = num;
		TopRightCorner.scale = num;
		BottomRightCorner.scale = num;
		BottomLeftCorner.scale = num;
		vLocation = TopLeftPos;
		Size = _Size;
		TopRightCorner.vLocation = new Vector2(Size.X, 0f);
		BottomRightCorner.vLocation = new Vector2(Size.X, Size.Y);
		BottomLeftCorner.vLocation = new Vector2(0f, Size.Y);
		FrameLeftEdge.vLocation = new Vector2(0f, 4f * num);
		FrameRightEdge.vLocation = new Vector2(Size.X, 4f * num);
		FrameTopEdge.vLocation = new Vector2(4f * num, 0f);
		FrameBottomEdge.vLocation = new Vector2(4f * num, Size.Y);
		ScaleSideEdge = new Vector2(num, Size.Y - num * 8f);
		ScaleTopEdge = new Vector2(Size.X - num * 8f, num * Sengine.ScreenRatioUpwardsMultiplier.Y);
		WhitePixelBG = new GameObject();
		WhitePixelBG.DrawRect = new Rectangle(1, 1, 1, 1);
		WhitePixelBG.vLocation = new Vector2(3f * num, 3f * num * Sengine.ScreenRatioUpwardsMultiplier.Y);
		WhitePixelScale = Size - new Vector2(num * 6f);
		SetEnemyColour();
		WhitePixelBG.SetAlpha(AlphaTargetOnly: false, 0f, 0.7f, 0.7f);
	}

	public void SetToPlayerHeldColour()
	{
		WhitePixelBG.SetAllColours(0.1f, 0.4f, 0.1f);
	}

	public void SetToNeutralColour()
	{
		WhitePixelBG.SetAllColours(0.1f, 0.1f, 0.4f);
	}

	public void SetEnemyColour()
	{
		WhitePixelBG.SetAllColours(0.4f, 0.1f, 0.1f);
	}

	public void SetToSubtleGrey()
	{
		WhitePixelBG.SetAllColours(0.3f, 0.3f, 0.3f);
	}

	public void ClearUnputsOnThisFrame(Vector2[] InputArray, Vector2 Offset)
	{
		for (int i = 0; i < InputArray.Length; i++)
		{
			if (InputArray[i].X >= 0f && MathStuff.CheckPointCollision(CollisionFromCentre: false, Offset + vLocation, 1f, Size.X, Size.Y, InputArray[i]))
			{
				InputArray[i] = new Vector2(-10000f, -100000f);
			}
		}
	}

	public void DrawUIFrame(SpriteBatch pointspritebatch, Texture2D ComputerTiles, Vector2 Offset)
	{
		Vector2 offset = Offset + vLocation;
		WhitePixelBG.Draw(pointspritebatch, ComputerTiles, offset, WhitePixelScale);
		TopLeftCorner.Draw(pointspritebatch, ComputerTiles, offset);
		TopRightCorner.Draw(pointspritebatch, ComputerTiles, offset);
		BottomLeftCorner.Draw(pointspritebatch, ComputerTiles, offset);
		BottomRightCorner.Draw(pointspritebatch, ComputerTiles, offset);
		FrameLeftEdge.Draw(pointspritebatch, ComputerTiles, offset, ScaleSideEdge);
		FrameRightEdge.Draw(pointspritebatch, ComputerTiles, offset, ScaleSideEdge);
		FrameTopEdge.Draw(pointspritebatch, ComputerTiles, offset, ScaleTopEdge);
		FrameBottomEdge.Draw(pointspritebatch, ComputerTiles, offset, ScaleTopEdge);
	}
}
