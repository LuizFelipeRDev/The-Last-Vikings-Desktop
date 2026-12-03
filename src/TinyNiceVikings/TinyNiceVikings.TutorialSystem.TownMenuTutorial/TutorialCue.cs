using TinyNiceVikings.VikingCharacters.VillagePeople;

namespace TinyNiceVikings.TutorialSystem.TownMenuTutorial;

internal class TutorialCue
{
	public string Text;

	public VillagePeoplePerson vikingvillageperson;

	public TutorialCue(string text, VillagePeoplePerson villageperson)
	{
		Text = text;
		vikingvillageperson = villageperson;
	}
}
