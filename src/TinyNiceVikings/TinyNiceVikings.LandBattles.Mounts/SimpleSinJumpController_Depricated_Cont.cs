using System;
using Microsoft.Xna.Framework;
using SEngine.Objects;

namespace TinyNiceVikings.LandBattles.Mounts;

internal class SimpleSinJumpController_Depricated_Cont
{
	private SimpleSinJumpController_Depricated simplejumpcontroler;

	public SimpleSinJumpController_Depricated_Cont()
	{
		simplejumpcontroler = new SimpleSinJumpController_Depricated();
	}

	public bool GetActive()
	{
		return simplejumpcontroler.Active;
	}

	public void StartJump(Vector2 _TargetLocation, Vector2 TakeOffPoint, float _JumpHeight, int JumpHeightRandomWidth, Random Rnd, float HorizontalSpeed, int WidthOfLandingOfZone = 0)
	{
		simplejumpcontroler.StartJump(_TargetLocation, TakeOffPoint, _JumpHeight, JumpHeightRandomWidth, Rnd, HorizontalSpeed, WidthOfLandingOfZone);
	}

	public Vector2 UpdateJumpAction(float DeltaTime)
	{
		return simplejumpcontroler.UpdateJumpAction(DeltaTime);
	}
}
