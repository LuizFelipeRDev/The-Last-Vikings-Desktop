using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.Events.RewardsScreen.RewardVerify;

internal class WaitingForServerDisplay
{
	private ValkyrieWithTextBox valkyriewithtest;

	private bool HasHitTimeOut;

	public WaitingForServerDisplay()
	{
		HasHitTimeOut = false;
		valkyriewithtest = new ValkyrieWithTextBox(GetText(), new Vector2(-100f, 900f), new Vector2(100f, 450f), SpeechDirection.RIGHT, new Vector2(100f, 10f), LongerText: true);
	}

	private string GetText()
	{
		return "BEFORE WE CAN GIVE YOU YOUR REWARD, WE HAVE TO VALIDATE IT WITH THE SERVER! PLEASE WAIT A MOMENT.";
	}

	public void TimeOut()
	{
		if (!HasHitTimeOut)
		{
			valkyriewithtest.SetNewText("THIS IS TAKING A LONG TIME, MY WINGS ARE GETTING TIRED! YOU CAN WAIT IF YOU WANT... BUT REMEMBER, MY WINGS ARE GETTING TIRED! VERY VERY TIRED! JUST BECAUSE YOU CAN'T FLY, PERHAPS YOU FIND IT HARD TO EMPATHIZE! I ASSURE YOU, WING FATIGUE IS THE WORST KIND OF FATIGUE THERE IS!", SpeechDirection.RIGHT);
		}
	}

	public void ClaimComplete()
	{
		HasHitTimeOut = true;
		valkyriewithtest.SetNewText("CONGRATULATIONS ON YOUR REWARD!", SpeechDirection.RIGHT);
	}

	public void FlyOff()
	{
		valkyriewithtest.FlyOff();
	}

	public bool UpdateWaitingForServerDisplay(float DeltaTime)
	{
		return valkyriewithtest.UpdateValkyrieWithTextBox(DeltaTime);
	}

	public void DrawWaitingForServerDisplay(SpriteBatch pointspritebatch)
	{
		valkyriewithtest.DrawValkyrieWithTextBox(pointspritebatch, Vector2.Zero, UseOscialtorForDraw: false);
	}
}
