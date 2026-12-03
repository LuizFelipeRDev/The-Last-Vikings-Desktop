using SEngine.Localization;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.SeaS;

internal class SeaTextGetter
{
	internal static string GetTextForSeaBattleDescription(RelicStatus relicstatus, out bool UseParagraph, bool ChainIsBroken, bool IsCheckPoint)
	{
		if (relicstatus == null)
		{
			UseParagraph = true;
			return "  ";
		}
		string text = " ";
		UseParagraph = true;
		if (relicstatus.Thisrelicstatus == RELICSTATUS.HELDBYPLAYER && ChainIsBroken)
		{
			if (!ChainIsBroken)
			{
				text = Localization.GetText(2065);
			}
			text = (IsCheckPoint ? Localization.GetText(2067) : Localization.GetText(2066));
		}
		else if (relicstatus.Thisrelicstatus == RELICSTATUS.NOTHELD)
		{
			if (IsCheckPoint)
			{
				text = Localization.GetText(2068);
				if (RouteSelectionManager.GetIndexForTown() == 0 && RouteSelectionManager.CurrentWave == 0)
				{
					text = Localization.GetText(2069);
				}
			}
			else
			{
				text = Localization.GetText(2070);
			}
		}
		else if (relicstatus.Thisrelicstatus == RELICSTATUS.DESTROYEDBYOTHERPLAYERBYROWINGFURTHER)
		{
			text = ((!IsCheckPoint) ? "" : Localization.GetText(2071));
			text += string.Format(Localization.GetText(2072), relicstatus.EnemyPlayerName);
		}
		else if (relicstatus.Thisrelicstatus == RELICSTATUS.DESTROYEDBYPLAYERSINKINGSHIP)
		{
			text = ((!IsCheckPoint) ? "" : Localization.GetText(2071));
			text += Localization.GetText(2073);
		}
		else if (IsCheckPoint)
		{
			text = Localization.GetText(2071);
			text += Localization.GetText(2074);
		}
		else
		{
			text = Localization.GetText(2075);
		}
		return text;
	}
}
