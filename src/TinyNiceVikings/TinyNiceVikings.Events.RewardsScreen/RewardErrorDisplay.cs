using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.Events.RewardsScreen;

internal class RewardErrorDisplay
{
	private ValkyrieWithTextBox valkyriewithtest;

	public RewardErrorDisplay()
	{
		valkyriewithtest = new ValkyrieWithTextBox("WE CANT FIND THIS REWARD INFORMATION! WHY? I HAVE NO IDEA...ITS A BIG BIG GIANT BUG, LIKE BIGGER THAN THE SPACE BUGS ON A LOW GRAVITY PLANET IN SPACE...SPACE BUGS ARE VERY SCARY, I SHOULD KNOW. ANYWAY, WHILE YOU MIGHT BE FEELING SAD ABOUT THIS BUG, JUST REMEMBER YOU DON'T HAVE SPOACE BUGS TO DEAL WITH. SO IT COULD BE WORSE RIGHT?!", new Vector2(-100f, 900f), new Vector2(100f, 450f), SpeechDirection.RIGHT, new Vector2(100f, 10f), LongerText: true);
	}

	public void FlyOff()
	{
		valkyriewithtest.FlyOff();
	}

	public bool UpdateRewardErrorDisplay(float DeltaTime)
	{
		return valkyriewithtest.UpdateValkyrieWithTextBox(DeltaTime);
	}

	public void DrawRewardErrorDisplay(SpriteBatch pointspritebatch)
	{
		valkyriewithtest.DrawValkyrieWithTextBox(pointspritebatch);
	}
}
