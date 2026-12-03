using TinyNiceVikings.LandBattles.landBattleEnemyData.UnitTypes;

namespace TinyNiceVikings.LandBattles.landBattleEnemyData.LandBattlrWaves;

internal class LandBattleUnitPair
{
	public LandBattleEnemyUnit unittype;

	public int NumberOfUnitsOfThisTypeInSquad;

	public bool IsBossWillTalk;

	public LandBattleUnitPair(LandBattleEnemyUnit _unittype, int _Count, bool _IsBossWillTalk)
	{
		IsBossWillTalk = _IsBossWillTalk;
		unittype = _unittype;
		NumberOfUnitsOfThisTypeInSquad = _Count;
	}
}
