using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.PVPRaid.OpponentPicker;

internal class OpponentPickerButtonManager
{
	private UITextButton btn;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	public OpponentPickerButtonManager()
	{
		btn = ButtonGetter.GetBackButton();
		btn.vLocation = new Vector2(200f, 560f + 80f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1204f, 0f, 3f);
	}

	public void Exit()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
	}

	public void LerpBackOn()
	{
		lerper.SetLerp(SetStartingSize: false, -1204f, 0f, 3f);
	}

	public bool UpdateOpponentPickerButtonManager(Player player, float DeltaTime)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		if (lerper.Value == 0f)
		{
			result = btn.IsClicked(player.player.touchinput, Vector2.Zero);
		}
		Offset = new Vector2(lerper.Value, 0f);
		return result;
	}

	public void DrawOpponentPickerButtonManager(SpriteBatch pointspritebatch)
	{
		btn.DrawButton(pointspritebatch, Offset);
	}
}
