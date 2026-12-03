using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.TownMenu.Recruitment;

internal class PositionController
{
	private LerpHandler_Float lerper;

	public Vector2 Offset;

	public PositionController()
	{
		lerper = new LerpHandler_Float();
		Offset = new Vector2(-1024f, 0f);
	}

	public void LerpOffScreen(bool LerpOff = true)
	{
		if (LerpOff)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f, ForceResetSpeed: true);
		}
		else
		{
			lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f, ForceResetSpeed: true);
		}
	}

	public void UpdatePositionController(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(lerper.Value, 0f);
	}
}
