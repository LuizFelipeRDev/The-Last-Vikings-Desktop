using System.Collections.Generic;
using SEngine.Objects;

namespace TinyNiceVikings.TownMenu.MessageDisplay.LeaderboardRelicSmashed;

internal class LeaderboardRelicSmashTextGetter
{
	private static RandomizeRepeatLimiter randomizerForSmashText;

	private static RandomizeRepeatLimiter randomizerForMercyText;

	internal static List<string> GetTextForLeaderbaordSmash(bool IsMercy, string Attacker_PlayerName, int HeroIDUsedByAttacker, int TotalTimesThisPlayerHasBeatenYou, int TheirSmashes, int TheirMercy, int YourSmashes, int YourMercies)
	{
		if (randomizerForSmashText == null)
		{
			randomizerForSmashText = new RandomizeRepeatLimiter(10, 10);
			randomizerForMercyText = new RandomizeRepeatLimiter(10, 10);
		}
		List<string> list = new List<string>();
		switch (randomizerForSmashText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			list.Add(Attacker_PlayerName + " Just beat your longest run! As a reward, Odin granted them the power to destroy one of your relics if they wanted to!");
			list.Add("The question is, what did " + Attacker_PlayerName + " Decide to do!");
			list.Add("To find out, tap the screen!");
			break;
		case 1:
			list.Add(Attacker_PlayerName + " beat your best score, You should try to sail further and beat them back!");
			list.Add("As a reward to them, they get to decide whether or not they want to destroy one of your relics!");
			list.Add("The question is, is " + Attacker_PlayerName + " really your friend? I guess you are about to find out!");
			break;
		case 2:
			list.Add(Attacker_PlayerName + " Beat your score! They somehow managed to row further than you ever had!");
			list.Add("Odin, with the help of some game programmers has given " + Attacker_PlayerName + " the power to smash one of your relics!");
			list.Add("Will they or won't they!?");
			break;
		case 3:
			list.Add("Leaderboard update! " + Attacker_PlayerName + " Has Beaten your score! what does this mean?");
			list.Add("If you like to keep your relics, you might want to contact " + Attacker_PlayerName + " just to be on the safe side in future!");
			list.Add("Do you think they will smash your relic? or be a true friend and show you mercy? I think " + Attacker_PlayerName + " is probably a nice person.");
			break;
		case 4:
			list.Add(Attacker_PlayerName + " is your friend, but also they are your competitor, in fact, they just beat your best single player distance score!");
			list.Add("when your friends beat you, they get a choice, leave you alone... or smash one of your relics!");
			list.Add("what do you think " + Attacker_PlayerName + " will choose to do?");
			break;
		case 5:
			list.Add("You thought you were better at the last vikings than " + Attacker_PlayerName + ". well guess what, they just beat your best single player distaince!");
			list.Add("So, what will you do? fight back or just let things be. Are you OK with " + Attacker_PlayerName + " being higher than you on the leaderboard?");
			list.Add("I guess you might be, it depends on whether they smash your relic or not.");
			break;
		case 6:
			list.Add(Attacker_PlayerName + " Has beaten your best score! You should seek vengeance, or sit back at marvel at their skill and acknowledge that he is the better player.");
			list.Add("I guess letting them be depends on whether or not they decided to add insult to injury by smashing your relic!?");
			list.Add("Will " + Attacker_PlayerName + " Destroy your relic? tap to find out!");
			break;
		case 7:
			list.Add(Attacker_PlayerName + " is now ahead of you in the leaderboards!");
			list.Add("They were given a choice, destroy your relic, or not! so what did they do?");
			break;
		case 8:
			list.Add("Why would you smash a relic? well it's fun that's why! some people think it's mean! Odin is really curious which way the mortals will go when making this choice.");
			list.Add("A part of this grand experiment in human Psychology is about to be determined by " + Attacker_PlayerName + ". They just beat your best score, and were offered the choice!");
			list.Add("What did " + Attacker_PlayerName + " decide to do?");
			break;
		case 9:
			list.Add("Wow! " + Attacker_PlayerName + " Must be a really good freind! good at rowing anyway! They just beat your score.");
			list.Add("Will they destroy your relic? I know odin likes to destroy relics, do you think " + Attacker_PlayerName + " Is a kind of God?");
			break;
		}
		return list;
	}
}
