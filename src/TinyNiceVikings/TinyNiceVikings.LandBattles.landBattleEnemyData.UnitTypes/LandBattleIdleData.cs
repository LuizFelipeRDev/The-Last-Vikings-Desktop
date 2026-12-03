using Microsoft.Xna.Framework;

namespace TinyNiceVikings.LandBattles.landBattleEnemyData.UnitTypes;

internal class LandBattleIdleData
{
	internal static bool GetIdle(LandBattleEnemyUnit landbattleenemytype, out Rectangle IdleStartRecangle, out int IdleFrameCount, out float FrameRateMin, out float FrameRateMax)
	{
		bool result = false;
		FrameRateMax = 0f;
		FrameRateMin = 0f;
		IdleStartRecangle = new Rectangle(0, 0, 1, 1);
		IdleFrameCount = 0;
		switch (landbattleenemytype)
		{
		case LandBattleEnemyUnit.GiantQueenBee:
			result = true;
			IdleStartRecangle = new Rectangle(707, 358, 65, 52);
			IdleFrameCount = 1;
			FrameRateMin = 0.1f;
			FrameRateMax = 0.1f;
			break;
		case LandBattleEnemyUnit.DesertImp:
			result = true;
			IdleStartRecangle = new Rectangle(870, 410, 28, 29);
			IdleFrameCount = 3;
			FrameRateMin = 0.1f;
			FrameRateMax = 0.1f;
			break;
		case LandBattleEnemyUnit.AngryDesertImp:
			result = true;
			IdleStartRecangle = new Rectangle(754, 411, 28, 25);
			IdleFrameCount = 3;
			FrameRateMin = 0.1f;
			FrameRateMax = 0.1f;
			break;
		case LandBattleEnemyUnit.FlyingWolf:
			result = true;
			IdleStartRecangle = new Rectangle(0, 540, 153, 102);
			IdleFrameCount = 5;
			FrameRateMin = 0.1f;
			FrameRateMax = 0.1f;
			break;
		case LandBattleEnemyUnit.NatAndHrimFaxi:
			result = true;
			IdleStartRecangle = new Rectangle(379, 468, 61, 36);
			IdleFrameCount = 3;
			FrameRateMin = 0.1f;
			FrameRateMax = 0.1f;
			break;
		case LandBattleEnemyUnit.Sasquash:
			result = true;
			IdleStartRecangle = new Rectangle(813, 440, 52, 42);
			IdleFrameCount = 3;
			FrameRateMin = 0.1f;
			FrameRateMax = 0.1f;
			break;
		case LandBattleEnemyUnit.Yeti:
			result = true;
			IdleStartRecangle = new Rectangle(813, 483, 52, 42);
			IdleFrameCount = 3;
			FrameRateMin = 0.1f;
			FrameRateMax = 0.1f;
			break;
		case LandBattleEnemyUnit.FlamingMonkeys:
			result = true;
			IdleStartRecangle = new Rectangle(651, 438, 26, 38);
			IdleFrameCount = 5;
			FrameRateMin = 0.1f;
			FrameRateMax = 0.1f;
			break;
		case LandBattleEnemyUnit.PoopMonkeys:
			result = true;
			IdleStartRecangle = new Rectangle(687, 477, 20, 16);
			IdleFrameCount = 5;
			FrameRateMin = 0.1f;
			FrameRateMax = 0.1f;
			break;
		}
		if (FrameRateMax < FrameRateMin)
		{
		}
		return result;
	}
}
