using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.LandBattles.landBattleEnemyData.UnitTypes;

internal class LandBattleEnemyUnitData
{
	internal static Weapon GetThisEnemiesWeapon(LandBattleEnemyUnit unittype)
	{
		Weapon result = Weapon.None;
		switch (unittype)
		{
		case LandBattleEnemyUnit.ForestDwellers:
			result = Weapon.WoodenBow;
			break;
		case LandBattleEnemyUnit.TreeMonster:
			result = Weapon.LB_TreeBranch;
			break;
		case LandBattleEnemyUnit.DarkTreeMonster:
			result = Weapon.LB_TreeBranch;
			break;
		case LandBattleEnemyUnit.CastleKnights01:
			result = Weapon.IronSword;
			break;
		case LandBattleEnemyUnit.BasicCanon:
			result = Weapon.LB_CannonBall;
			break;
		case LandBattleEnemyUnit.AdvancedCannon:
			result = Weapon.LB_CannonBall;
			break;
		case LandBattleEnemyUnit.SimpleTownVillagers:
			result = Weapon.LB_FarmTools;
			break;
		case LandBattleEnemyUnit.TestVillagers_ZeroHealth:
			result = Weapon.LB_FarmTools;
			break;
		case LandBattleEnemyUnit.BasicTrojanHorse:
			result = Weapon.WoodenBow;
			break;
		case LandBattleEnemyUnit.StoneMonster:
			result = Weapon.LB_Stone;
			break;
		case LandBattleEnemyUnit.FireTrojanHorse:
			result = Weapon.LB_FireArrow;
			break;
		case LandBattleEnemyUnit.ValkyrieTribe:
			result = Weapon.Gacha_GoldenLance;
			break;
		case LandBattleEnemyUnit.WheatTreeMonster:
			result = Weapon.LB_TreeBranch;
			break;
		case LandBattleEnemyUnit.DesertDwellers:
			result = Weapon.Scimitar;
			break;
		case LandBattleEnemyUnit.SandWorm:
			result = Weapon.LB_SandWormSpit;
			break;
		case LandBattleEnemyUnit.DesertCastleGuards:
			result = Weapon.Scimitar;
			break;
		case LandBattleEnemyUnit.HorusWithHorses:
			result = Weapon.LB_GoldenLance;
			break;
		case LandBattleEnemyUnit.FlowerVillagers:
			result = Weapon.LongBow;
			break;
		case LandBattleEnemyUnit.MadBull:
			result = Weapon.LB_Horn;
			break;
		case LandBattleEnemyUnit.Sasquash:
			result = Weapon.LB_Mud;
			break;
		case LandBattleEnemyUnit.GiantCannonMonsmeg:
			result = Weapon.LB_BombCannon;
			break;
		case LandBattleEnemyUnit.GrassSiegeMachine:
			result = Weapon.LB_CannonBall;
			break;
		case LandBattleEnemyUnit.NeolithicTownHero:
			result = Weapon.LB_PurpleFlame;
			break;
		case LandBattleEnemyUnit.GiantBlueCastleSiegeTower:
			result = Weapon.LB_CannonBall;
			break;
		case LandBattleEnemyUnit.GiantRedCastleSiegeTower:
			result = Weapon.LB_CannonBall;
			break;
		case LandBattleEnemyUnit.NeolithicVillagers:
			result = Weapon.LB_SpearKnife;
			break;
		case LandBattleEnemyUnit.NeolithicVillagers2:
			result = Weapon.IronSword;
			break;
		case LandBattleEnemyUnit.SimpleTownVillagers2:
			result = Weapon.LB_FarmTools;
			break;
		case LandBattleEnemyUnit.GoldenCastleKnights:
			result = Weapon.LB_GoldenArrow;
			break;
		case LandBattleEnemyUnit.CastleKnights02:
			result = Weapon.SteelSword;
			break;
		case LandBattleEnemyUnit.BlueCastleKnights:
			result = Weapon.LB_BlueKnightWeapons;
			break;
		case LandBattleEnemyUnit.RedCastleKnights:
			result = Weapon.LB_RedKnightWeapons;
			break;
		case LandBattleEnemyUnit.SkyVillagers:
			result = Weapon.SilverBow;
			break;
		case LandBattleEnemyUnit.AntHillVillagers:
			result = Weapon.LB_Skull;
			break;
		case LandBattleEnemyUnit.ShrineVillagers:
			result = Weapon.LB_ShrineWeapons;
			break;
		case LandBattleEnemyUnit.Yeti:
			result = Weapon.EV_CrystalIceBlade;
			break;
		case LandBattleEnemyUnit.CastleKnights03:
			result = Weapon.SteelSword;
			break;
		case LandBattleEnemyUnit.CowWhisperer:
			result = Weapon.LB_Horn;
			break;
		case LandBattleEnemyUnit.SimpleTownVillagers3:
			result = Weapon.LB_FarmTools;
			break;
		case LandBattleEnemyUnit.ForestDwellers2:
			result = Weapon.WoodenBow;
			break;
		case LandBattleEnemyUnit.ForestTribalLeader:
			result = Weapon.LeafSpear;
			break;
		case LandBattleEnemyUnit.GiantQueenBee:
			result = Weapon.LB_Sting;
			break;
		case LandBattleEnemyUnit.EskimoVillagers:
			result = Weapon.LB_EskimoHarpoons;
			break;
		case LandBattleEnemyUnit.BlackHornVillagers:
			result = Weapon.Dagger;
			break;
		case LandBattleEnemyUnit.BlackHornLeaderWithHoggly:
			result = Weapon.Gacha_ObsidianReaver;
			break;
		case LandBattleEnemyUnit.BabyHoggly:
			result = Weapon.LB_Mud;
			break;
		case LandBattleEnemyUnit.FlyingWolf:
			result = Weapon.LB_Feather;
			break;
		case LandBattleEnemyUnit.NeolithicTownHero2:
			result = Weapon.SilverBow;
			break;
		case LandBattleEnemyUnit.WinterTroll:
			result = Weapon.LB_Club;
			break;
		case LandBattleEnemyUnit.Troll:
			result = Weapon.LB_Club;
			break;
		case LandBattleEnemyUnit.TeepeeVillagers:
			result = Weapon.LB_SpearKnife;
			break;
		case LandBattleEnemyUnit.WarDog:
			result = Weapon.LB_Mud;
			break;
		case LandBattleEnemyUnit.WarDogWithArmor:
			result = Weapon.LB_Mud;
			break;
		case LandBattleEnemyUnit.MadBullWithArmor:
			result = Weapon.LB_Horn;
			break;
		case LandBattleEnemyUnit.SilverGoldCastleKnights:
			result = Weapon.SquareHiltSword;
			break;
		case LandBattleEnemyUnit.StationaryCannon:
			result = Weapon.LB_CannonBall;
			break;
		case LandBattleEnemyUnit.StationaryDragonCannon:
			result = Weapon.LB_GoldCannonBall;
			break;
		case LandBattleEnemyUnit.WhiteDragon:
			result = Weapon.LB_BlueFireBall;
			break;
		case LandBattleEnemyUnit.BlueSkyDragon:
			result = Weapon.LB_FireBall;
			break;
		case LandBattleEnemyUnit.BabySkyDragon:
			result = Weapon.PET_Fireball;
			break;
		case LandBattleEnemyUnit.GoldenCastleCommander:
			result = Weapon.LB_GoldenCommanderWeapon;
			break;
		case LandBattleEnemyUnit.DwarfKnightBoss:
			result = Weapon.LB_DwarfHammer;
			break;
		case LandBattleEnemyUnit.AntHillBoss:
			result = Weapon.LB_Skull;
			break;
		case LandBattleEnemyUnit.FirstTownVillageBoss:
			result = Weapon.LB_FarmTools;
			break;
		case LandBattleEnemyUnit.CaptainToad:
			result = Weapon.LB_Mushroom;
			break;
		case LandBattleEnemyUnit.Odysseus:
			result = Weapon.LB_FarmTools;
			break;
		case LandBattleEnemyUnit.RedSiegeTowerCommander:
			result = Weapon.LB_RedKnightWeapons;
			break;
		case LandBattleEnemyUnit.ValkyrieLeader:
			result = Weapon.Gacha_GoldenLance;
			break;
		case LandBattleEnemyUnit.SecondTownForestBoss:
			result = Weapon.WoodenBow;
			break;
		case LandBattleEnemyUnit.SummonedSpiritHugin:
			result = Weapon.PET_PurpleBatAttack;
			break;
		case LandBattleEnemyUnit.SummonedSpiritMunin:
			result = Weapon.LB_PurpleFlame;
			break;
		case LandBattleEnemyUnit.GhostVillagers:
			result = Weapon.PET_UmbraAttack;
			break;
		case LandBattleEnemyUnit.DesertImp:
			result = Weapon.LB_Sting;
			break;
		case LandBattleEnemyUnit.AngryDesertImp:
			result = Weapon.LB_Sting;
			break;
		case LandBattleEnemyUnit.Ben:
			result = Weapon.PET_UmbraAttack;
			break;
		case LandBattleEnemyUnit.GhostBoss:
			result = Weapon.LB_BlueFireBall;
			break;
		case LandBattleEnemyUnit.NatAndHrimFaxi:
			result = Weapon.PET_PurpleBatAttack;
			break;
		case LandBattleEnemyUnit.SnowVillagers:
			result = Weapon.LB_EskimoHarpoons;
			break;
		case LandBattleEnemyUnit.MooseBoss:
			result = Weapon.LB_EskimoHarpoons;
			break;
		case LandBattleEnemyUnit.Buzzo:
			result = Weapon.PET_ResidentEyeAttack;
			break;
		case LandBattleEnemyUnit.Cacodemon:
			result = Weapon.PET_ResidentEyeAttack;
			break;
		case LandBattleEnemyUnit.OtakuHunter:
			result = Weapon.PET_ResidentEyeAttack;
			break;
		case LandBattleEnemyUnit.Triclops:
			result = Weapon.PET_ResidentEyeAttack;
			break;
		case LandBattleEnemyUnit.BocBoc:
			result = Weapon.PET_ResidentEyeAttack;
			break;
		case LandBattleEnemyUnit.Destruktor:
			result = Weapon.PET_ResidentEyeAttack;
			break;
		case LandBattleEnemyUnit.MonsterBreeder:
			result = Weapon.PET_GreenFireball;
			break;
		case LandBattleEnemyUnit.TinyDiceAdventurer:
			result = Weapon.Dagger;
			break;
		case LandBattleEnemyUnit.FlamingMonkeys:
			result = Weapon.PET_Fireball;
			break;
		case LandBattleEnemyUnit.PoopMonkeys:
			result = Weapon.LB_PoopMud;
			break;
		case LandBattleEnemyUnit.PlantationOwner:
			result = Weapon.TornadoAxe;
			break;
		}
		return result;
	}
}
