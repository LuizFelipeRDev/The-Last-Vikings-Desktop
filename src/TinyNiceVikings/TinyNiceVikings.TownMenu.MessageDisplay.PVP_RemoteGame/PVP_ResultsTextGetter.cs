using System.Collections.Generic;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.MessageDisplay.PVP_RemoteGame;

internal class PVP_ResultsTextGetter
{
	internal static List<string> GetTextForPVPRemoteWin(string PlayerNameWhoBeatYou, string NameOfAlly, LootType loottype, bool PVPForceUnlocked)
	{
		List<string> list = new List<string>();
		int num = Game1.Rnd.Next(0, 10);
		if (string.IsNullOrEmpty(NameOfAlly))
		{
			switch (num)
			{
			case 0:
				list.Add(PlayerNameWhoBeatYou + " Used his superior viking army to defeat you on the shores of your land!");
				break;
			case 1:
				list.Add(PlayerNameWhoBeatYou + " TOOK TO THE OCEAN, AND CAME TO YOUR SHORE... THEY SAW... AND THEY CONQUERED!");
				break;
			case 2:
				list.Add(PlayerNameWhoBeatYou + " DEEMED YOUR DEFENCES WEAK ENOUGH TO ATTACK, THEIR TRAINED ARMY DEFEATED YOU!");
				break;
			case 3:
				list.Add(PlayerNameWhoBeatYou + " FOUGHT LONG AND HARD, THE BATTLE WAS GRUESOME AND EPIC! BUT ULTIMATELY YOUR FORCES FELL TO THEIR SUPERIOR POWERS!");
				break;
			case 4:
				list.Add(PlayerNameWhoBeatYou + " HAS BEEN PREPARING TO LAY SIEGE TO YOUR LAND FOR MANY MOONS. THEY DEFEATED YOUR FORCES, AND FLED WITH YOUR DIGNITY! WELL NOT REALLY, YOUR DIGNITY IS SAFE, AND NOTHING, NOT EVEN THIS GAME CAN TAKE THAT FROM YOU!");
				break;
			case 5:
				list.Add(PlayerNameWhoBeatYou + " HAS ATTACKED YOU! SADLY THIS TIME, YOUR FORCES WERE DEFEATED BY THEIR SUPERIOR POWER.");
				break;
			case 6:
				list.Add(PlayerNameWhoBeatYou + " HAS ATTACKED YOUR VILLAGE! YOUR ARMY TRIED TO DEFEND AGAINST THEM, BUT YOU WERE DEFEATED. IF YOU REALLY WANT TO STOP " + PlayerNameWhoBeatYou + " WHY NOT SET THEM AS YOUR NEMESIS!");
				break;
			case 7:
				list.Add(PlayerNameWhoBeatYou + " HAS LAID SIEGE TO YOUR BEACH, THEY DEFEATED YOU THIS TIME! BUT DON'T ACCEPT DEFEAT! GROW YOUR ARMY AND SEEK REVENGE! REVENGE IS A STRONG WORD ISN'T IT! WE DON'T WANT TO INSPIRE ANY BAD FEELINGS BETWEEN YOU AND " + PlayerNameWhoBeatYou + ".");
				break;
			case 8:
				list.Add(PlayerNameWhoBeatYou + " LAUNCHED AN OFFENSIVE AGAINST YOU, DO YOU THINK THEIR OFFENSIVE WAS OFFENSIVE? IF SO, SET " + PlayerNameWhoBeatYou + " AS YOUR NEMESIS.");
				break;
			case 9:
				list.Add(PlayerNameWhoBeatYou + " HAS ATTACKED YOU AND WON! THIS IS NOT THE FIRST TIME, AND IT WONT BE THE LAST! BUILD YOUR ARMY STRENGTH OR SET " + PlayerNameWhoBeatYou + " AS YOUR NEMESIS TO BETTER DEFEND AGAINST THEM!");
				break;
			}
		}
		else
		{
			switch (num)
			{
			case 0:
				list.Add(PlayerNameWhoBeatYou + " ALLIED WITH " + NameOfAlly + " TO DEFEAT YOU!");
				break;
			case 1:
				list.Add(PlayerNameWhoBeatYou + " ALLIED WITH " + NameOfAlly + " WHO MAY OR MAY NOT BE THEIR FREIND! HOWEVER TOGETHER THEY WERE ABLE TO DEFEAT YOU!");
				break;
			case 2:
				list.Add(PlayerNameWhoBeatYou + " COMBINED THEIR FORCES WITH " + NameOfAlly + " TO STRIKE TERROR INTO THE HEARTS OF YOUR VIKING ARMY, WHO FLED THE BATTLE TO FIND SAFETY IN THE WOODS.");
				break;
			case 3:
				list.Add(PlayerNameWhoBeatYou + " JOINED WITH " + NameOfAlly + " TO CRUSH YOUR ARMY! IT WAS A PRETTY UNFAIR FIGHT, BUT THAT'S WAR.");
				break;
			case 4:
				list.Add(PlayerNameWhoBeatYou + " USED THE STRENGTH OF " + NameOfAlly + " ALONG WITH THEIR OWN TO OVERCOME YOUR DEFENCES! HOW DO YOU FEEL ABOUT " + PlayerNameWhoBeatYou + " NOW?");
				break;
			case 5:
				list.Add(PlayerNameWhoBeatYou + " AND THE ARMY OF " + NameOfAlly + " TOOK TO THE SEAS IN THE EARLY LIGHT, USING THE COVER OF ASYNCHRONOUS GAMEPLAY AND THEIR OVERPOWERED ARMY TO CRUSH YOU! WHY NOT SET " + PlayerNameWhoBeatYou + " AS YOUR NEMESIS TO BLOCK THEM FROM ATTACKING YOU?");
				break;
			case 6:
				list.Add(PlayerNameWhoBeatYou + " WITH HELP FROM " + NameOfAlly + " MANAGED TO DEFEAT YOU! WHY NOT FIGHT BACK AGAINST THEM!? OR SET " + PlayerNameWhoBeatYou + " AS YOUR NEMESIS SO THEY CAN NEVER DO THIS AGAIN!");
				break;
			case 7:
			{
				string text = PlayerNameWhoBeatYou + " ULTIZED THE ASSISTANCE OF " + NameOfAlly + " TO DEFEAT YOU! THIS IS FAIRLY UNFAIR, BUT FAIRNESS ISN'T A FACTOR WHEN DETERMINING HOW YOU WILL FARE IN A BATTLE, IT ALL COMES DOWN TO RAW POWER.";
				if (Game1.Rnd.Next(0, 20) == 0)
				{
					text += " BY THE WAY, RAW POWER IS A GREAT STOOGES ALBUM, IN CASE YOU HAVEN'T HEARD IT.";
				}
				list.Add(text);
				break;
			}
			case 8:
				list.Add(PlayerNameWhoBeatYou + " ALLIED WITH " + NameOfAlly + " TO DESTROY YOUR FORCES, AND STEAL YOUR LOOT... THE BEST WAY TO STOP THIS HAPPENING IS TO SPEND YOUR LOOT AS SOON AS YOU GET IT!");
				break;
			case 9:
				list.Add(PlayerNameWhoBeatYou + " WITH HELP FROM " + NameOfAlly + " DEFEATED YOU IN A GREAT BATTLE. IT WAS MORE EPIC THAN A SCENE FROM A TOLKIEN BOOK... IN FACT SEEING AS THIS GAME IS HAPPENING BEFORE TOLKEIN WAS BORN, THIS BATTLE INSPIRED HIM TO WRITE THOSE BOOKS IN THE FIRST PLACE. YOU SHOULD BE PROUD OF YOUR IMPACT ON THE LITERARY WORKS OF THE FUTURE.");
				break;
			}
		}
		if (PVPForceUnlocked)
		{
			list.Add("PVP Has now been unlocked");
		}
		return list;
	}

	internal static List<string> GetTextForPVPRemoteLoss(string PlayerNameWhoBeatYou, string NameOfAlly, Player player, bool PVPForceUnlocked)
	{
		List<string> list = new List<string>();
		int num = Game1.Rnd.Next(0, 10);
		if (string.IsNullOrEmpty(NameOfAlly))
		{
			switch (num)
			{
			case 0:
				list.Add(PlayerNameWhoBeatYou + " ATTEMPTED TO BATTLE YOU! BUT YOU ARE SO EPIC AND POWERFUL THAT THEY FLED FROM YOUR GARGANTUAN STRENGTH!");
				break;
			case 1:
				list.Add(PlayerNameWhoBeatYou + " ENGAGED YOU IN A BATTLE! BUT YOUR SUPER-POWERS AND DEDICATION TO TRAINING YOUR ARMY RESULTED IN YOU FORCING THEM INTO RETREAT!");
				break;
			case 2:
				list.Add(PlayerNameWhoBeatYou + " THOUGHT THEY COULD CRUSH YOU IN A BATTLE! THEY LOST AS YOU ARE BETTER THAN THEM, WELL IN THIS GAME AT LEAST! IN REAL LIFE I AM SURE YOU ARE SIMILARLY BALANCED INDIVIDUALS WITH A HEALTHY RESPECT FOR EACH OTHER.");
				break;
			case 3:
				list.Add(PlayerNameWhoBeatYou + " TOOK TO THE OCEAN TO FIGHT YOU, AND YOU WON! NO DOUBT THIS IS A HUGE BLOW FOR THEM... BUT THEY WILL BE BACK! A BATTLE CAN BE OVER, BUT THE WAR IS NEVER OVER!");
				break;
			case 4:
				list.Add(PlayerNameWhoBeatYou + " TRIED TO SNEAK IN AND STEAL YOUR LOOT! YOU MANAGED TO CRUSH THEM BEFORE THEY MADE A DENT IN YOUR RESERVES! YOU AND YOUR ARMY ARE PRETTY GREAT! OR AT LEAST " + PlayerNameWhoBeatYou + " THINKS SO.");
				break;
			case 5:
			{
				string text = PlayerNameWhoBeatYou + " TRIED TO FIGHT YOU, BUT LOST! YOU ARE FULL OF AWESOME! YOUR DEDICATION TO YOUR VILLAGE HAS MADE ERIC AND ALL THE OTHER VIKINGS PROUD TO BE LEAD BY YOU, THE MIGHTY GAME PLAYER!";
				if (!string.IsNullOrEmpty(player.socialData.GetMainDisplayName()))
				{
					text = text + " THEY SHOUT " + player.socialData.GetMainDisplayName() + " IN APPRECIATION, BUT THEIR TINY VOICES ARE NOT LOUD ENOUGH TO ESCAPE THE MAGNETIC POWER OF YOUR DEVICE'S SPEAKER.";
				}
				list.Add(text);
				break;
			}
			case 6:
				list.Add(PlayerNameWhoBeatYou + " WAS COURAGEOUS ENOUGH TO ATTEMPT TO ATTACK YOU. BUT THEIR POWER WAS IN NO WAY ENOUGH TO OVERCOME THE WEIGHT OF YOUR POWERS! NOT THAT POWER WEIGHS ANYTHING, IT'S A METAPHOR FOR SOMETHING BIG... BUT POWER ISN'T BIG EITHER. YOU CAN'T MEASURE POWER IN ANY WAYS OTHER THAN VICTORY!");
				break;
			case 7:
				list.Add(PlayerNameWhoBeatYou + " TRIED TO BATTLE AGAINST YOU. YOUR ARMY TURNED UP THE NON-SUCK AND TURNED DOWN THE POWER OF LOSS, RESULTING IN AN EPIC VICTORY FOR YOU, SO " + PlayerNameWhoBeatYou + " RAN AWAY FULL OF FEAR, OR MILD DISAPPOINTMENT!");
				break;
			case 8:
				list.Add(PlayerNameWhoBeatYou + " WAS STUPID ENOUGH TO TAKE YOU ON IN A BATTLE TO THE DEATH! UNFORTUNATELY THEY DIED. BUT REMEMBER THIS IS A GAME, NO ONE REALLY DIES. APART FROM THE TINY VIKINGS, THEY DIE. THEIR POOR LITTLE DIGITAL VIKING SOULS SIT IN THE HALLS OF DIGITAL VALHALLA, BUT YOU NEED AN INTERNET CONNECTION FOR THEM TO GET THERE SO THEY ARE NOT TRAPPED ON YOUR DEVICE FOREVER.");
				break;
			case 9:
				list.Add(PlayerNameWhoBeatYou + " BATTLED YOU AND LOST! THIS IS PROBABLY SOMEWHAT DISAPPOINTING FOR THEM! BUT NOT FOR YOU! YOU ARE THE BEST VIKING COMMANDER AT COMMANDING, AND VIKING TRAINER AT TRAINING, AND THE BEST VIKING WEAPON FORGER AT FORGING, AND THE BEST VIKING STRATEGIST AT STRATEGIZING. YOU GET THE IDEA, YOU DON'T SUCK!");
				break;
			}
		}
		else
		{
			switch (num)
			{
			case 0:
				list.Add(PlayerNameWhoBeatYou + " Was allied with " + NameOfAlly + " But they still failed to defeat your army!");
				break;
			case 1:
				list.Add(PlayerNameWhoBeatYou + " with " + NameOfAlly + " attacked you. Despite the fact that two are usually better than one, in this case they weren't. TAKE THAT, LOGIC!");
				break;
			case 2:
				list.Add(PlayerNameWhoBeatYou + " and " + NameOfAlly + " Attacked you together, but you were still stronger! Your strength is like a mighty strong strengthy strong thing, perhaps you are some kind of super-viking. are you?");
				break;
			case 3:
				list.Add(PlayerNameWhoBeatYou + " allied with " + NameOfAlly + " and attempted to defeat you! perhaps together " + PlayerNameWhoBeatYou + " Thought they could win... in reality they could not. The power you wield is amazing! but rememeber, with great power comes great responsibility.");
				break;
			case 4:
				list.Add(PlayerNameWhoBeatYou + " fought alongside " + NameOfAlly + " against you, but much like the day destroys the night, you vanquished their best efforts!");
				break;
			case 5:
				list.Add(PlayerNameWhoBeatYou + " took to the seas with " + NameOfAlly + " hoping to steal your precious loot, they failed! why? because you are captain epicawesomegreatperson that's why!");
				break;
			case 6:
				list.Add(PlayerNameWhoBeatYou + " and " + NameOfAlly + " tried to raid your loot beach, but they lost against your better trained army! be vigilant! they will come back stronger and with more might than before!");
				break;
			case 7:
				list.Add(PlayerNameWhoBeatYou + " thought that with the help of " + NameOfAlly + " they could beat you! but no, their combined forces failed to make a dent in your defences. You are impervious to harm! unbeatable! uncrushable! the undisputed king/queen of the viking world! well until someone beats you at least.");
				break;
			case 8:
				if (!string.IsNullOrEmpty(player.socialData.GetMainDisplayName()))
				{
					list.Add(PlayerNameWhoBeatYou + " and " + NameOfAlly + " Said together we can beat " + player.socialData.GetMainDisplayName() + ", but oh, how wrong they were!");
				}
				else
				{
					list.Add(PlayerNameWhoBeatYou + " Was allied with " + NameOfAlly + " But they still failed to defeat your army!");
				}
				break;
			case 9:
				list.Add(PlayerNameWhoBeatYou + "'s AND " + NameOfAlly + "'s BATTLECRIES could be heard throughout your village, but your forces valiantly pushed them back! You are making a legend with your mighty army!");
				break;
			}
		}
		list.Add("Total PVP battles defended is now: " + player.stats.pvp_remoteBattlesDefendedAgainst_thisplayerWon_remoteplayerLost);
		if (PVPForceUnlocked)
		{
			list.Add("PVP Has now been unlocked");
		}
		return list;
	}

	internal static List<string> GetTextForNemesisLoss(string PlayerNameWhoBeatYou, Player player, bool PVPForceUnlocked)
	{
		List<string> list = new List<string>();
		switch (Game1.Rnd.Next(0, 10))
		{
		case 0:
			list.Add(PlayerNameWhoBeatYou + " TRIED TO RAID YOUR TOWN! BUT THEY WERE BLOCKED BY YOUR NEMESIS TRAINED MONSTER!");
			break;
		case 1:
			list.Add(PlayerNameWhoBeatYou + " UNLEASHED THEIR MIGHTIEST ATTACK ON YOU! BUT BEING YOUR NEMESIS MADE THEM SUCCUMB TO YOUR POWERFUL DEFENCES!");
			break;
		case 2:
			list.Add(PlayerNameWhoBeatYou + " Was thwarted by your nemesis setting! It's fun taking things from people who were trying to take things from you! instant karma. I wish instant karma applied to more things in life, like people who are mean to animals!");
			break;
		case 3:
			list.Add(PlayerNameWhoBeatYou + " Was surprised by your nemesis defences! Your prediction of their treachery was accurate!");
			break;
		case 4:
			list.Add(PlayerNameWhoBeatYou + " attempted to attack you, but your nemesis defence totally stopped them! they walked straight into your trap!");
			break;
		case 5:
			list.Add(PlayerNameWhoBeatYou + " believed you would not possibly defend against them, so they attacked, but your nemesis hunter banished them! and took their loot!");
			break;
		case 6:
			list.Add(PlayerNameWhoBeatYou + " was fended off by your nemesis hunter! your tactical mastery is without measure!");
			break;
		case 7:
			list.Add(PlayerNameWhoBeatYou + " came to destroy you! but you were prepared! your nemesis hunter was ready to crush them! Congratulations! you are awesome!");
			break;
		case 8:
			list.Add(PlayerNameWhoBeatYou + " Attacked you, but it backfired! your nemesis hunter defended against them! and now you have some of what they had!");
			break;
		case 9:
			list.Add(PlayerNameWhoBeatYou + " attacked you, thinking they had what it took to destroy you. but your friend never expected you to have set them as your nemesis! Your predictive powers are amazing! are you a mage?");
			break;
		}
		if (PVPForceUnlocked)
		{
			list.Add("PVP Has now been unlocked");
		}
		return list;
	}
}
