using Microsoft.Xna.Framework;

namespace SEngine.Objects;

public class NinePieceFrameParams
{
	public Rectangle m_middleInitialDrawRect;

	public Rectangle m_leftInitialDrawRect;

	public Rectangle m_rightInitialDrawRect;

	public Rectangle m_topInitialDrawRect;

	public Rectangle m_bottomInitialDrawRect;

	public Rectangle m_topLeftInitialDrawRect;

	public Rectangle m_topRightInitialDrawRect;

	public Rectangle m_bottomLeftInitialDrawRect;

	public Rectangle m_bottomRightInitialDrawRect;

	public float m_borderScale;

	public float m_midScaleX;

	public float m_midScaleY;

	public float m_midLocationX;

	public float m_midLocationY;

	public float m_middleScaleToAlignWithBordersFactor;

	public NinePieceFrameParams(Rectangle _middle, Rectangle _left, Rectangle _right, Rectangle _top, Rectangle _bottom, Rectangle _topLeftCorner, Rectangle _topRightCorner, Rectangle _bottomLeftCorner, Rectangle _bottomRightCorner, float _borderScale = 2f, float _midScaleX = 2f, float _midScaleY = 2f, float _midLocationX = 512f, float _midLocationY = 384f, float _middleScaleToAlignWithBordersFactor = 0f)
	{
		m_middleInitialDrawRect = _middle;
		m_leftInitialDrawRect = _left;
		m_rightInitialDrawRect = _right;
		m_topInitialDrawRect = _top;
		m_bottomInitialDrawRect = _bottom;
		m_topLeftInitialDrawRect = _topLeftCorner;
		m_topRightInitialDrawRect = _topRightCorner;
		m_bottomLeftInitialDrawRect = _bottomLeftCorner;
		m_bottomRightInitialDrawRect = _bottomRightCorner;
		m_borderScale = _borderScale;
		m_midScaleX = _midScaleX;
		m_midScaleY = _midScaleY;
		m_midLocationX = _midLocationX;
		m_midLocationY = _midLocationY;
		m_middleScaleToAlignWithBordersFactor = _middleScaleToAlignWithBordersFactor;
	}
}
