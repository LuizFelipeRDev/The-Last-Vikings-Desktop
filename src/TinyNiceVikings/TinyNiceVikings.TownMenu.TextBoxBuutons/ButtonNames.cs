using SEngine.Localization;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu.TextBoxBuutons;

internal class ButtonNames
{
	internal static string GetButtonText(ButtonType buttontype)
	{
		string result = "";
		switch (buttontype)
		{
		case ButtonType.No:
			result = Localization.GetText(1492);
			break;
		case ButtonType.Yes:
			result = ((menuStateManager.menustate != MenuState.Pier && menuStateManager.menustate != MenuState.PierSetUp && menuStateManager.menustate != MenuState.ReturnFromRaid) ? ((menuStateManager.menustate != MenuState.BoatYard && menuStateManager.menustate != MenuState.BoatYardSetUp) ? ((menuStateManager.menustate != MenuState.TownHub && menuStateManager.menustate != MenuState.TownHubSetUp) ? Localization.GetText(1497) : Localization.GetText(1496)) : Localization.GetText(1495)) : ((TownTutorialManager.activetowntutorial != ActiveTownTutorial.ShowBarry) ? Localization.GetText(1494) : Localization.GetText(1493)));
			break;
		case ButtonType.Done:
			result = Localization.GetText(1498);
			break;
		}
		return result;
	}
}
