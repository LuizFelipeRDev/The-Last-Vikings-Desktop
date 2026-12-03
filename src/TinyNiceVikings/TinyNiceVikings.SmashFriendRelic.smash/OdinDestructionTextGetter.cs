namespace TinyNiceVikings.SmashFriendRelic.smash;

internal class OdinDestructionTextGetter
{
	internal static string GetOdinFailedToSmashRelicText(Player player)
	{
		string result = "OH, YOU ALSO DON'T GET TO KEEP YOUR HIGH SCORE! WHICH IS ESPECIALLY SAD, SEEING AS YOU BEAT ONE OF YOUR FRIENDS!";
		if (player.livestats.LeaderboardFriendsJustBeaten.Count == 1)
		{
			string playerDisplayName = player.livestats.LeaderboardFriendsJustBeaten[0].PlayerDisplayName;
			switch (Game1.Rnd.Next(0, 11))
			{
			case 0:
				result = "Well, that's a shame, even though you beat " + playerDisplayName + " you can't log your score, because you lost your ship to the sea!";
				break;
			case 1:
				result = "Sinking your ship, might seem fun at the time, but in this instance it means that your score won't be registered on the server, which means " + playerDisplayName + " remains above you on the leaderboards!";
				break;
			case 2:
				result = "Welcome to the highscore relic smashing area, sadly you shouldn't be here because your ship was lost to the waves! This means " + playerDisplayName + " remains undefeated!";
				break;
			case 3:
				result = "All that hard rowing should have given you a chance of inflicting damage on " + playerDisplayName + ". But no, you could only do that if you managed not to sink your ship!";
				break;
			case 4:
				result = "This is interesting, " + playerDisplayName + " had a worse score than you. are they actually your real friend? or one of those fake facebook friends you keep around just for curiosities sake? anyway, your victory won't be recorded, because you lost your ship!";
				break;
			case 5:
				result = "On line 1138 of the last vikings rule sheet, it clearly states that no high score will be recorded if you sink your boat. This is especially sad, as in this case you would have beaten " + playerDisplayName + "!";
				break;
			case 6:
				result = "I Odin, have come to this mortal land to mock you briefly. you had it all in your hands! victory was yours, even " + playerDisplayName + " had been defeated! but then, you went and threw it all away by sinking your boat!";
				break;
			case 7:
				result = playerDisplayName + " was ready to feel the sorrow of slipping beneath you on the leaderboard, but no! you had to go and sink your ship, I actually feel a bit sad, I think you are better then they are at this game, so you deserve the victory!";
				break;
			case 9:
				result = "You are the greatest rower I have ever seen! even better than " + playerDisplayName + ". Oh wait, it says here that you lost your ship, well sadly that means " + playerDisplayName + " will stay above you! Your score will only be recorded if you bring your boat back in one piece.";
				break;
			case 10:
				result = "Are you OK? all that fire and dragons and stuff had me worried for a minute! Oh you are, well OK, stop sinking those ships! in this case you had " + playerDisplayName + "! You were above him! then you lost everything by sinking! still there is always next time! Ganbatte!... wait, I am not japanese, I mean good luck.";
				break;
			}
		}
		else
		{
			string text = player.livestats.LeaderboardFriendsJustBeaten.Count.ToString() ?? "";
			switch (Game1.Rnd.Next(0, 7))
			{
			case 0:
				result = "You beat your friend, " + text + "! it's a shame none of those scores will be registered, you shoud try to keep your boat above water next time and finish a raid!";
				break;
			case 1:
				result = "Wow! What an amazing run! you managed to beat your friend, " + text + ". I must say, I was watching the whole thing! it was so exciting, so why did you have to sink your boat!? I know you can do it next time!";
				break;
			case 2:
				result = "Well that's disappointing! you beat " + text + " but you lost your vessel to the waves. I know you can do it next time! I know because I am Odin and I know everything!";
				break;
			case 3:
				result = "It's heartening to know you have the raw skill to defeat your friend, " + text + ". it's just a shame that you didn't keep your boat above water for long enough to reach safety, as a result no one will hear of your amazing run! you will be able to do it next time!";
				break;
			case 4:
				result = "I know you beat " + text + ", but sadly we don't store the scores of people who sink their boats. I think the game designers at Springloaded are very mean for making this rule, you should write to them and complain.";
				break;
			case 5:
				result = "It's stunning, you are so graceful on the water, you glide like a hydra! anyway, you even though you beat " + text + ", sadly it won't count for anything, as your boat is now resting at the bottom of the ocean waiting to be recovered by friendly old poseidon.";
				break;
			case 6:
				result = "Your friends should be afraid of you! I know you can beat their scores again if you try harder, to think " + text + " were defeated this run! next time, just try to keep your boat above water so we can register the score!";
				break;
			}
		}
		return result;
	}
}
