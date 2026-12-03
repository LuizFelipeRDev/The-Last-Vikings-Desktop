using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.PreBattleDisplay;

internal class PreBattleButtons
{
	private UITextButton backbutton;

	private UITextButton Playbutton;

	private LerpHandler_Float lerper;

	private LerpHandler_Float rightbuttonlerper;

	private Vector2 Offset;

	public PreBattleButtons()
	{
		backbutton = ButtonGetter.GetBackButton();
		Playbutton = new UITextButton("PLAY");
		Playbutton.vLocation = new Vector2(874f, 675f);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		Offset = new Vector2(lerper.Value, 0f);
		rightbuttonlerper = new LerpHandler_Float();
		rightbuttonlerper.SetLerp(SetStartingSize: false, 1024f, 0f, 3f);
	}

	public void Exit()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
	}

	public void UpdatePreBattleButtons(float DeltaTime, Player player, out bool PressedBack, out bool PressedPlay, Vector2 ExtraOffset)
	{
		PressedBack = false;
		PressedPlay = false;
		lerper.UpdateLerpHandler(DeltaTime);
		rightbuttonlerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(lerper.Value, 0f) + ExtraOffset;
		if (Offset.X == 0f)
		{
			PressedBack = backbutton.IsClicked(player.player.touchinput, Offset);
			if (player.inputmap.BackTapped)
			{
				PressedBack = true;
				player.inputmap.ConsumBackButton();
			}
			PressedPlay = Playbutton.IsClicked(player.player.touchinput, Offset);
		}
	}

	public void DrawPreBattleButtons(SpriteBatch pointspritebatch, Vector2 SidewaysOffset)
	{
		backbutton.DrawButton(pointspritebatch, SidewaysOffset);
		Playbutton.DrawButton(pointspritebatch, SidewaysOffset);
	}
}
