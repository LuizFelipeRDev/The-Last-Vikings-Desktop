using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.TownMenu.Dailies.InternetMessage;

internal class NoInternetManager
{
	private bool Exiting;

	private ValkyrieWithTextBox valkyriewithtest;

	private float ResetTimer;

	public bool FoundInternetTime;

	public NoInternetManager()
	{
		valkyriewithtest = new ValkyrieWithTextBox(NoInternetText.GetNoInternetTextGetter(), new Vector2(-100f, -200f), new Vector2(100f, 450f), SpeechDirection.RIGHT, new Vector2(100f, 10f));
	}

	public bool UpdatNoInternetManager(Player player, float DeltaTime)
	{
		bool result = false;
		if (!Exiting)
		{
			ResetTimer += DeltaTime;
			if (ResetTimer > 10f)
			{
				Game1.timemanager.SmartForceGetTimeFromServer();
			}
			if (Game1.timemanager.IsCurrentlyUsingServerTime)
			{
				FoundInternetTime = true;
				Exit();
			}
		}
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			valkyriewithtest.AutoCompletText();
		}
		bool flag = valkyriewithtest.UpdateValkyrieWithTextBox(DeltaTime);
		if (Exiting && flag)
		{
			result = true;
		}
		return result;
	}

	public void Exit()
	{
		valkyriewithtest.FlyOff();
		Exiting = true;
	}

	public void DrawNoInternetManager(SpriteBatch pointspritebatch)
	{
		valkyriewithtest.DrawValkyrieWithTextBox(pointspritebatch);
	}
}
