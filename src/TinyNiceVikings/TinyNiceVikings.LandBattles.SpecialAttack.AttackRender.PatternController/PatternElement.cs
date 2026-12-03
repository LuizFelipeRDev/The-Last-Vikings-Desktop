using Microsoft.Xna.Framework;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.PatternController;

internal class PatternElement
{
	public Vector2 vLocation;

	public bool ActivateThisFrame;

	public PatternElement()
	{
		ActivateThisFrame = false;
	}
}
