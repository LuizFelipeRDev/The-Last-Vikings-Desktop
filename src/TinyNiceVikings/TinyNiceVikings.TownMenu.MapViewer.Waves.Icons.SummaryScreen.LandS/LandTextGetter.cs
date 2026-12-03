using SEngine.Localization;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.LandS;

internal class LandTextGetter
{
	internal static string GetLandBattleText(RelicStatus relicstatus, out bool UseParagraph, bool ChainIsBroken, bool LandBattleIsAvailable_FromTimeCheck)
	{
		string text = " ";
		UseParagraph = false;
		if (relicstatus.Thisrelicstatus == RELICSTATUS.NOTHELD)
		{
			UseParagraph = true;
			return Localization.GetText(2086);
		}
		if (relicstatus.Thisrelicstatus != RELICSTATUS.HELDBYPLAYER)
		{
			UseParagraph = true;
			return Localization.GetText(2087);
		}
		if (relicstatus.BarricadeHealthRemaining > 0)
		{
			UseParagraph = true;
			return Localization.GetText(2088);
		}
		if (!LandBattleIsAvailable_FromTimeCheck)
		{
			UseParagraph = true;
			return Localization.GetText(2089);
		}
		if (relicstatus.ThisTownStatus == TOWNSTATUS.NeverTaken)
		{
			UseParagraph = true;
			return Localization.GetText(2090);
		}
		if (relicstatus.ThisTownStatus != TOWNSTATUS.Held)
		{
			UseParagraph = true;
			return Localization.GetText(2091);
		}
		UseParagraph = true;
		return Localization.GetText(2092);
	}
}
