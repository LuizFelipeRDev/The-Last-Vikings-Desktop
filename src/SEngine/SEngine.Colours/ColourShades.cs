using System;
using Microsoft.Xna.Framework;

namespace SEngine.Colours;

public class ColourShades
{
	public static Vector3 GetSimilarShadeValueBased(Vector3 BaseCOlour, Random Rnd, Vector3 DifferenceMultiplier, float Min = -0.5f, float Max = 0.05f)
	{
		Vector3 vector = default(Vector3);
		vector.X = BaseCOlour.X + MathStuff.getRandomFloat(Min, Max, Rnd);
		vector.Y = BaseCOlour.Y + MathStuff.getRandomFloat(Min, Max, Rnd);
		vector.Z = BaseCOlour.Z + MathStuff.getRandomFloat(Min, Max, Rnd);
		vector -= BaseCOlour;
		return BaseCOlour + vector * DifferenceMultiplier;
	}

	public static Vector3 GetSimilarShadePercentBased(Vector3 BaseCOlour, Random Rnd, Vector3 DifferenceMultiplier, float Min = -0.5f, float Max = 0.05f)
	{
		Vector3 vector = default(Vector3);
		vector.X = BaseCOlour.X + BaseCOlour.X * MathStuff.getRandomFloat(Min, Max, Rnd);
		vector.Y = BaseCOlour.Y + BaseCOlour.Y * MathStuff.getRandomFloat(Min, Max, Rnd);
		vector.Z = BaseCOlour.Z + BaseCOlour.Z * MathStuff.getRandomFloat(Min, Max, Rnd);
		vector -= BaseCOlour;
		return BaseCOlour + vector * DifferenceMultiplier;
	}
}
