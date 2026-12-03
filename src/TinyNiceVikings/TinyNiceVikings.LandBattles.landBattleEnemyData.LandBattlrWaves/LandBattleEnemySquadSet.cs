using System.Collections.Generic;
using SEngine.Localization;
using TinyNiceVikings.LandBattles.landBattleEnemyData.UnitTypes;

namespace TinyNiceVikings.LandBattles.landBattleEnemyData.LandBattlrWaves;

internal class LandBattleEnemySquadSet
{
	public List<LandBattleUnitPair> UnitsForThisSquad;

	public SQUADHEADINGTYPE squadname;

	public LandBattleEnemySquadSet(SQUADHEADINGTYPE _squadname = SQUADHEADINGTYPE.BARBARIANS)
	{
		squadname = _squadname;
		UnitsForThisSquad = new List<LandBattleUnitPair>();
	}

	public void AddUnitPair(LandBattleEnemyUnit _unittype, int MinCount, int MaxCount, bool _IsBoss_cantalk = false)
	{
		if (MinCount > MaxCount)
		{
			int num = MinCount;
			MinCount = MaxCount;
			MaxCount = num;
		}
		LandBattleUnitPair item = new LandBattleUnitPair(_unittype, Game1.Rnd.Next(MinCount, MaxCount), _IsBoss_cantalk);
		UnitsForThisSquad.Add(item);
	}

	internal static string GetSquadNameToString(SQUADHEADINGTYPE squadtype)
	{
		string result = " ";
		switch (squadtype)
		{
		case SQUADHEADINGTYPE.BARBARIANS:
			result = Localization.GetText(899);
			break;
		case SQUADHEADINGTYPE.TREEMONSTER:
			result = Localization.GetText(900);
			break;
		case SQUADHEADINGTYPE.TOWNVILLIAGERS:
			result = Localization.GetText(901);
			break;
		case SQUADHEADINGTYPE.TRIBALDWELLERS1:
			result = Localization.GetText(902);
			break;
		case SQUADHEADINGTYPE.TRIBALDWELLERS2:
			result = Localization.GetText(903);
			break;
		case SQUADHEADINGTYPE.TRIBALDWELLERS1BOSS:
			result = Localization.GetText(904);
			break;
		case SQUADHEADINGTYPE.TRIBALDWELLERS2BOSS:
			result = Localization.GetText(905);
			break;
		case SQUADHEADINGTYPE.MADBULL:
			result = Localization.GetText(906);
			break;
		case SQUADHEADINGTYPE.COWWHISPERER:
			result = Localization.GetText(907);
			break;
		case SQUADHEADINGTYPE.ODYSSEUS:
			result = Localization.GetText(908);
			break;
		case SQUADHEADINGTYPE.TROJANHORSE:
			result = Localization.GetText(909);
			break;
		case SQUADHEADINGTYPE.REDCASTLEKNIGHTS:
			result = Localization.GetText(910);
			break;
		case SQUADHEADINGTYPE.REDSIEGETOWERCOMMANDER:
			result = Localization.GetText(911);
			break;
		case SQUADHEADINGTYPE.VALKYRIETRIBE:
			result = Localization.GetText(912);
			break;
		case SQUADHEADINGTYPE.VALKYRIETRIBELEADER:
			result = Localization.GetText(913);
			break;
		case SQUADHEADINGTYPE.CAPTAINTOAD:
			result = Localization.GetText(914);
			break;
		case SQUADHEADINGTYPE.DESERTIMP:
			result = Localization.GetText(915);
			break;
		case SQUADHEADINGTYPE.ANGRYDESERTIMP:
			result = Localization.GetText(916);
			break;
		case SQUADHEADINGTYPE.BEN:
			result = Localization.GetText(917);
			break;
		case SQUADHEADINGTYPE.DESERTDWELLERS:
			result = Localization.GetText(918);
			break;
		case SQUADHEADINGTYPE.EGYPTIANSOLDIERS:
			result = Localization.GetText(919);
			break;
		case SQUADHEADINGTYPE.HORUS:
			result = Localization.GetText(920);
			break;
		case SQUADHEADINGTYPE.ANTHILLVILLAGERS:
			result = Localization.GetText(921);
			break;
		case SQUADHEADINGTYPE.SANDWORM:
			result = Localization.GetText(922);
			break;
		case SQUADHEADINGTYPE.ANTHILLBOSS:
			result = Localization.GetText(923);
			break;
		case SQUADHEADINGTYPE.STONEMONSTER:
			result = Localization.GetText(924);
			break;
		case SQUADHEADINGTYPE.SASQUASH:
			result = Localization.GetText(925);
			break;
		case SQUADHEADINGTYPE.GHOSTVIKINGS:
			result = Localization.GetText(926);
			break;
		case SQUADHEADINGTYPE.GHOSTVIKINGBOSS:
			result = Localization.GetText(927);
			break;
		case SQUADHEADINGTYPE.CASTLEKNIGHTS:
			result = Localization.GetText(928);
			break;
		case SQUADHEADINGTYPE.BLUECASTLEKNIGHTS:
			result = Localization.GetText(929);
			break;
		case SQUADHEADINGTYPE.FLOWERVILLAGERS:
			result = Localization.GetText(930);
			break;
		case SQUADHEADINGTYPE.QUEENBEE:
			result = Localization.GetText(931);
			break;
		case SQUADHEADINGTYPE.GIANTCANNONMONSMEG:
			result = Localization.GetText(932);
			break;
		case SQUADHEADINGTYPE.SKYVILLAGERS:
			result = Localization.GetText(933);
			break;
		case SQUADHEADINGTYPE.BABYSKYDRAGON:
			result = Localization.GetText(934);
			break;
		case SQUADHEADINGTYPE.SKYDRAGON:
			result = Localization.GetText(935);
			break;
		case SQUADHEADINGTYPE.SHRINEVILLAGERS:
			result = Localization.GetText(936);
			break;
		case SQUADHEADINGTYPE.WHITEDRAGON:
			result = Localization.GetText(937);
			break;
		case SQUADHEADINGTYPE.GOLDENCASTLEKNIGHTS:
			result = Localization.GetText(938);
			break;
		case SQUADHEADINGTYPE.GOLDENCASTLECOMMANDER:
			result = Localization.GetText(939);
			break;
		case SQUADHEADINGTYPE.ESKIMOTRIBE:
			result = Localization.GetText(940);
			break;
		case SQUADHEADINGTYPE.WINTERTROLL:
			result = Localization.GetText(941);
			break;
		case SQUADHEADINGTYPE.YETI:
			result = Localization.GetText(942);
			break;
		case SQUADHEADINGTYPE.DWARFKNIGHTBOSS:
			result = Localization.GetText(943);
			break;
		case SQUADHEADINGTYPE.SILVERGOLDCASTLEKNIGHTS:
			result = Localization.GetText(944);
			break;
		case SQUADHEADINGTYPE.TEEPEEBARBARIANS:
			result = Localization.GetText(945);
			break;
		case SQUADHEADINGTYPE.WARDOGS:
			result = Localization.GetText(946);
			break;
		case SQUADHEADINGTYPE.TROLLS:
			result = Localization.GetText(947);
			break;
		case SQUADHEADINGTYPE.NEOLITHICVILLAGERS:
			result = Localization.GetText(948);
			break;
		case SQUADHEADINGTYPE.NEOLITHICSHAMANBOSS:
			result = Localization.GetText(949);
			break;
		case SQUADHEADINGTYPE.BLACKHORNVIKINGS:
			result = Localization.GetText(950);
			break;
		case SQUADHEADINGTYPE.BLACKHORNVIKINGSBOSS:
			result = Localization.GetText(951);
			break;
		case SQUADHEADINGTYPE.BABYHOGGLY:
			result = Localization.GetText(952);
			break;
		case SQUADHEADINGTYPE.HYROKKIN:
			result = Localization.GetText(953);
			break;
		case SQUADHEADINGTYPE.NATANDHRIMFAXI:
			result = Localization.GetText(954);
			break;
		case SQUADHEADINGTYPE.MOOSEBOSS:
			result = Localization.GetText(955);
			break;
		case SQUADHEADINGTYPE.MOOSECULT:
			result = Localization.GetText(956);
			break;
		case SQUADHEADINGTYPE.STRANGETINYMONSTERS:
			result = Localization.GetText(957);
			break;
		case SQUADHEADINGTYPE.MONSTERBREEDER:
			result = Localization.GetText(958);
			break;
		case SQUADHEADINGTYPE.TINYDICEADVENTURER:
			result = Localization.GetText(959);
			break;
		case SQUADHEADINGTYPE.FLAMINGMONKEYS:
			result = Localization.GetText(2748);
			break;
		case SQUADHEADINGTYPE.PLANTATIONOWNER:
			result = Localization.GetText(2749);
			break;
		}
		return result;
	}
}
