using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;

internal class ScreenLerpManager
{
	public Vector2 Offset;

	private LerpHandler_Float lerper;

	public bool LerpActive;

	public bool IsFullyLerpedOff;

	public bool IsLerpingOff;

	public ScreenLerpManager()
	{
		IsFullyLerpedOff = false;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -768f, 0f, 3f);
		Offset = new Vector2(0f, lerper.Value);
		LerpActive = true;
		IsLerpingOff = false;
	}

	public void UpdateScreenLerpManager(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(0f, lerper.Value);
		if (lerper.Value == lerper.TargetValue)
		{
			LerpActive = false;
		}
		if (lerper.TargetValue == -768f && lerper.Value < -755f)
		{
			IsFullyLerpedOff = true;
		}
		else
		{
			IsFullyLerpedOff = false;
		}
	}

	public void LerpOff()
	{
		IsLerpingOff = true;
		lerper.SetLerp(SetStartingSize: false, 0f, -768f, 3f, ForceResetSpeed: true);
		LerpActive = true;
	}

	public void LerpOn()
	{
		IsLerpingOff = false;
		lerper.SetLerp(SetStartingSize: true, -769f, 0f, 3f, ForceResetSpeed: true);
		LerpActive = true;
	}

	public void DraWScreenLerpManager(SpriteBatch pointspritebatch)
	{
	}
}
