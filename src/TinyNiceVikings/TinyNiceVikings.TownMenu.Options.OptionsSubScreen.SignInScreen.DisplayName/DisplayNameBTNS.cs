using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.DisplayName;

internal class DisplayNameBTNS
{
	private UITextButton USeButton;

	private UITextButton CycleButton;

	private LerpHandler_Float Lerper;

	private bool ShowingSelectNameButton;

	public DisplayNameBTNS()
	{
		Lerper = new LerpHandler_Float();
		Lerper.SetLerp(SetStartingSize: true, 600f, 300f, 3f);
		USeButton = new UITextButton(Localization.GetText(1399));
		USeButton.vLocation = new Vector2(874f, 675f);
		CycleButton = new UITextButton(Localization.GetText(1685));
		CycleButton.vLocation = new Vector2(874f, 375f);
		ShowingSelectNameButton = false;
	}

	public void NameSelected()
	{
		if (!ShowingSelectNameButton)
		{
			ShowingSelectNameButton = true;
			Lerper.SetLerp(SetStartingSize: false, 0f, 0f, 3f);
		}
	}

	public void Switch()
	{
		if (ShowingSelectNameButton)
		{
			ShowingSelectNameButton = false;
			Lerper.SetLerp(SetStartingSize: false, 0f, 300f, 3f);
		}
	}

	public void Exit()
	{
		Lerper.SetLerp(SetStartingSize: false, 0f, 600f, 3f);
	}

	public void UpdateDisplayNameBTNS(float DeltaTime, out bool PressedSwitch, Player player, out bool PressedUseThisName, Vector2 LateralOffset)
	{
		PressedSwitch = false;
		PressedUseThisName = false;
		if (Lerper.Value > 595f && LateralOffset.X != 0f)
		{
			return;
		}
		Lerper.UpdateLerpHandler(DeltaTime);
		if (Lerper.Value == Lerper.TargetValue)
		{
			PressedSwitch = CycleButton.IsClicked(player.player.touchinput, new Vector2(0f, Lerper.Value), 10f, 10f);
			if (ShowingSelectNameButton)
			{
				PressedUseThisName = USeButton.IsClicked(player.player.touchinput, new Vector2(0f, Lerper.Value), 10f, 10f);
			}
		}
	}

	public void DrawDisplayNameBTNS(SpriteBatch pointspritebatch)
	{
		CycleButton.DrawButton(pointspritebatch, new Vector2(0f, Lerper.Value));
		if (ShowingSelectNameButton)
		{
			USeButton.DrawButton(pointspritebatch, new Vector2(0f, Lerper.Value));
		}
	}
}
