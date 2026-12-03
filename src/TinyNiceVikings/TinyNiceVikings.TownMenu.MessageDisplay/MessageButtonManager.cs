using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MessageDisplay;

internal class MessageButtonManager
{
	private UITextButton OKButton;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	public MessageButtonManager()
	{
		OKButton = ButtonGetter.GetOKButton();
		OKButton.vLocation.X -= 80f;
		OKButton.vLocation.Y = 642f;
		OKButton.vLocation.Y -= 80f;
		OKButton.vLocation.Y += 80f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 512f, 0f, 1f);
		Offset = new Vector2(lerper.Value, 0f);
	}

	public bool UpdateMessageButtonManager(Player player, float DeltaTime, bool IsLastPage)
	{
		bool result = false;
		Offset = new Vector2(lerper.Value, 0f);
		if (IsLastPage)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			result = OKButton.IsClicked(player.player.touchinput, Vector2.Zero);
			if (player.inputmap.BackTapped)
			{
				result = true;
				player.inputmap.ConsumBackButton();
			}
		}
		return result;
	}

	public void DrawMessageButtonManager(SpriteBatch pointspritebatch, Vector2 ExtraOffset)
	{
		if (lerper.Value < 510f)
		{
			OKButton.DrawButton(pointspritebatch, ExtraOffset);
		}
	}
}
