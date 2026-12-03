namespace TinyNiceVikings.Weapons;

internal class WeaponDropDataEntry
{
	public int DropWeight_RarityPercent;

	public int[] TownsFoundIn;

	public int StartingWave;

	public int EndingWave_UseSameAsPreviousIfOneWaveOnly;

	public WeaponDropDataEntry(int _DropWeight_RarityPercent, int[] _TownsFoundIn, int _StartingWave, int _EndingWave_UseSameAsPreviousIfOneWaveOnly)
	{
		DropWeight_RarityPercent = _DropWeight_RarityPercent;
		TownsFoundIn = _TownsFoundIn;
		StartingWave = _StartingWave;
		EndingWave_UseSameAsPreviousIfOneWaveOnly = _EndingWave_UseSameAsPreviousIfOneWaveOnly;
	}
}
