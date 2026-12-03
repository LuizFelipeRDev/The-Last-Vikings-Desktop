using SEngine.Objects;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.BeachBattle.HeroFinding;

internal class HeroFindingTextData
{
	private static RandomizeRepeatLimiter randomizerForAliveText;

	private static RandomizeRepeatLimiter randomizerForDeadText;

	internal static string GetStringForHeroReveal(HEROTYPE herotype, Player player)
	{
		if (randomizerForAliveText == null)
		{
			randomizerForAliveText = new RandomizeRepeatLimiter(10, 10);
			randomizerForDeadText = new RandomizeRepeatLimiter(10, 10);
		}
		bool flag = true;
		string result = "";
		string heroTypeToString = HeroNames.GetHeroTypeToString(herotype);
		if (flag)
		{
			switch (randomizerForAliveText.GetNextIndex(Game1.Rnd))
			{
			case 0:
				result = heroTypeToString + " Has been found in this town, he has decided to join your Army!";
				break;
			case 1:
				result = heroTypeToString + " was so impressed by your heroics that they decided to join your army!";
				break;
			case 2:
				result = heroTypeToString + " Thinks that being a viking is better than not being a viking, so has joined you!";
				break;
			case 3:
				result = heroTypeToString + " has been coerced into joining your army.";
				break;
			case 4:
				result = heroTypeToString + " Has been convinced to join you!";
				break;
			case 5:
				result = heroTypeToString + " Has had enough of being on the losing side! so will join your army.";
				break;
			case 6:
				result = heroTypeToString + " Is ready to join your ranks as a Viking!";
				break;
			case 7:
				result = heroTypeToString + " Has been lost for several years! and is at last rejoined with the vikings!";
				break;
			case 8:
				result = heroTypeToString + " Is now more than happy to become a viking!";
				break;
			case 9:
				result = heroTypeToString + " is underwhelmed by the battle tactics of the townsfolk, and so has decided to defect and become a Viking!";
				break;
			}
		}
		else
		{
			switch (randomizerForDeadText.GetNextIndex(Game1.Rnd))
			{
			case 0:
				result = heroTypeToString + " Spirit has been found wondering in this town, he can now return to the living!";
				break;
			case 1:
				result = heroTypeToString + " is a lost soul wandering through this town, now he can return to a mortal form and join your army again!";
				break;
			case 2:
				result = heroTypeToString + " has been a lost soul since his death, now you have found him, he can return to his mortal form!";
				break;
			case 3:
				result = heroTypeToString + " has been found, and is ready to return to his mortal form, fresh from valhalla and ready for battle!";
				break;
			case 4:
				result = heroTypeToString + " was lost in the spirit world since losing his life to the ocean! but now you have discovered him wondering these lands, he can rejoin you!";
				break;
			case 5:
				result = heroTypeToString + " Is ready to return to your army from the beyond!";
				break;
			case 6:
				result = heroTypeToString + " has been found! his spirit ready to return to a mortal form!";
				break;
			case 7:
				result = heroTypeToString + " Is no longer content to be dead! they have been given a new opportunity to battle by your side once again!";
				break;
			case 8:
				result = heroTypeToString + " has been found, their ghost is mortal once again!";
				break;
			case 9:
				result = heroTypeToString + " Is no longer a lost soul, you have ended their journey in purgatory, now they will return to fight by your side once again!";
				break;
			}
		}
		return result;
	}
}
