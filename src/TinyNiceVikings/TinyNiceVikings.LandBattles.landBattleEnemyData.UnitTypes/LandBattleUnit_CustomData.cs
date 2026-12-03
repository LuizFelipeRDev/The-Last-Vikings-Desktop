using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.LandBattles.landBattleEnemyData.UnitTypes;

internal class LandBattleUnit_CustomData
{
	internal static Vector2 GetFirePosition_RelativeToDraworigin(LandBattleEnemyUnit landbattleunittype, out bool IsFlying, out float OscilalationScaleX, out float OscialationScaleY, out float OscillationSpeedX, out float OscillationSpeedY, out float FlightHeight)
	{
		Vector2 result = new Vector2(0f, -15f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		int num = Game1.Rnd.Next(0, 2);
		IsFlying = false;
		OscilalationScaleX = 1f;
		OscialationScaleY = 2f;
		OscillationSpeedX = 1f;
		OscillationSpeedY = 1f;
		FlightHeight = 0f;
		switch (landbattleunittype)
		{
		case LandBattleEnemyUnit.TreeMonster:
			IsFlying = false;
			result = new Vector2(-10f, -55f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.WheatTreeMonster:
			IsFlying = false;
			result = new Vector2(-10f, -55f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.DarkTreeMonster:
			IsFlying = false;
			result = new Vector2(-10f, -55f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.BasicCanon:
			IsFlying = false;
			result = new Vector2(-20f, -50f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.AdvancedCannon:
			IsFlying = false;
			result = new Vector2(-20f, -50f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.BasicTrojanHorse:
			IsFlying = false;
			result = new Vector2(-30f, -50f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.FireTrojanHorse:
			IsFlying = false;
			result = new Vector2(-50f, -50f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.StoneMonster:
			IsFlying = false;
			result = new Vector2(-18f, -28f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.SandWorm:
			IsFlying = false;
			result = new Vector2(-18f, -20f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.HorusWithHorses:
			IsFlying = false;
			result = new Vector2(10f, -18f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.MadBull:
			IsFlying = false;
			result = new Vector2(-15f, -15f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.MadBullWithArmor:
			IsFlying = false;
			result = new Vector2(-15f, -15f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.Sasquash:
			IsFlying = false;
			result = new Vector2(-18f, -20f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.GiantCannonMonsmeg:
			IsFlying = false;
			result = new Vector2(-21f, -15f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.GrassSiegeMachine:
			IsFlying = false;
			result = new Vector2(-32f, -33f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.NeolithicTownHero:
			IsFlying = false;
			result = new Vector2(-5f, -27f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.GiantBlueCastleSiegeTower:
			IsFlying = false;
			result = ((Game1.Rnd.Next(0, 2) != 0) ? new Vector2(-42f, -40f * Sengine.ScreenRatioUpwardsMultiplier.Y) : new Vector2(-42f, -68f * Sengine.ScreenRatioUpwardsMultiplier.Y));
			break;
		case LandBattleEnemyUnit.GiantRedCastleSiegeTower:
			IsFlying = false;
			result = ((Game1.Rnd.Next(0, 2) != 0) ? new Vector2(-30f, -28f * Sengine.ScreenRatioUpwardsMultiplier.Y) : new Vector2(-30f, -55f * Sengine.ScreenRatioUpwardsMultiplier.Y));
			break;
		case LandBattleEnemyUnit.Yeti:
			IsFlying = false;
			result = new Vector2(-18f, -20f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.GiantQueenBee:
			IsFlying = true;
			FlightHeight = -90f;
			result = new Vector2(-10f, -10f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.BlackHornLeaderWithHoggly:
			IsFlying = false;
			result = new Vector2(-5f, -27f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.BabyHoggly:
			IsFlying = false;
			result = new Vector2(-5f, -5f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.FlyingWolf:
			IsFlying = true;
			FlightHeight = -60f;
			result = new Vector2(-27f, -50f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.SummonedSpiritMunin:
			IsFlying = true;
			FlightHeight = -40f;
			result = new Vector2(-12f, -25f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.SummonedSpiritHugin:
			IsFlying = true;
			FlightHeight = -40f;
			result = new Vector2(-12f, -25f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.WinterTroll:
			IsFlying = false;
			result = new Vector2(-12f, -21f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.Troll:
			IsFlying = false;
			result = new Vector2(-12f, -21f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.WarDog:
			IsFlying = false;
			result = new Vector2(-12f, -10f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.WarDogWithArmor:
			IsFlying = false;
			result = new Vector2(-12f, -10f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.StationaryCannon:
			IsFlying = false;
			result = new Vector2(-16f, -25f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.StationaryDragonCannon:
			IsFlying = false;
			result = new Vector2(-16f, -25f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.WhiteDragon:
			IsFlying = false;
			result = new Vector2(-70f, -50f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.BlueSkyDragon:
			IsFlying = false;
			result = new Vector2(-52f, -42f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.BabySkyDragon:
			IsFlying = false;
			result = new Vector2(-10f, -15f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.DesertImp:
			IsFlying = true;
			result = new Vector2(0f, -22f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.AngryDesertImp:
			IsFlying = true;
			result = new Vector2(0f, -20f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.NatAndHrimFaxi:
			IsFlying = true;
			FlightHeight = -60f;
			result = new Vector2(3f, -23f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.MooseBoss:
			IsFlying = false;
			result = new Vector2(0f, -23f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.Cacodemon:
			IsFlying = true;
			FlightHeight = -60f;
			result = new Vector2(0f, -5f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.OtakuHunter:
			IsFlying = true;
			FlightHeight = -40f;
			result = new Vector2(0f, -6f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		case LandBattleEnemyUnit.BocBoc:
			IsFlying = false;
			result = new Vector2(-10f, -13f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		}
		return result;
	}
}
