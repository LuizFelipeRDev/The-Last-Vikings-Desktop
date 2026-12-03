using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine.Debug;

public class Debug_WhiteDot : GameObject
{
	public Debug_WhiteDot(Rectangle WhitePixelRect, float _scale = 3f)
	{
		DrawRect = WhitePixelRect;
		SetDrawOriginToCentre();
		scale = _scale;
	}

	public void DrawDebug_WhiteDot(SpriteBatch pointspritebatch, Vector2 Location_OrOffset, Texture2D SpriteSheet, bool IsWorldSpace = false, bool IsWorldDistanceSpace = false, float _ZDepth = 0f)
	{
	}
}
