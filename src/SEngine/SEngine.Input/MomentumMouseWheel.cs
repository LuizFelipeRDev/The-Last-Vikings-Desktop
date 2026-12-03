using SEngine.Lerp;

namespace SEngine.Input;

public class MomentumMouseWheel
{
	public float MovementThisFrame;

	private SinLerper lerper = new SinLerper();

	public void UpdateMomentumMouseWheel(float DeltaTime)
	{
		if (MouseStatus.ScrollWheelMovementThisFrame != 0)
		{
			MovementThisFrame = (float)MouseStatus.ScrollWheelMovementThisFrame * 0.5f;
			lerper.SetLerp(SinCurveType.EaseOut, 0.2f, MovementThisFrame, 0f, MakeTimeCorect: true);
		}
		MovementThisFrame = lerper.CurrentValue;
		lerper.UpdateSinLerper(DeltaTime);
	}
}
