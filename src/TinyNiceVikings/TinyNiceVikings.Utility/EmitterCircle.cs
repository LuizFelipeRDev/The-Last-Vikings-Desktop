using System;
using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Utility;

internal class EmitterCircle : EmitterShape
{
	public float m_Radius = 1f;

	public override Vector2 GetRandomPointWithinShape()
	{
		double randomDoubleRange = UtilityFunction.GetRandomDoubleRange(0.0, Math.PI * 2.0);
		double randomDoubleRange2 = UtilityFunction.GetRandomDoubleRange(0.0, m_Radius);
		return new Vector2((float)(randomDoubleRange2 * Math.Cos(randomDoubleRange)), (float)(randomDoubleRange2 * Math.Sin(randomDoubleRange)));
	}

	public override Vector2 GetRandomPointOnShapeEdge()
	{
		double randomDoubleRange = UtilityFunction.GetRandomDoubleRange(0.0, Math.PI * 2.0);
		return new Vector2((float)((double)m_Radius * Math.Cos(randomDoubleRange)), (float)((double)m_Radius * Math.Sin(randomDoubleRange)));
	}
}
