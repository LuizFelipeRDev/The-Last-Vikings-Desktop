using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD;

internal class NemesisStealTextManager
{
	private bool Active = false;

	private ValkyrieWithTextBox valkyriewithtest;

	public void Activate()
	{
		Active = true;
		valkyriewithtest = new ValkyrieWithTextBox(NemesisLossTextGetter.GetNemesisEventText(), new Vector2(-100f, 900f), new Vector2(100f, 450f), SpeechDirection.RIGHT, new Vector2(100f, 10f));
	}

	public bool UpdateNemesisStealTextManager(float DeltaTime, Player player)
	{
		bool result = false;
		if (Active)
		{
			valkyriewithtest.UpdateValkyrieWithTextBox(DeltaTime);
			if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
			{
				result = valkyriewithtest.AutoCompletText();
			}
		}
		return result;
	}

	public void DrawNemesisStealTextManager(SpriteBatch pointspritebatcj)
	{
		if (Active)
		{
			valkyriewithtest.DrawValkyrieWithTextBox(pointspritebatcj);
		}
	}
}
