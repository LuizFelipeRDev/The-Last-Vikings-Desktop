using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.GenericUI;

internal class UITiledFrameBoxStyle
{
	public Texture2D texture;

	public SpringFont font;

	public Rectangle topleft;

	public Rectangle top;

	public Rectangle topright;

	public Rectangle centerleft;

	public Rectangle center;

	public Rectangle centerright;

	public Rectangle bottomleft;

	public Rectangle bottomcenter;

	public Rectangle bottomright;

	public UITiledFrameBoxStyle(Rectangle _topleft, Rectangle _top, Rectangle _topright, Rectangle _centerleft, Rectangle _center, Rectangle _centerright, Rectangle _bottomleft, Rectangle _bottomcenter, Rectangle _bottomright, Texture2D _texture, SpringFont _font)
	{
		topleft = _topleft;
		top = _top;
		topright = _topright;
		centerleft = _centerleft;
		center = _center;
		centerright = _centerright;
		bottomleft = _bottomleft;
		bottomcenter = _bottomcenter;
		bottomright = _bottomright;
		texture = _texture;
		font = _font;
	}
}
