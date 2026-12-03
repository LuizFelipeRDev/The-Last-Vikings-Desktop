using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Utility;

internal class EmitterRectangle : EmitterShape
{
	public float m_Width = 1f;

	public float m_Height = 1f;

	public override Vector2 GetRandomPointWithinShape()
	{
		return new Vector2(UtilityFunction.GetRandomFloatRange(0f, m_Width), UtilityFunction.GetRandomFloatRange(0f, m_Height));
	}

	public override Vector2 GetRandomPointOnShapeEdge()
	{
		return Vector2.Zero;
	}
}
