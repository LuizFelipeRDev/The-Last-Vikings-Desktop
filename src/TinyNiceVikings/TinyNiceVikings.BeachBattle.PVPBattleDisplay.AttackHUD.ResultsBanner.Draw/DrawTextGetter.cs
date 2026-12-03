using SEngine.Objects;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner.Draw;

internal class DrawTextGetter
{
	private static RandomizeRepeatLimiter randomizerForText;

	internal static string GetDrawText()
	{
		if (randomizerForText == null)
		{
			randomizerForText = new RandomizeRepeatLimiter(4, 4);
		}
		string result = "YOU FOUGHT BRAVELY BUT ULTIMATELY, THERE WAS JUST NO WAY FOR EITHER OF YOU TO PREVAIL.";
		switch (randomizerForText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			result = "YOUR ARMIES WERE PERFECTLY MATCHED! AS ADVERSARIES, YOU ARE LIKE THE SUN AND THE MOON.... FOREVER LOCKED IN A ENDLESS STRUGGLE AGAINST ONE ANOTHER.";
			break;
		case 1:
			result = "YOUR ARMIES OF INFINITE POWER BATTLED AGAINST EACH OTHER UNTIL THERE WAS NO WILL TO CARRY ON! THUS YOUR RETREAT WAS AT THE BEHEST OF ALL WHO VALUE TIME.";
			break;
		case 2:
			result = "THE BATTLE RAGED, BUT IT WAS AS IF TIME STOOD STILL, SWORD HIT SWORD, ARROW HIT SHIELD... NO ENEMY COULD GAIN THE UPPER HAND, SO EVENTUALLY A MUTUAL EXIT WAS CALLED UPON.";
			break;
		}
		return result;
	}
}
