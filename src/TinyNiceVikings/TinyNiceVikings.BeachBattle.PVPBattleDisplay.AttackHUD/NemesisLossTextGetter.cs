using TinyNiceVikings.PVPRaid.Oponent;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD;

internal class NemesisLossTextGetter
{
	internal static string GetNemesisEventText()
	{
		string displayName = OponentManager.currentoponent.DisplayName;
		int num = Game1.Rnd.Next(0, 4);
		string result = displayName + " Set you as their nemesis, You will remain their nemesis until " + displayName + " decides to switch their target to someone else.";
		switch (num)
		{
		case 0:
			result = displayName + " Has Set you as their nemesis! why did they do this to you!? maybe you attacked them too much, or perhaps they think you have a lot of loot worth taking! Regardless of the reason you will remain as their nemesis until " + displayName + " Switches their nemesis target to another one of their friends.";
			break;
		case 1:
			result = displayName + " Set you as their nemesis target! Revenge is often an incentive for people to set you as their nemesis! if you did nothing to upsate " + displayName + " Then perhaps they are just an opportunist! whatever the reason, there is nothing you can do, apart from try again when you think they may have swapped you to someone else.";
			break;
		case 2:
			result = "You are the nemesis of " + displayName + ". They set you as their nemesis target, this means when you attack them they automatically defend against you and take some of your loot! You will remain the nemesis of " + displayName + " Until they decide to swap their nemesis target to someone else.";
			break;
		}
		return result;
	}
}
