namespace TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent.TravelCalculator;

internal class MBp
{
	public int Index;

	public int Level;

	public int EvolveLevel;

	public bool IsHero;

	public bool Ex;

	public MBp(int _Level, int _Index, int _EvolveLevel, bool _IsHero, bool _Ex)
	{
		Level = _Level;
		Index = _Index;
		EvolveLevel = _EvolveLevel;
		IsHero = _IsHero;
		Ex = _Ex;
	}
}
