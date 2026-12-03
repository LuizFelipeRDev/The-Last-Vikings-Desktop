using SEngine.Objects;
using TinyNiceVikings.PVPRaid.Oponent;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner.Lose;

internal class LoseTextGetter
{
	private static RandomizeRepeatLimiter randomizerForText;

	internal static string GetLoseText()
	{
		if (randomizerForText == null)
		{
			randomizerForText = new RandomizeRepeatLimiter(5, 5);
		}
		string result = "YOUR TROOPS WERE SLAIN! AS A SIGN OF COMPASSION, " + OponentManager.currentoponent.DisplayName + " HAS BECOME YOUR ALLY IN YOUR NEXT BATTLE.";
		switch (randomizerForText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			result = "THE COST OF HUMAN LIFE WAS WITHOUT MEASURE, BUT AFTER REFLECTING DEEPLY ON THEIR ACTIONS, " + OponentManager.currentoponent.DisplayName + " DECIDED TO MAKE AMMENDS, AND WILL JOIN YOU AS YOUR ALLY IN YOUR NEXT BATTLE.";
			break;
		case 1:
			result = "AS THE FINAL SWORD SWUNG AND YOUR FINAL HERO FELL LIFELESS TO THE GROUND. " + OponentManager.currentoponent.DisplayName + " FELT REMORSE FOR WHAT THEY HAD DONE. TO MAKE AMMENDS, THEY DECIDED TO ALLY WITH YOU IN YOUR NEXT BATTLE!";
			break;
		case 2:
			result = "NO WORDS COULD DESCRIBE THE CRIES OF RAGE AS THE SHORE AWASHED WITH THE TEARS OF YOUR ARMY. IN A MOMENT OF MERCY, " + OponentManager.currentoponent.DisplayName + " WOULD FIND HONOUR WITH YOU IN YOUR NEXT BATTLE AS YOUR ALLY!";
			break;
		case 3:
			result = "THE LAST VIKING TRIED TO ESCAPE BUT A SWIFT ARROW QUICKLY DOWNED HIM TO THE FLOOR. IN A MOMENT'S SYMPATHY, " + OponentManager.currentoponent.DisplayName + " VOWED TO FIGHT BY YOUR SIDE AS YOUR ALLY IN YOUR NEXT GREAT BATTLE.";
			break;
		}
		return result;
	}
}
