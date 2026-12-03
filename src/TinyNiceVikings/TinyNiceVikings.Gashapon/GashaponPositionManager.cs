using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.Gashapon;

internal class GashaponPositionManager
{
	private LerpHandler_Float lerper;

	public Vector2 Offset;

	public float OffscreenPos;

	public GashaponPositionManager()
	{
		lerper = new LerpHandler_Float();
		OffscreenPos = -768f;
		Offset = new Vector2(0f, -768f);
	}

	public void LerpOn(bool LerpOff = false)
	{
		if (LerpOff)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, OffscreenPos, 3f, ForceResetSpeed: true);
		}
		else
		{
			lerper.SetLerp(SetStartingSize: true, OffscreenPos, 0f, 3f, ForceResetSpeed: true);
		}
	}

	public void UpdateGashaponPositionManager(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(0f, lerper.Value);
	}
}
