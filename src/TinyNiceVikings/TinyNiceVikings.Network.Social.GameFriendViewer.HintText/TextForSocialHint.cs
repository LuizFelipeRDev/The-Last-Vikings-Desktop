using SEngine.Localization;

namespace TinyNiceVikings.Network.Social.GameFriendViewer.HintText;

internal class TextForSocialHint
{
	internal static string GetText(FRIENDSLISTVIEWERTYPE thisviewtype, ref int Index, ref bool IsFinalEntry)
	{
		string result = "";
		if (thisviewtype == FRIENDSLISTVIEWERTYPE.SelectNemesis)
		{
			result = GetNemesisExplanaition(ref Index, ref IsFinalEntry);
		}
		return result;
	}

	internal static string GetNemesisExplanaition(ref int Index, ref bool IsFinalEntry)
	{
		string text = Localization.GetText(1265);
		if (Index == 1)
		{
			text = Localization.GetText(1266);
		}
		if (Index == 2)
		{
			text = Localization.GetText(1267);
		}
		if (Index > 2)
		{
			text = Localization.GetText(1268);
			IsFinalEntry = true;
		}
		Index++;
		return text;
	}
}
