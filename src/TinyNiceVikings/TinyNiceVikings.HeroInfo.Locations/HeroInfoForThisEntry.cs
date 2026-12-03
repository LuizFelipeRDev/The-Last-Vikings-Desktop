namespace TinyNiceVikings.HeroInfo.Locations;

internal class HeroInfoForThisEntry
{
	public int HeroIndexeFoundInThisTown;

	public int WeightIAgainstOtherHeros;

	public int Rarity;

	public int StartingWave;

	public int EndingWave;

	public HeroInfoForThisEntry(int _HeroIndexeFoundInThisTown, int _WeightIAgainstOtherHeros, int _Rarity, int _StartingWave, int _EndingWave)
	{
		HeroIndexeFoundInThisTown = _HeroIndexeFoundInThisTown;
		WeightIAgainstOtherHeros = _WeightIAgainstOtherHeros;
		Rarity = _Rarity;
		StartingWave = _StartingWave;
		EndingWave = _EndingWave;
	}
}
