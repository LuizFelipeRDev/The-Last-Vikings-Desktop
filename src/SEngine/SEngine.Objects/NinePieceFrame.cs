using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine.Objects;

public class NinePieceFrame
{
	public GameObject middlePiece;

	public Vector2 middleScale;

	public GameObject leftPiece;

	private Vector2 m_leftVScale;

	public GameObject rightPiece;

	private Vector2 m_rightVScale;

	public GameObject topPiece;

	private Vector2 m_topVScale;

	public GameObject bottomPiece;

	private Vector2 m_bottomVScale;

	public GameObject topLeftCornerPiece;

	private Vector2 m_topLeftVScale;

	public GameObject topRightCornerPiece;

	private Vector2 m_topRightVScale;

	public GameObject bottomLeftCornerPiece;

	private Vector2 m_bottomLeftVScale;

	public GameObject bottomRightCornerPiece;

	private Vector2 m_bottomRightVScale;

	private Rectangle m_middleInitialDrawRect;

	private Rectangle m_leftInitialDrawRect;

	private Rectangle m_rightInitialDrawRect;

	private Rectangle m_topInitialDrawRect;

	private Rectangle m_bottomInitialDrawRect;

	private Rectangle m_topLeftInitialDrawRect;

	private Rectangle m_topRightInitialDrawRect;

	private Rectangle m_bottomLeftInitialDrawRect;

	private Rectangle m_bottomRightInitialDrawRect;

	private Vector2 m_middleInitialDrawOrigin;

	private Vector2 m_leftInitialDrawOrigin;

	private Vector2 m_rightInitialDrawOrigin;

	private Vector2 m_topInitialDrawOrigin;

	private Vector2 m_bottomInitialDrawOrigin;

	private Vector2 m_topLeftInitialDrawOrigin;

	private Vector2 m_topRightInitialDrawOrigin;

	private Vector2 m_bottomLeftInitialDrawOrigin;

	private Vector2 m_bottomRightInitialDrawOrigin;

	public float BorderScale => topLeftCornerPiece.scale;

	public Vector2 LeftPieceVScale => m_leftVScale;

	public Vector2 RightPieceVScale => m_rightVScale;

	public Vector2 BottomPieceVScale => m_bottomVScale;

	public Vector2 TopPieceVScale => m_topVScale;

	public Vector2 TopLeftCornerPieceVScale => m_topLeftVScale;

	public Vector2 TopRightCornerPieceVScale => m_topRightVScale;

	public Vector2 BottomLeftCornerPieceVScale => m_bottomLeftVScale;

	public Vector2 BottomRightCornerPieceVScale => m_bottomRightVScale;

	public float MiddleWidth => middleScale.X * (float)m_middleInitialDrawRect.Width;

	public float MiddleHeight => middleScale.Y * (float)m_middleInitialDrawRect.Height;

	public int TotalDrawRectWidth => m_middleInitialDrawRect.Width + m_leftInitialDrawRect.Width + m_rightInitialDrawRect.Width;

	public int TotalDrawRectHeight => m_middleInitialDrawRect.Height + m_topInitialDrawRect.Height + m_bottomInitialDrawRect.Height;

	public int TopAndBottomDrawRectHeight => m_topInitialDrawRect.Height + m_bottomInitialDrawRect.Height;

	public int LeftAndRightDrawRectWidth => m_leftInitialDrawRect.Width + m_rightInitialDrawRect.Width;

	public float LeftWidth => m_leftVScale.X * (float)m_leftInitialDrawRect.Width;

	public float RightWidth => m_rightVScale.X * (float)m_rightInitialDrawRect.Width;

	public float TopHeight => m_topVScale.Y * (float)m_topInitialDrawRect.Height;

	public float BottomHeight => m_bottomVScale.Y * (float)m_bottomInitialDrawRect.Height;

	public float LeftAndRightBorderWidth => LeftWidth + RightWidth;

	public float TopAndBottomBorderHeight => TopHeight + BottomHeight;

	public float TotalWidth => MiddleWidth + LeftAndRightBorderWidth;

	public float TotalHeight => MiddleHeight + TopAndBottomBorderHeight;

	public float CenterToLeftEdgeWidth => 0.5f * MiddleWidth + LeftWidth;

	public float CenterToRightEdgeWidth => 0.5f * MiddleWidth + RightWidth;

	public float CenterToTopEdgeHeight => 0.5f * MiddleHeight + TopHeight;

	public float CenterToBottomEdgeHeight => 0.5f * MiddleHeight + BottomHeight;

	public float TopEdge => middlePiece.vLocation.Y - CenterToTopEdgeHeight;

	public float BottomEdge => middlePiece.vLocation.Y + CenterToBottomEdgeHeight;

	public float LeftEdge => middlePiece.vLocation.X - CenterToLeftEdgeWidth;

	public float RightEdge => middlePiece.vLocation.X + CenterToRightEdgeWidth;

	public Vector2 TopLeftCorner => new Vector2(LeftEdge, TopEdge);

	public Vector2 BottomRightCorner => new Vector2(RightEdge, BottomEdge);

	public Vector2 TopRightCorner => new Vector2(RightEdge, RightEdge);

	public Vector2 BottomLeftCorner => new Vector2(LeftEdge, BottomEdge);

	public float MiddlePieceTopEdge => middlePiece.vLocation.Y - 0.5f * MiddleHeight;

	public float MiddlePieceBottomEdge => middlePiece.vLocation.Y + 0.5f * MiddleHeight;

	public float MiddlePieceLeftEdge => middlePiece.vLocation.X - 0.5f * MiddleWidth;

	public float MiddlePieceRightEdge => middlePiece.vLocation.X + 0.5f * MiddleWidth;

	public Vector2 MiddlePieceTopLeftCorner => new Vector2(MiddlePieceLeftEdge, MiddlePieceTopEdge);

	public Vector2 MiddlePieceBottomRightCorner => new Vector2(MiddlePieceRightEdge, MiddlePieceBottomEdge);

	public Vector2 MiddlePieceBottomLeftCorner => new Vector2(MiddlePieceLeftEdge, MiddlePieceTopEdge);

	public Vector2 MiddlePieceTopRightCorner => new Vector2(MiddlePieceRightEdge, MiddlePieceTopEdge);

	public Rectangle MiddlePieceInitialDrawRect => m_middleInitialDrawRect;

	public float MiddleHeightFromYScale(float _yScale)
	{
		return _yScale * (float)m_middleInitialDrawRect.Height;
	}

	public void SetDrawRects(Rectangle _middle, Rectangle _left, Rectangle _right, Rectangle _top, Rectangle _bottom, Rectangle _topLeftCorner, Rectangle _topRightCorner, Rectangle _bottomLeftCorner, Rectangle _bottomRightCorner)
	{
		middlePiece.DrawRect = _middle;
		leftPiece.DrawRect = _left;
		rightPiece.DrawRect = _right;
		topPiece.DrawRect = _top;
		bottomPiece.DrawRect = _bottom;
		topLeftCornerPiece.DrawRect = _topLeftCorner;
		topRightCornerPiece.DrawRect = _topRightCorner;
		bottomLeftCornerPiece.DrawRect = _bottomLeftCorner;
		bottomRightCornerPiece.DrawRect = _bottomRightCorner;
	}

	private void SaveInitialDrawRectsAndDrawOrigins()
	{
		SaveInitialDrawRects();
		SaveInitialDrawOrigins();
	}

	private void SaveInitialDrawRects()
	{
		m_middleInitialDrawRect = new Rectangle(middlePiece.DrawRect.X, middlePiece.DrawRect.Y, middlePiece.DrawRect.Width, middlePiece.DrawRect.Height);
		m_leftInitialDrawRect = new Rectangle(leftPiece.DrawRect.X, leftPiece.DrawRect.Y, leftPiece.DrawRect.Width, leftPiece.DrawRect.Height);
		m_rightInitialDrawRect = new Rectangle(rightPiece.DrawRect.X, rightPiece.DrawRect.Y, rightPiece.DrawRect.Width, rightPiece.DrawRect.Height);
		m_topInitialDrawRect = new Rectangle(topPiece.DrawRect.X, topPiece.DrawRect.Y, topPiece.DrawRect.Width, topPiece.DrawRect.Height);
		m_bottomInitialDrawRect = new Rectangle(bottomPiece.DrawRect.X, bottomPiece.DrawRect.Y, bottomPiece.DrawRect.Width, bottomPiece.DrawRect.Height);
		m_topLeftInitialDrawRect = new Rectangle(topLeftCornerPiece.DrawRect.X, topLeftCornerPiece.DrawRect.Y, topLeftCornerPiece.DrawRect.Width, topLeftCornerPiece.DrawRect.Height);
		m_topRightInitialDrawRect = new Rectangle(topRightCornerPiece.DrawRect.X, topRightCornerPiece.DrawRect.Y, topRightCornerPiece.DrawRect.Width, topRightCornerPiece.DrawRect.Height);
		m_bottomLeftInitialDrawRect = new Rectangle(bottomLeftCornerPiece.DrawRect.X, bottomLeftCornerPiece.DrawRect.Y, bottomLeftCornerPiece.DrawRect.Width, bottomLeftCornerPiece.DrawRect.Height);
		m_bottomRightInitialDrawRect = new Rectangle(bottomRightCornerPiece.DrawRect.X, bottomRightCornerPiece.DrawRect.Y, bottomRightCornerPiece.DrawRect.Width, bottomRightCornerPiece.DrawRect.Height);
	}

	private void SaveInitialDrawOrigins()
	{
		m_middleInitialDrawOrigin = new Vector2(middlePiece.DrawOrigin.X, middlePiece.DrawOrigin.Y);
		m_leftInitialDrawOrigin = new Vector2(leftPiece.DrawOrigin.X, leftPiece.DrawOrigin.Y);
		m_rightInitialDrawOrigin = new Vector2(rightPiece.DrawOrigin.X, rightPiece.DrawOrigin.Y);
		m_topInitialDrawOrigin = new Vector2(topPiece.DrawOrigin.X, topPiece.DrawOrigin.Y);
		m_bottomInitialDrawOrigin = new Vector2(bottomPiece.DrawOrigin.X, bottomPiece.DrawOrigin.Y);
		m_topLeftInitialDrawOrigin = new Vector2(topLeftCornerPiece.DrawOrigin.X, topLeftCornerPiece.DrawOrigin.Y);
		m_topRightInitialDrawOrigin = new Vector2(topRightCornerPiece.DrawOrigin.X, topRightCornerPiece.DrawOrigin.Y);
		m_bottomLeftInitialDrawOrigin = new Vector2(bottomLeftCornerPiece.DrawOrigin.X, bottomLeftCornerPiece.DrawOrigin.Y);
		m_bottomRightInitialDrawOrigin = new Vector2(bottomRightCornerPiece.DrawOrigin.X, bottomRightCornerPiece.DrawOrigin.Y);
	}

	public void SetDrawRects(NinePieceFrameParams _frameParams)
	{
		middlePiece.DrawRect = _frameParams.m_middleInitialDrawRect;
		leftPiece.DrawRect = _frameParams.m_leftInitialDrawRect;
		rightPiece.DrawRect = _frameParams.m_rightInitialDrawRect;
		topPiece.DrawRect = _frameParams.m_topInitialDrawRect;
		bottomPiece.DrawRect = _frameParams.m_bottomInitialDrawRect;
		topLeftCornerPiece.DrawRect = _frameParams.m_topLeftInitialDrawRect;
		topRightCornerPiece.DrawRect = _frameParams.m_topRightInitialDrawRect;
		bottomLeftCornerPiece.DrawRect = _frameParams.m_bottomLeftInitialDrawRect;
		bottomRightCornerPiece.DrawRect = _frameParams.m_bottomRightInitialDrawRect;
	}

	public NinePieceFrame(Rectangle _middle, Rectangle _left, Rectangle _right, Rectangle _top, Rectangle _bottom, Rectangle _topLeftCorner, Rectangle _topRightCorner, Rectangle _bottomLeftCorner, Rectangle _bottomRightCorner, float _borderScale = 2f, float _midScaleX = 2f, float _midScaleY = 2f, float _midLocationX = 512f, float _midLocationY = 384f, float _middleScaleToAlignWithBordersFactor = 0f)
	{
		middlePiece = new GameObject();
		leftPiece = new GameObject();
		rightPiece = new GameObject();
		topPiece = new GameObject();
		bottomPiece = new GameObject();
		topLeftCornerPiece = new GameObject();
		topRightCornerPiece = new GameObject();
		bottomLeftCornerPiece = new GameObject();
		bottomRightCornerPiece = new GameObject();
		middleScale = new Vector2(_midScaleX, _midScaleY);
		m_leftVScale = default(Vector2);
		m_rightVScale = default(Vector2);
		m_topVScale = default(Vector2);
		m_bottomVScale = default(Vector2);
		m_topLeftVScale = default(Vector2);
		m_topRightVScale = default(Vector2);
		m_bottomLeftVScale = default(Vector2);
		m_bottomRightVScale = default(Vector2);
		SetDrawRects(_middle, _left, _right, _top, _bottom, _topLeftCorner, _topRightCorner, _bottomLeftCorner, _bottomRightCorner);
		middlePiece.SetDrawOriginToCentre();
		middlePiece.vLocation.X = _midLocationX;
		middlePiece.vLocation.Y = _midLocationY;
		leftPiece.DrawOrigin = new Vector2(0f, (float)leftPiece.DrawRect.Height * 0.5f);
		leftPiece.scale = _borderScale;
		rightPiece.DrawOrigin = new Vector2(rightPiece.DrawRect.Width, (float)rightPiece.DrawRect.Height * 0.5f);
		rightPiece.scale = _borderScale;
		topPiece.DrawOrigin = new Vector2((float)topPiece.DrawRect.Width * 0.5f, 0f);
		topPiece.scale = _borderScale;
		bottomPiece.DrawOrigin = new Vector2((float)bottomPiece.DrawRect.Width * 0.5f, bottomPiece.DrawRect.Height);
		bottomPiece.scale = _borderScale;
		topLeftCornerPiece.DrawOrigin = Vector2.Zero;
		topLeftCornerPiece.scale = _borderScale;
		topRightCornerPiece.DrawOrigin = new Vector2(topRightCornerPiece.DrawRect.Width, 0f);
		topRightCornerPiece.scale = _borderScale;
		bottomLeftCornerPiece.DrawOrigin = new Vector2(0f, bottomLeftCornerPiece.DrawRect.Height);
		bottomLeftCornerPiece.scale = _borderScale;
		bottomRightCornerPiece.DrawOrigin = new Vector2(bottomRightCornerPiece.DrawRect.Width, bottomRightCornerPiece.DrawRect.Height);
		bottomRightCornerPiece.scale = _borderScale;
		SaveInitialDrawRectsAndDrawOrigins();
		OnUpdate(0f);
		UpdateBorderScales();
		Follow();
	}

	public NinePieceFrame(NinePieceFrameParams _frameParams)
	{
		middleScale = new Vector2(_frameParams.m_midScaleX, _frameParams.m_midScaleY);
		middlePiece = new GameObject();
		leftPiece = new GameObject();
		rightPiece = new GameObject();
		topPiece = new GameObject();
		bottomPiece = new GameObject();
		topLeftCornerPiece = new GameObject();
		topRightCornerPiece = new GameObject();
		bottomLeftCornerPiece = new GameObject();
		bottomRightCornerPiece = new GameObject();
		SetDrawRects(_frameParams.m_middleInitialDrawRect, _frameParams.m_leftInitialDrawRect, _frameParams.m_rightInitialDrawRect, _frameParams.m_topInitialDrawRect, _frameParams.m_bottomInitialDrawRect, _frameParams.m_topLeftInitialDrawRect, _frameParams.m_topRightInitialDrawRect, _frameParams.m_bottomLeftInitialDrawRect, _frameParams.m_bottomRightInitialDrawRect);
		middlePiece.SetDrawOriginToCentre();
		middlePiece.vLocation.X = _frameParams.m_midLocationX;
		middlePiece.vLocation.Y = _frameParams.m_midLocationY;
		leftPiece.DrawOrigin = new Vector2(0f, (float)leftPiece.DrawRect.Height * 0.5f);
		leftPiece.scale = _frameParams.m_borderScale;
		rightPiece.DrawOrigin = new Vector2(rightPiece.DrawRect.Width, (float)rightPiece.DrawRect.Height * 0.5f);
		rightPiece.scale = _frameParams.m_borderScale;
		topPiece.DrawOrigin = new Vector2((float)topPiece.DrawRect.Width * 0.5f, 0f);
		topPiece.scale = _frameParams.m_borderScale;
		bottomPiece.DrawOrigin = new Vector2((float)bottomPiece.DrawRect.Width * 0.5f, bottomPiece.DrawRect.Height);
		bottomPiece.scale = _frameParams.m_borderScale;
		topLeftCornerPiece.DrawOrigin = Vector2.Zero;
		topLeftCornerPiece.scale = _frameParams.m_borderScale;
		topRightCornerPiece.DrawOrigin = new Vector2(topRightCornerPiece.DrawRect.Width, 0f);
		topRightCornerPiece.scale = _frameParams.m_borderScale;
		bottomLeftCornerPiece.DrawOrigin = new Vector2(0f, bottomLeftCornerPiece.DrawRect.Height);
		bottomLeftCornerPiece.scale = _frameParams.m_borderScale;
		bottomRightCornerPiece.DrawOrigin = new Vector2(bottomRightCornerPiece.DrawRect.Width, bottomRightCornerPiece.DrawRect.Height);
		bottomRightCornerPiece.scale = _frameParams.m_borderScale;
		SaveInitialDrawRectsAndDrawOrigins();
		OnUpdate(0f);
		UpdateBorderScales();
		Follow();
	}

	private void Follow()
	{
		rightPiece.vLocation.Y = (leftPiece.vLocation.Y = middlePiece.vLocation.Y);
		topPiece.vLocation.X = (bottomPiece.vLocation.X = middlePiece.vLocation.X);
		leftPiece.vLocation.X = middlePiece.vLocation.X - CenterToLeftEdgeWidth;
		rightPiece.vLocation.X = middlePiece.vLocation.X + CenterToRightEdgeWidth;
		topPiece.vLocation.Y = middlePiece.vLocation.Y - CenterToTopEdgeHeight;
		bottomPiece.vLocation.Y = middlePiece.vLocation.Y + CenterToBottomEdgeHeight;
		topLeftCornerPiece.vLocation.X = leftPiece.vLocation.X;
		topLeftCornerPiece.vLocation.Y = topPiece.vLocation.Y;
		topRightCornerPiece.vLocation.X = rightPiece.vLocation.X;
		topRightCornerPiece.vLocation.Y = topPiece.vLocation.Y;
		bottomLeftCornerPiece.vLocation.X = leftPiece.vLocation.X;
		bottomLeftCornerPiece.vLocation.Y = bottomPiece.vLocation.Y;
		bottomRightCornerPiece.vLocation.X = rightPiece.vLocation.X;
		bottomRightCornerPiece.vLocation.Y = bottomPiece.vLocation.Y;
	}

	private void UpdateBorderScales()
	{
		if (Orientation.IsLandscape)
		{
			m_leftVScale.X = leftPiece.scale;
			m_leftVScale.Y = middleScale.Y;
			m_rightVScale.X = rightPiece.scale;
			m_rightVScale.Y = m_leftVScale.Y;
			float greaterAspectRatio = Sengine.GreaterAspectRatio;
			m_topVScale.X = middleScale.X;
			m_topVScale.Y = topPiece.scale * greaterAspectRatio;
			m_bottomVScale.X = m_topVScale.X;
			m_bottomVScale.Y = bottomPiece.scale * greaterAspectRatio;
			m_topLeftVScale.X = topLeftCornerPiece.scale;
			m_topLeftVScale.Y = topLeftCornerPiece.scale * greaterAspectRatio;
			m_topRightVScale.X = topRightCornerPiece.scale;
			m_topRightVScale.Y = topRightCornerPiece.scale * greaterAspectRatio;
			m_bottomLeftVScale.X = bottomLeftCornerPiece.scale;
			m_bottomLeftVScale.Y = bottomLeftCornerPiece.scale * greaterAspectRatio;
			m_bottomRightVScale.X = bottomRightCornerPiece.scale;
			m_bottomRightVScale.Y = bottomRightCornerPiece.scale * greaterAspectRatio;
		}
		else
		{
			float greaterAspectRatio2 = Sengine.GreaterAspectRatio;
			m_leftVScale.X = leftPiece.scale * greaterAspectRatio2;
			m_leftVScale.Y = middleScale.Y;
			m_rightVScale.X = rightPiece.scale * greaterAspectRatio2;
			m_rightVScale.Y = m_leftVScale.Y;
			m_topVScale.X = middleScale.X;
			m_topVScale.Y = topPiece.scale;
			m_bottomVScale.X = m_topVScale.X;
			m_bottomVScale.Y = bottomPiece.scale;
			m_topLeftVScale.X = topLeftCornerPiece.scale * greaterAspectRatio2;
			m_topLeftVScale.Y = topLeftCornerPiece.scale;
			m_topRightVScale.X = topRightCornerPiece.scale * greaterAspectRatio2;
			m_topRightVScale.Y = topRightCornerPiece.scale;
			m_bottomLeftVScale.X = bottomLeftCornerPiece.scale * greaterAspectRatio2;
			m_bottomLeftVScale.Y = bottomLeftCornerPiece.scale;
			m_bottomRightVScale.X = bottomRightCornerPiece.scale * greaterAspectRatio2;
			m_bottomRightVScale.Y = bottomRightCornerPiece.scale;
		}
	}

	public void OnUpdate(float _deltaTime)
	{
		middlePiece.UpdateColours(_deltaTime);
		rightPiece.UpdateColours(_deltaTime);
		bottomRightCornerPiece.fRed = (bottomLeftCornerPiece.fRed = (topRightCornerPiece.fRed = (topLeftCornerPiece.fRed = (topPiece.fRed = (bottomPiece.fRed = (leftPiece.fRed = rightPiece.fRed))))));
		bottomRightCornerPiece.fGreen = (bottomLeftCornerPiece.fGreen = (topRightCornerPiece.fGreen = (topLeftCornerPiece.fGreen = (topPiece.fGreen = (bottomPiece.fGreen = (leftPiece.fGreen = rightPiece.fGreen))))));
		bottomRightCornerPiece.fBlue = (bottomLeftCornerPiece.fBlue = (topRightCornerPiece.fBlue = (topLeftCornerPiece.fBlue = (topPiece.fBlue = (bottomPiece.fBlue = (leftPiece.fBlue = rightPiece.fBlue))))));
		bottomRightCornerPiece.fAlpha = (bottomLeftCornerPiece.fAlpha = (topRightCornerPiece.fAlpha = (topLeftCornerPiece.fAlpha = (topPiece.fAlpha = (bottomPiece.fAlpha = (leftPiece.fAlpha = rightPiece.fAlpha))))));
	}

	public void OnDrawFrameOnly(SpriteBatch _targetSpriteBatch, Texture2D _targetSpriteSheet, Vector2 _offset)
	{
		leftPiece.Draw(_targetSpriteBatch, _targetSpriteSheet, _offset, m_leftVScale);
		rightPiece.Draw(_targetSpriteBatch, _targetSpriteSheet, _offset, m_rightVScale);
		topPiece.Draw(_targetSpriteBatch, _targetSpriteSheet, _offset, m_topVScale);
		bottomPiece.Draw(_targetSpriteBatch, _targetSpriteSheet, _offset, m_bottomVScale);
		topLeftCornerPiece.Draw(_targetSpriteBatch, _targetSpriteSheet, _offset, m_topLeftVScale);
		topRightCornerPiece.Draw(_targetSpriteBatch, _targetSpriteSheet, _offset, m_topRightVScale);
		bottomLeftCornerPiece.Draw(_targetSpriteBatch, _targetSpriteSheet, _offset, m_bottomLeftVScale);
		bottomRightCornerPiece.Draw(_targetSpriteBatch, _targetSpriteSheet, _offset, m_bottomRightVScale);
	}

	public void OnDrawMiddleOnly(SpriteBatch _targetSpriteBatch, Texture2D _targetSpriteSheet, Vector2 _offset)
	{
		middlePiece.Draw(_targetSpriteBatch, _targetSpriteSheet, _offset, middleScale);
	}

	public void OnDraw(SpriteBatch _targetSpriteBatch, Texture2D _targetSpriteSheet, Vector2 _offset)
	{
		UpdateBorderScales();
		Follow();
		OnDrawMiddleOnly(_targetSpriteBatch, _targetSpriteSheet, _offset);
		OnDrawFrameOnly(_targetSpriteBatch, _targetSpriteSheet, _offset);
	}
}
