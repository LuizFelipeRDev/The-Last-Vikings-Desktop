using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.PierGuy;

internal class PierGuyIntroText
{
	private static RandomizeRepeatLimiter randomizerForText;

	private static RandomizeRepeatLimiter randomizerForSpecialEventText;

	internal static string FirstText()
	{
		return Localization.GetText(2449);
	}

	internal static string BuildSeatText()
	{
		return Localization.GetText(2450);
	}

	internal static string MerchantText()
	{
		return Localization.GetText(2451);
	}

	internal static string LandBattleIntro()
	{
		return Localization.GetText(2452);
	}

	internal static string IntroduceColoPostRaid()
	{
		return Localization.GetText(2453);
	}

	internal static string GetTextForBoatIntro(Player player)
	{
		if (randomizerForText == null)
		{
			randomizerForText = new RandomizeRepeatLimiter(20, 20);
		}
		if (player.stats.TotalRaidsAttempted < 10 && randomizerForText.Age.Length > 10)
		{
			randomizerForText = new RandomizeRepeatLimiter(10, 10);
		}
		string result = " ";
		switch (randomizerForText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			result = Localization.GetText(2454);
			break;
		case 1:
			result = Localization.GetText(2455);
			break;
		case 2:
			result = Localization.GetText(2456);
			break;
		case 3:
			result = Localization.GetText(2457);
			break;
		case 4:
			result = Localization.GetText(2458);
			break;
		case 5:
			result = Localization.GetText(2459);
			break;
		case 6:
			result = Localization.GetText(2460);
			break;
		case 7:
			result = Localization.GetText(2461);
			break;
		case 8:
			result = Localization.GetText(2462);
			break;
		case 9:
			result = Localization.GetText(2463);
			break;
		case 10:
			result = Localization.GetText(2464);
			break;
		case 11:
			result = Localization.GetText(2465);
			break;
		case 12:
			result = Localization.GetText(2466);
			break;
		case 13:
			result = Localization.GetText(2467);
			break;
		case 14:
			result = Localization.GetText(2468);
			break;
		case 15:
			result = Localization.GetText(2469);
			break;
		case 16:
			result = Localization.GetText(2470);
			break;
		case 17:
			result = Localization.GetText(2471);
			break;
		case 18:
			result = Localization.GetText(2472);
			break;
		case 19:
			result = Localization.GetText(2473);
			break;
		}
		if (GameFlags.IsSongkran)
		{
			if (randomizerForSpecialEventText == null)
			{
				randomizerForSpecialEventText = new RandomizeRepeatLimiter(13, 13);
			}
			result = randomizerForSpecialEventText.GetNextIndex(Game1.Rnd) switch
			{
				0 => Localization.GetText(2474), 
				1 => Localization.GetText(2475), 
				2 => Localization.GetText(2476), 
				3 => Localization.GetText(2477), 
				4 => Localization.GetText(2478), 
				5 => Localization.GetText(2479), 
				6 => Localization.GetText(2480), 
				7 => Localization.GetText(2481), 
				8 => Localization.GetText(2482), 
				9 => Localization.GetText(2483), 
				10 => Localization.GetText(2484), 
				11 => Localization.GetText(2485), 
				_ => Localization.GetText(2486), 
			};
		}
		if (GameFlags.IsValentines)
		{
			switch (Game1.Rnd.Next(0, 10))
			{
			case 0:
				result = "So, we are celebrating Valentines! Lets take our love to our enemies. I know we have to fight them because that's the design of the game, but at least we have good intentions right?";
				break;
			case 1:
				result = "Valentines! I feel the romance in the air, or can I just smell you? Are you wearing a scent? Is that for a special someone? I think it's nice, but if I can smell it inside this game, you may well have overdone it a bit.";
				break;
			case 2:
				result = "Do vikings even celebrate Valentines? The first link between love and St Valentine was a poem by Chaucer written in the 14th Century. Seeing as we exist in the 8th to 11th century, then this doesn't make a lot of sense!";
				break;
			case 3:
				result = "I believe in a thing called love, just listen to the rhythm of your heart....";
				break;
			case 4:
				result = "You know I heard in Japan, men get given gifts on Valentines, and they don't need to give anything in return until one month later. I wish I was japanese Today.";
				break;
			case 5:
				result = "I have taken a viking to you.";
				break;
			case 6:
				result = "You should hunt for Maria and Colo, they have a special romantic gift during this Valentines period.";
				break;
			case 7:
				result = "For this was on seynt Volantynys day, Whan euery bryd comyth there to chese his make. That was the first ever romantic thing written about Valentines, Chaucer was terrible at spelling.";
				break;
			case 8:
				result = "In the future, 190 million cards will be sent on Valentines in the USA every year, thats a lot of trees. I think the wood would be better spent on arrows for piercing the hearts of our loves ones.";
				break;
			case 9:
				result = "Do you like valentines day? On one side I want to be romantic, on the other I feel like romance shouldn't happen because of the date on a calendar... I am sure restaurants and card manufacturers are very happy though.";
				break;
			}
		}
		if (player.stats.PVPBattlesTotal > 0 && Game1.Rnd.Next(0, 20) == 0)
		{
			result = Localization.GetText(2487);
		}
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipWeapon)
		{
			result = Localization.GetText(2488);
		}
		else if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowBarry)
		{
			result = Localization.GetText(2489);
		}
		else if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle)
		{
			result = Localization.GetText(2490);
		}
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.RateGame)
		{
			GameFlags.SetBlockDialogueButtons(SetToThis: true);
			result = Localization.GetText(2491);
		}
		return result;
	}
}
