namespace TinyNiceVikings.HeroInfo;

internal class HeroSkillAndStats
{
	public HEROSKILL heroskill;

	public float SkillValue;

	public float SkillValueatMaxLevel;

	public HeroSkillAndStats(HEROSKILL _heroskill, float _skillValue, float _skillvalueatMaxLevel)
	{
		heroskill = _heroskill;
		SkillValue = _skillValue;
		SkillValueatMaxLevel = _skillvalueatMaxLevel;
	}

	public float GetSkillValue(int HeroLevel)
	{
		return SkillValue + (SkillValueatMaxLevel - SkillValue) / (float)HeroData.MaximumHeroLevel_StartsAtZero * (float)HeroLevel;
	}
}
