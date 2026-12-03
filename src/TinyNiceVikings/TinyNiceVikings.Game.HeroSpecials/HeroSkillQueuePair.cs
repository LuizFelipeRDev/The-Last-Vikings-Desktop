using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Game.HeroSpecials;

internal class HeroSkillQueuePair
{
	public HEROSKILL heroskill;

	public int HeroLevel;

	public HeroSkillQueuePair(HEROSKILL _heroskill, int _HeroLevel)
	{
		heroskill = _heroskill;
		HeroLevel = _HeroLevel;
	}
}
