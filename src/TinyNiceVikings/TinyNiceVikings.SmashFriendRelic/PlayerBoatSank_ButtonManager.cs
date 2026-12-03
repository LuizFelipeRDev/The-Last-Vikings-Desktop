using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.SmashFriendRelic;

internal class PlayerBoatSank_ButtonManager
{
	private UITextButton OKButton;

	public LerpHandler_Float lerper;

	public PlayerBoatSank_ButtonManager()
	{
		OKButton = ButtonGetter.GetOKButton();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 512f, 0f, 3f);
	}

	public void Exit()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, 512f, 3f);
	}

	public bool updatePlayerBoatSank_ButtonManager(float DeltaTime, Player player)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		if (lerper.Value == 0f)
		{
			result = OKButton.IsClicked(player.player.touchinput, Vector2.Zero);
		}
		return result;
	}

	public void DrawPlayerBoatSank_ButtonManager(SpriteBatch pointspritebatch)
	{
		OKButton.DrawButton(pointspritebatch, new Vector2(lerper.Value, 0f));
	}
}
