using SEngine.Localization;
using Spring.Comms;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.RecruitGuy;

internal class RecruitGuyHintText
{
	internal static string GetHeroHintText(ref int Index, Player player, ref bool ThisWasLastEntry)
	{
		string result = Localization.GetText(2436);
		if (Index == 1)
		{
			result = Localization.GetText(2437);
		}
		if (Index == 2)
		{
			result = GetStats();
		}
		if (Index == 3)
		{
			result = Localization.GetText(2438);
		}
		if (Index == 4)
		{
			result = Localization.GetText(2439);
		}
		if (Index == 5)
		{
			bool HasThisID = false;
			player.socialData.GetThisUID(SocialType.Facebook, out HasThisID);
			result = ((!HasThisID) ? Localization.GetText(2442) : (Localization.GetText(2440) + player.socialData.GetMainDisplayName() + Localization.GetText(2441)));
			ThisWasLastEntry = true;
		}
		Index++;
		return result;
	}

	internal static string GetWeapjnsHintText(ref int Index, ref bool ThisWasLastEntry)
	{
		ThisWasLastEntry = false;
		string result = Localization.GetText(2443);
		if (Index == 1)
		{
			result = Localization.GetText(2444);
		}
		else if (Index == 2)
		{
			result = Localization.GetText(2445);
		}
		else if (Index == 3)
		{
			result = GetStats();
		}
		else if (Index == 4)
		{
			ThisWasLastEntry = true;
			result = Localization.GetText(2446);
		}
		else if (Index > 4)
		{
			ThisWasLastEntry = true;
		}
		Index++;
		return result;
	}

	private static string GetStats()
	{
		return Localization.GetText(2447);
	}
}
