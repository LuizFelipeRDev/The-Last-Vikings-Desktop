namespace TinyNiceVikings.HeroInfo.HeroSpecials;

internal class HeroSkillAndLevelPair
{
	public HEROSKILL heroskill;

	public int HeroLevel;

	public HeroSkillAndLevelPair(HEROSKILL _heroskill, int _HeroLevel)
	{
		heroskill = _heroskill;
		HeroLevel = _HeroLevel;
	}
}
