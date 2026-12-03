using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.RecruitGuy;

internal class RecruitGuyIntroText
{
	private static RandomizeRepeatLimiter randomizerForIntroText;

	internal static string GetTextForEquipWeaponTutorial(int Index)
	{
		string text = Localization.GetText(2419);
		if (Index == 1)
		{
			text = Localization.GetText(2420);
		}
		return text;
	}

	internal static string GetTextForEquipHeroTortial(int Index)
	{
		string text = Localization.GetText(2421);
		if (Index > 0)
		{
			text = Localization.GetText(2422);
		}
		return text;
	}

	internal static string getRecruitmentStoreClosedText()
	{
		return Localization.GetText(2423);
	}

	internal static string getRecruitmentStoreJustEquipedFirstWeapon()
	{
		return Localization.GetText(2424);
	}

	internal static string GetMainIntroText()
	{
		string result = "";
		if (randomizerForIntroText == null)
		{
			randomizerForIntroText = new RandomizeRepeatLimiter(11, 11);
		}
		switch (randomizerForIntroText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			result = Localization.GetText(2425);
			break;
		case 1:
			result = Localization.GetText(2426);
			break;
		case 2:
			result = Localization.GetText(2427);
			break;
		case 3:
			result = Localization.GetText(2428);
			break;
		case 4:
			result = Localization.GetText(2429);
			break;
		case 5:
			result = Localization.GetText(2430);
			break;
		case 6:
			result = Localization.GetText(2431);
			break;
		case 7:
			result = Localization.GetText(2432);
			break;
		case 8:
			result = Localization.GetText(2433);
			break;
		case 9:
			result = Localization.GetText(2434);
			break;
		case 10:
			result = Localization.GetText(2435);
			break;
		}
		if (GameFlags.IsValentines)
		{
			switch (Game1.Rnd.Next(0, 7))
			{
			case 0:
				result = "You know what I love in this romantic time of year, fighting our enemies! I love a good fight.";
				break;
			case 1:
				result = "Craft yourself a special weapon this valentines and show your love of defeating your enemies.";
				break;
			case 2:
				result = "Are you feeling romantic? well I am not! all the feelings people have makes them less interested in fighting! and that means I don't get as much business.";
				break;
			case 3:
				result = "This is the time when all our enemies are sharing gifts of love and having overpriced meals in overbooked restaurants. So now we should strike while their defences are down!";
				break;
			case 4:
				result = "Vikings is Love....Vikings is Life.";
				break;
			case 5:
				result = "I think we can feel love for different things. I feel love for battle and defeating enemies, so I am getting into the valentines spirit in my own way.";
				break;
			case 6:
				result = "I am married, my wife is a fierce viking. I never see her because she is out destroying villages. She makes me very proud.";
				break;
			}
		}
		return result;
	}
}
