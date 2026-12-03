namespace TinyNiceVikings.HeroInfo;

internal class HeroLocationInfo
{
	public int StartingWave;

	public int EndingWave;

	public int MainTownIndex;

	public int TownRange;

	public int RartyWeight;

	public int Rarity;

	public HeroLocationInfo(int _StartingWave, int _EndingWave, int _MainTownIndex, int _TownRange_ZeroMeansHeroWillSpawnInOneTownOnly, int _RartyWeight_IfAHeroIsFoundInThisTown_WhatAreThechancesOfItBeingThisOneOverAnotherOne, int _Rarity_ChanceOfSkippingHeroFind_ifThisHeroSelected)
	{
		StartingWave = _StartingWave;
		EndingWave = _EndingWave;
		MainTownIndex = _MainTownIndex;
		TownRange = _TownRange_ZeroMeansHeroWillSpawnInOneTownOnly;
		RartyWeight = _RartyWeight_IfAHeroIsFoundInThisTown_WhatAreThechancesOfItBeingThisOneOverAnotherOne;
		Rarity = _Rarity_ChanceOfSkippingHeroFind_ifThisHeroSelected;
	}
}
