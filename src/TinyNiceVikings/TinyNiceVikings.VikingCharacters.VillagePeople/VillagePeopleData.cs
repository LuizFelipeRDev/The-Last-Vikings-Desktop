using Microsoft.Xna.Framework;

namespace TinyNiceVikings.VikingCharacters.VillagePeople;

internal class VillagePeopleData
{
	internal static float TextBoxAlpha = 1f;

	internal static Rectangle GetVillagePeopleRectum(VillagePeoplePerson villageperson)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		switch (villageperson)
		{
		case VillagePeoplePerson.PierGuy_Y:
			result = ((!GameFlags.IsSongkran) ? new Rectangle(664, 990, 13, 17) : new Rectangle(886, 344, 16, 25));
			break;
		case VillagePeoplePerson.BoatYardGuy_M:
			result = new Rectangle(568, 1010, 13, 14);
			break;
		case VillagePeoplePerson.WeaponsAndRecruitmentGuy_C:
			result = new Rectangle(604, 995, 11, 12);
			break;
		case VillagePeoplePerson.OptionsLady:
			result = new Rectangle(473, 1007, 18, 17);
			break;
		case VillagePeoplePerson.DefaaultPlayerViking:
			result = new Rectangle(638, 1008, 18, 16);
			break;
		case VillagePeoplePerson.TutorialGuy:
			result = new Rectangle(638, 1008, 18, 16);
			break;
		case VillagePeoplePerson.BartenderLady:
			result = new Rectangle(524, 991, 15, 15);
			break;
		}
		return result;
	}
}
