using SEngine.Localization;
using TinyNiceVikings.VikingCharacters.VillagePeople;

namespace TinyNiceVikings.TutorialSystem.TownMenuTutorial;

internal class TownMenuTutorialData
{
	internal static TutorialCue[] GetTutorialText(ActiveTownTutorial towntutorial)
	{
		TutorialCue[] result = new TutorialCue[0];
		if (towntutorial == ActiveTownTutorial.Introduction)
		{
			result = new TutorialCue[2]
			{
				new TutorialCue(Localization.GetText(2179), VillagePeoplePerson.TutorialGuy),
				new TutorialCue(Localization.GetText(2180), VillagePeoplePerson.TutorialGuy)
			};
		}
		return result;
	}
}
