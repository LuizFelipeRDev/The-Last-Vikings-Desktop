using TinyNiceVikings.Pets.InGame;

namespace TinyNiceVikings.Gashapon.PetG;

internal class PetGachaData
{
	public int Rarity;

	public int FindingweightAgainstOtherPets;

	public PETTYPE pettype;

	public int StartingStage;

	public int EndingStageStage;

	public int StartingWave;

	public int EndingWave;

	public PetGachaData(int _Rarity, int _FindingweightAgainstOtherPets, PETTYPE _pettype, int _StartingStage, int _EndingStageStage, int _StartingWave, int _EndingWave)
	{
		Rarity = _Rarity;
		FindingweightAgainstOtherPets = _FindingweightAgainstOtherPets;
		pettype = _pettype;
		StartingStage = _StartingStage;
		EndingStageStage = _EndingStageStage;
		StartingWave = _StartingWave;
		EndingWave = _EndingWave;
	}
}
