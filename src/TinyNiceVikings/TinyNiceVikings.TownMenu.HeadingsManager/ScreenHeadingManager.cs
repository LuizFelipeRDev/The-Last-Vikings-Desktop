using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.HeadingsManager;

internal class ScreenHeadingManager
{
	internal static bool ForceOffScreen = false;

	internal static bool ForceOnScreen = false;

	private bool IsLerpingOff;

	private bool WillLerpBackOn;

	private LerpHandler_Float lerper;

	private Heading heading;

	public ScreenHeadingManager()
	{
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -500f, -500f, 3f);
		menuStateManager.lastmenustate = menuStateManager.menustate;
		heading = new Heading();
		WillLerpBackOn = true;
	}

	public void SetVallHalla()
	{
		heading.SetNewHeading(MenuState.Valhalla);
		LerpOn();
	}

	public void UpdateScreenHeadingManager(float DeltaTime)
	{
		if (ForceOffScreen)
		{
			LerpOff();
			WillLerpBackOn = false;
			ForceOffScreen = false;
		}
		if (ForceOnScreen)
		{
			ForceOnScreen = false;
			WillLerpBackOn = true;
		}
		lerper.UpdateLerpHandler(DeltaTime);
		if (menuStateManager.lastmenustate != menuStateManager.menustate)
		{
			if (!menuStateManager.AreTheseTheSameState(menuStateManager.lastmenustate, menuStateManager.menustate))
			{
				LerpOff();
				menuStateManager.lastmenustate = menuStateManager.menustate;
			}
			else
			{
				menuStateManager.lastmenustate = menuStateManager.menustate;
			}
		}
		if (IsLerpingOff && lerper.Value == lerper.TargetValue && WillLerpBackOn)
		{
			heading.SetNewHeading(menuStateManager.menustate);
			LerpOn();
		}
	}

	private void LerpOn()
	{
		lerper.SetLerp(SetStartingSize: true, -1f, 0f, 3f, ForceResetSpeed: true);
		IsLerpingOff = false;
	}

	private void LerpOff()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, -1f, 3f, ForceResetSpeed: true);
		IsLerpingOff = true;
	}

	public void DrawScreenHeadingManager(SpriteBatch pointspritebatch)
	{
		heading.DrawHeading(pointspritebatch, new Vector2(lerper.Value * 500f, 0f));
	}
}
