using System;
using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.PatternController;

internal class EmiterWidthCalculator
{
	internal static Vector2 GetEmissionPoint(float EmitterWidth, Vector2 DirectionVector, Random Rnd)
	{
		if (EmitterWidth == 0f)
		{
			return Vector2.Zero;
		}
		float randomFloat = MathStuff.getRandomFloat((0f - EmitterWidth) * 0.5f, EmitterWidth * 0.5f, Rnd);
		return MathStuff.GetPointOffsetFromAngle(MathStuff.GetVectorToRadians(DirectionVector), randomFloat);
	}
}
