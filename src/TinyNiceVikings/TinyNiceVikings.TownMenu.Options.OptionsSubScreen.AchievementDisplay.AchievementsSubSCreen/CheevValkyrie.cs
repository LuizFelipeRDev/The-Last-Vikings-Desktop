using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.AchievementDisplay.AchievementsSubSCreen;

internal class CheevValkyrie
{
	private ValkyrieWithTextBox valkyriewithtest;

	public CheevValkyrie(int IndexOfAchievement, Player player, bool CanClaimReward)
	{
		valkyriewithtest = new ValkyrieWithTextBox(CheeveDescription.GetDescription(IndexOfAchievement, player, CanClaimReward), new Vector2(100f, 900f), new Vector2(200f, 500f), SpeechDirection.RIGHT, new Vector2(100f, 0f));
	}

	public void Exit()
	{
		valkyriewithtest.FlyOff();
	}

	public void UpdateCheevValkyrie(float DeltaTime)
	{
		valkyriewithtest.UpdateValkyrieWithTextBox(DeltaTime);
	}

	public void DrawCheevValkyrie(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		valkyriewithtest.DrawValkyrieWithTextBox(pointspritebatch, Offset);
	}
}
