using Microsoft.Xna.Framework;

namespace PixelCharacter.Speech;

public class SpeechBubbleParams
{
	public Rectangle topLeft;

	public Rectangle topRight;

	public Rectangle bottomLeft;

	public Rectangle bottomRight;

	public Rectangle topBar;

	public Rectangle bottomBar;

	public Rectangle leftBar;

	public Rectangle rightBar;

	public Rectangle gradientRect;

	public Rectangle speechAnchorLeft;

	public Rectangle speechAnchorRight;

	public Vector2 cornerSize;

	public float frameWidth;

	public SpeechBubbleParams(Rectangle _TopLeftCorner, Rectangle _TopRightCorner, Rectangle _BottomLeftCorner, Rectangle _BottomRightCorner, Rectangle _TopBar, Rectangle _BottomBar, Rectangle _LeftBar, Rectangle _RightBar, Rectangle _GradientRect, Rectangle _SpeechPointerLeft, Rectangle _SpeechPointerRight, float _FrameWidth, Vector2 _CornerSize)
	{
		topLeft = _TopLeftCorner;
		topRight = _TopRightCorner;
		bottomLeft = _BottomLeftCorner;
		bottomRight = _BottomRightCorner;
		topBar = _TopBar;
		bottomBar = _BottomBar;
		leftBar = _LeftBar;
		rightBar = _RightBar;
		gradientRect = _GradientRect;
		speechAnchorLeft = _SpeechPointerLeft;
		speechAnchorRight = _SpeechPointerRight;
		cornerSize = _CornerSize;
		frameWidth = _FrameWidth;
	}
}
