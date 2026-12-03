using SEngine.Localization;
using TinyNiceVikings.TownMenu.Options.owls;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.Options;

internal class OptionsLadySubScreenText
{
	internal static string GetOptionsLadyStringForSubScreen(OwlButtonType buttonType)
	{
		string result = "";
		if (buttonType == OwlButtonType.Support)
		{
			result = Localization.GetText(2518);
		}
		return result;
	}
}
