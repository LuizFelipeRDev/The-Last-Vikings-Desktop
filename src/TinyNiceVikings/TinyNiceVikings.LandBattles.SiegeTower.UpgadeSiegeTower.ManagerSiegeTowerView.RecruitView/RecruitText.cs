using SEngine.Objects;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.RecruitView;

internal class RecruitText
{
	private static RandomizeRepeatLimiter randomizerForIntro;

	private static RandomizeRepeatLimiter randomizerForPurchase;

	private static RandomizeRepeatLimiter randomizerForSubPurchase;

	internal static string GetIntroText()
	{
		bool flag = false;
		if (randomizerForIntro == null)
		{
			flag = true;
			randomizerForIntro = new RandomizeRepeatLimiter(5, 5);
		}
		string result = "Hi!";
		switch (randomizerForIntro.GetNextIndex(Game1.Rnd))
		{
		case 0:
			result = "I am contemplating about how we can possibly fit any more people in this space! it seems pretty cramped. I know! bunk beds... or maybe quadruple bunks, what do you think?";
			break;
		case 1:
			result = "This space is pretty small, but we can always fit more viking troops in, so long as you can help me with the resources required to build their required furniture.";
			break;
		case 2:
			result = "Just give me a some nails, a hammer and time, and I can build anything! but now my focus is making more space for more vikings to make us more awesome! I can picture hundreds of vikings running across the fields of our enemies! It's a glorious sight!";
			break;
		case 3:
			result = "I am great at building small furniture that will fit into this small space, it's a shame that I can't optimize the size of a viking! but for now we just keep on squeezing them in!";
			break;
		case 4:
			result = "This is the greatest thing for me, getting to solve the problems of 3 dimenional space to squeeze in more people. it's like playing that russian puzzle game from the future that the guy in the tunnel of time showed me on his gameperson equality based handheld console. I can't remember the name, Tetrids or something.";
			break;
		case 5:
			result = "Wow, there is no space here, but I am sure we can fit more people in somehow. from outside, no one will ever know how cramped it is! we seem to be giving a lot of space to the heroes, but not much to the recruits. I think this is the beginning of a class based society, and I will do my best to stop it";
			break;
		case 6:
			result = "I have found out that we can make more space if vikings sleep in shifts! seems like a great idea doesn't it!? but to do so, I still need to build a clock and a time card system so people know when they can sleep.";
			break;
		case 7:
			result = "By Adding more beds, we can have more vikings living out here ready for battle! ready to throw away their lives all in the name of conquest! and keeping the viking lineage alive! it's totally worth it.";
			break;
		case 8:
			result = "I talked to the vikings, they don't seem to mind the living conditions. they are just happy to be out here fighting! I think they would sleep outside under the stars given the opportunity, but that would make the place messy, and they might get attacked by some of the monsters that this land holds!";
			break;
		case 9:
			result = "Let's build more beds for viking recruits, they are amazing at helping us expand our lands! Having them here gives me people to talk to! Which is always super fun, I like to hear about the city of oslo, I have never been there... it isn't actually called oslo yet, but they assured me, one day it will be.";
			break;
		}
		if (flag)
		{
			result = "I can upgrade the siegetower to hold an additional standard viking unit! it costs resources for me to build something for them to sleep on, and ensure there is a space at the table to eat at! each viking recruit adds their strength to your land battle army!";
		}
		return result;
	}

	internal static string getPurchasedText(bool WasUpgrade)
	{
		if (randomizerForPurchase == null)
		{
			randomizerForPurchase = new RandomizeRepeatLimiter(5, 5);
			randomizerForSubPurchase = new RandomizeRepeatLimiter(10, 10);
		}
		string result = "Hi!";
		if (WasUpgrade)
		{
			switch (randomizerForPurchase.GetNextIndex(Game1.Rnd))
			{
			case 0:
				result = "And just like that we have another place for a viking recruit to sleep! Don't ask me how I did it, I just did.";
				break;
			case 1:
				result = "How many feet does a viking need? five! two to use when running, and three more square ones to live in.";
				break;
			case 2:
				result = "yes, just like that we have additional capacity for our army! more viking recruits means more power, more power means more victory!";
				break;
			case 3:
				result = "I have another room for a viking, fully constructed! we shall celebrate tonight! I say a room, but that's an exaggeration. at least it is a space..";
				break;
			case 4:
				result = "How many vikings can we squeeze in here? well it's one more than it was yesterday! congratulations on enlarging the size of your army!";
				break;
			}
		}
		else
		{
			switch (randomizerForSubPurchase.GetNextIndex(Game1.Rnd))
			{
			case 0:
				result = "Thanks, I am one step closer to letting another bunk be installed in the barracks.";
				break;
			case 1:
				result = "We just need to keep at this, then we will be able to house another viking recruit in our siege tower! why doesn't our siege tower do any actual sieging? perhaps it will be in an update, but for now it just looks like a big threatening caravan.";
				break;
			case 2:
				result = "Another viking bunk is nearly ready, we just need to do a bit more work and we will be able to take another viking to war!";
				break;
			case 3:
				result = "Vikings need beds, and places to eat, and places to store their bear combs, and we are a little bit closer to building another one! Are you as happy as me? I hope so, happiness should be our primary goal in life. but not at the expense of others, don't you agree? But, I do like killing enemies, that makes me happy, I am so conflicted!";
				break;
			case 4:
				result = "One more step towards having another viking in our army! let's keep this up!!!";
				break;
			case 5:
				result = "We are a lot closer to building a new viking bed, and enlarging our army! how big can an army be!? I have no idea, I guess it depends how many we can fit on screen.";
				break;
			case 6:
				result = "Eric told me that he is happy with my work. Eric is a great guy, it's funny though, I would have thought he would be called erik with a K. anyway, thanks for investing the resources required! only a little further now and we will have another viking in our midsts!";
				break;
			case 7:
				result = "I am a little closer to increasing our army capacity! don't give up now! thanks.";
				break;
			case 8:
				result = "I am proud to be a viking arkitekt doing the arkitekiting of our interiors for our battle halls! a bit more work and we will be able to expand our army further!";
				break;
			case 9:
				result = "I think we need more resources to finish up this new bunk! but when it's done we will have a bigger army! the bigger the better, and that's what my brother told me about his beard.";
				break;
			}
		}
		return result;
	}
}
