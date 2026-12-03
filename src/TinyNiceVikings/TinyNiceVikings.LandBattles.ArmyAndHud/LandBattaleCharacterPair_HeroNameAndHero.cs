using PixelCharacter;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.LandBattles.ArmyAndHud;

internal class LandBattaleCharacterPair_HeroNameAndHero
{
	public Character Character_ref;

	private HEROTYPE herotype;

	public LandBattaleCharacterPair_HeroNameAndHero(Character heropixcha, HEROTYPE _herotype)
	{
		Character_ref = heropixcha;
		herotype = _herotype;
	}

	public bool AddXP(int XP_To_Add, Player player)
	{
		return player.herostatusinfo.herostatuses[(int)herotype].AddXP_CalledDuringLandBattleOnly(XP_To_Add);
	}
}
