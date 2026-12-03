using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Utility;

internal abstract class EmitterShape
{
	private ShapeType m_ShapeType = ShapeType.POINT;

	public abstract Vector2 GetRandomPointWithinShape();

	public abstract Vector2 GetRandomPointOnShapeEdge();
}
