using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.AchievementDisplay;

internal class CheevsCancelButton
{
	private UITextButton backbutton;

	private LerpHandler_Float lerper;

	private float Pause;

	public CheevsCancelButton()
	{
		backbutton = ButtonGetter.GetBackButton();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -512f, 0f, 3f);
	}

	public bool UpdateCheevsCancelButton(Vector2 Offset, float DeltaTime, Player player)
	{
		bool flag = false;
		if (Pause > 0f)
		{
			Pause -= DeltaTime;
		}
		else
		{
			lerper.UpdateLerpHandler(DeltaTime);
			if (lerper.Value == 0f && Offset.Y == 0f)
			{
				flag = backbutton.IsClicked(player.player.touchinput, Offset);
				if (player.inputmap.BackTapped)
				{
					flag = true;
					player.inputmap.ConsumBackButton();
				}
				if (flag)
				{
					lerper.SetLerp(SetStartingSize: false, 0f, -1000f, 3f);
				}
			}
		}
		return flag;
	}

	public void DrawCheevsCancelButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.X += lerper.Value;
		Offset.Y = 0f;
		backbutton.DrawButton(pointspritebatch, Offset);
	}
}
