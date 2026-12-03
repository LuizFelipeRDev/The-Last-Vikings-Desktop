using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.Game.World;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.EnemyAttacks;

internal class EnemyProjectileData
{
	internal static int GetHealthForThisPorjectile(EnemyProjectileType projectiletype)
	{
		int result = 0;
		switch (projectiletype)
		{
		case EnemyProjectileType.Fireball:
			result = 10;
			break;
		case EnemyProjectileType.Cow:
			result = 20;
			break;
		case EnemyProjectileType.Rock:
			result = 2;
			break;
		case EnemyProjectileType.Barrel:
			result = 1;
			break;
		case EnemyProjectileType.BigBoulder:
			result = 6;
			break;
		case EnemyProjectileType.Dragon_Fireball:
			result = 10;
			break;
		case EnemyProjectileType.Griffin_Boulder:
			result = 2;
			break;
		case EnemyProjectileType.Cannon_Ball:
			result = 18;
			break;
		case EnemyProjectileType.Meteor:
			result = 30;
			break;
		case EnemyProjectileType.Spike_Ball:
			result = 20;
			break;
		case EnemyProjectileType.Pumpkin:
			result = 1;
			break;
		case EnemyProjectileType.Chakram:
			result = 8;
			break;
		case EnemyProjectileType.Bomb:
			result = 27;
			break;
		case EnemyProjectileType.Chicken:
			result = 1;
			break;
		case EnemyProjectileType.Sheep:
			result = 18;
			break;
		case EnemyProjectileType.Dragon_Purple_Fireball:
			result = 15;
			break;
		case EnemyProjectileType.Unicorn_Rainbow_Vomit:
			result = 25;
			break;
		case EnemyProjectileType.Flaming_Arrow:
			result = 35;
			break;
		case EnemyProjectileType.Bee_Hive:
			result = 10;
			break;
		case EnemyProjectileType.Frog:
			result = 1;
			break;
		case EnemyProjectileType.Fish:
			result = 5;
			break;
		case EnemyProjectileType.Dog:
			result = 15;
			break;
		case EnemyProjectileType.Cat:
			result = 12;
			break;
		case EnemyProjectileType.GhostWisp:
			result = 25;
			break;
		case EnemyProjectileType.Enemy_BlackAxe:
			result = 1;
			break;
		case EnemyProjectileType.SerpentShot:
			result = 1;
			break;
		case EnemyProjectileType.EV_FallingStar:
			result = 1;
			break;
		case EnemyProjectileType.EV_CactularTotem:
			result = 1;
			break;
		case EnemyProjectileType.EV_XmasPresent:
			result = 1;
			break;
		case EnemyProjectileType.EV_Griffin_IceRock:
			result = 1;
			break;
		case EnemyProjectileType.EV_ClockBomb:
			result = 5;
			break;
		case EnemyProjectileType.EV_FireBoneDragon_Fireball:
			result = 1;
			break;
		case EnemyProjectileType.EV_RedWaterBalloon:
			result = 1;
			break;
		case EnemyProjectileType.EV_YellowWaterBalloon:
			result = 1;
			break;
		case EnemyProjectileType.EV_PurpleWaterBalloon:
			result = 1;
			break;
		}
		return result;
	}

	internal static void SetUpShot(EnemyProjectileType projectiletype, AnimatedGameObject animatedgameobject)
	{
		animatedgameobject.SetZDepth(WorldData.ClosestVillageLineZDepthMax);
		Rectangle rectangle = new Rectangle(0, 0, 1000, 1000);
		switch (projectiletype)
		{
		case EnemyProjectileType.Fireball:
			rectangle = new Rectangle(993, 174, 7, 15);
			animatedgameobject.SetUpAnimation(rectangle, 4, StartOnRandomFrame: true, 0.03f, 0.09f, Game1.Rnd);
			break;
		case EnemyProjectileType.Rock:
			rectangle = new Rectangle(1018, 190, 6, 6);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.Cow:
			rectangle = new Rectangle(864, 63, 15, 15);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.Barrel:
			rectangle = new Rectangle(920, 79, 7, 8);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.BigBoulder:
			rectangle = new Rectangle(997, 190, 9, 8);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.Dragon_Fireball:
			rectangle = new Rectangle(993, 174, 7, 15);
			animatedgameobject.SetUpAnimation(rectangle, 4, StartOnRandomFrame: true, 0.03f, 0.09f, Game1.Rnd);
			break;
		case EnemyProjectileType.Griffin_Boulder:
			rectangle = new Rectangle(1018, 190, 6, 6);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.Cannon_Ball:
			rectangle = new Rectangle(1018, 197, 6, 6);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.Meteor:
			rectangle = new Rectangle(707, 332, 7, 15);
			animatedgameobject.SetUpAnimation(rectangle, 4, StartOnRandomFrame: false, 0.2f, 0.2f, Game1.Rnd);
			break;
		case EnemyProjectileType.SerpentShot:
			rectangle = new Rectangle(707, 332, 7, 15);
			animatedgameobject.SetUpAnimation(rectangle, 4, StartOnRandomFrame: false, 0.2f, 0.2f, Game1.Rnd);
			break;
		case EnemyProjectileType.Spike_Ball:
			rectangle = new Rectangle(910, 332, 8, 8);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.Pumpkin:
			rectangle = new Rectangle(911, 324, 7, 7);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.Chakram:
			rectangle = new Rectangle(886, 253, 10, 10);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.Bomb:
			rectangle = new Rectangle(887, 245, 9, 7);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.Chicken:
			rectangle = new Rectangle(910, 352, 8, 7);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.Sheep:
			rectangle = new Rectangle(864, 49, 16, 13);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.Flaming_Arrow:
			rectangle = new Rectangle(78, 776, 5, 20);
			animatedgameobject.SetUpAnimation(rectangle, 3, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.Bee_Hive:
			rectangle = new Rectangle(881, 50, 8, 12);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.GhostWisp:
			rectangle = new Rectangle(141, 849, 7, 15);
			animatedgameobject.SetUpAnimation(rectangle, 4, StartOnRandomFrame: true, 0.03f, 0.09f, Game1.Rnd);
			break;
		case EnemyProjectileType.Frog:
			rectangle = new Rectangle(1023, 648, 1, 1);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.Fish:
			rectangle = new Rectangle(1023, 648, 1, 1);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.Dog:
			rectangle = new Rectangle(1023, 648, 1, 1);
			animatedgameobject.SetUpAnimation(rectangle, 3, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.Cat:
			rectangle = new Rectangle(1023, 648, 1, 1);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.Enemy_BlackAxe:
			rectangle = new Rectangle(0, 0, 0, 0);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.EV_FallingStar:
			rectangle = new Rectangle(383, 956, 7, 15);
			animatedgameobject.SetUpAnimation(rectangle, 4, StartOnRandomFrame: true, 0.03f, 0.09f, Game1.Rnd);
			break;
		case EnemyProjectileType.EV_CactularTotem:
			rectangle = new Rectangle(181, 732, 9, 19);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.EV_XmasPresent:
			rectangle = new Rectangle(181, 724, 5, 7);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.EV_Griffin_IceRock:
			rectangle = new Rectangle(821, 897, 3, 3);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.EV_ClockBomb:
			rectangle = new Rectangle(181, 713, 7, 8);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			break;
		case EnemyProjectileType.EV_FireBoneDragon_Fireball:
			rectangle = new Rectangle(993, 174, 7, 15);
			animatedgameobject.SetUpAnimation(rectangle, 4, StartOnRandomFrame: true, 0.03f, 0.09f, Game1.Rnd);
			break;
		case EnemyProjectileType.EV_RedWaterBalloon:
			rectangle = new Rectangle(189, 713, 5, 8);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.03f, 0.09f, Game1.Rnd);
			break;
		case EnemyProjectileType.EV_YellowWaterBalloon:
			rectangle = new Rectangle(201, 713, 5, 8);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.03f, 0.09f, Game1.Rnd);
			break;
		case EnemyProjectileType.EV_PurpleWaterBalloon:
			rectangle = new Rectangle(195, 713, 5, 8);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.03f, 0.09f, Game1.Rnd);
			break;
		}
		animatedgameobject.SetDrawOriginToCentre();
	}

	internal static void SetDownShot(EnemyProjectileType projectiletype, AnimatedGameObject animatedgameobject)
	{
		Rectangle rectangle = new Rectangle(0, 0, 1000, 1000);
		switch (projectiletype)
		{
		case EnemyProjectileType.Fireball:
			rectangle = new Rectangle(881, 109, 23, 64);
			animatedgameobject.SetUpAnimation(rectangle, 6, StartOnRandomFrame: true, 0.05f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.Rock:
			rectangle = new Rectangle(880, 63, 15, 15);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			animatedgameobject.SetDrawOriginToCentre();
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.Cow:
			rectangle = new Rectangle(897, 245, 21, 26);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			animatedgameobject.SetDrawOriginToCentre();
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.Barrel:
			rectangle = new Rectangle(864, 133, 16, 17);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			animatedgameobject.SetDrawOriginToCentre();
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.BigBoulder:
			rectangle = new Rectangle(800, 217, 26, 24);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			animatedgameobject.scale = SceneData.PixelScale;
			animatedgameobject.SetDrawOriginToCentre();
			break;
		case EnemyProjectileType.Dragon_Fireball:
			rectangle = new Rectangle(881, 109, 23, 64);
			animatedgameobject.SetUpAnimation(rectangle, 6, StartOnRandomFrame: true, 0.05f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = 2f;
			break;
		case EnemyProjectileType.Dragon_Purple_Fireball:
			rectangle = new Rectangle(238, 691, 21, 39);
			animatedgameobject.SetUpAnimation(rectangle, 6, StartOnRandomFrame: true, 0.05f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = 2f;
			break;
		case EnemyProjectileType.Griffin_Boulder:
			rectangle = new Rectangle(880, 63, 15, 15);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.Cannon_Ball:
			rectangle = new Rectangle(805, 203, 13, 13);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			animatedgameobject.SetDrawOriginToCentre();
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.Meteor:
			rectangle = new Rectangle(489, 276, 30, 78);
			animatedgameobject.SetUpAnimation(rectangle, 6, StartOnRandomFrame: false, 0.2f, 0.2f, Game1.Rnd);
			animatedgameobject.scale = 2f;
			break;
		case EnemyProjectileType.SerpentShot:
			rectangle = new Rectangle(489, 276, 30, 78);
			animatedgameobject.SetUpAnimation(rectangle, 6, StartOnRandomFrame: false, 0.2f, 0.2f, Game1.Rnd);
			animatedgameobject.scale = 2f;
			break;
		case EnemyProjectileType.Spike_Ball:
			rectangle = new Rectangle(689, 332, 17, 17);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			animatedgameobject.SetDrawOriginToCentre();
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.Pumpkin:
			rectangle = new Rectangle(796, 242, 21, 20);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			animatedgameobject.SetDrawOriginToCentre();
			animatedgameobject.scale = 2f;
			break;
		case EnemyProjectileType.Chakram:
			rectangle = new Rectangle(723, 364, 30, 30);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.3f, 0.3f, Game1.Rnd);
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.Bomb:
			rectangle = new Rectangle(610, 399, 24, 18);
			animatedgameobject.SetUpAnimation(rectangle, 4, StartOnRandomFrame: false, 0.15f, 0.15f, Game1.Rnd);
			animatedgameobject.SetDrawOriginToCentre();
			animatedgameobject.scale = 2f;
			break;
		case EnemyProjectileType.Chicken:
			rectangle = new Rectangle(961, 591, 19, 17);
			animatedgameobject.SetUpAnimation(rectangle, 2, StartOnRandomFrame: false, 0.2f, 0.2f, Game1.Rnd);
			animatedgameobject.SetDrawOriginToCentre();
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.Sheep:
			rectangle = new Rectangle(675, 276, 27, 21);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.1f, 0.1f, Game1.Rnd);
			animatedgameobject.SetDrawOriginToCentre();
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.Unicorn_Rainbow_Vomit:
			rectangle = new Rectangle(100, 726, 9, 28);
			animatedgameobject.SetUpAnimation(rectangle, 4, StartOnRandomFrame: true, 0.1f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.Flaming_Arrow:
			rectangle = new Rectangle(0, 815, 24, 81);
			animatedgameobject.SetUpAnimation(rectangle, 5, StartOnRandomFrame: true, 0.1f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = 2f;
			break;
		case EnemyProjectileType.Bee_Hive:
			rectangle = new Rectangle(899, 612, 20, 35);
			animatedgameobject.SetUpAnimation(rectangle, 5, StartOnRandomFrame: true, 0.05f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.Frog:
			rectangle = new Rectangle(950, 656, 13, 12);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.1f, 0.1f, Game1.Rnd);
			animatedgameobject.SetDrawOriginToCentre();
			animatedgameobject.scale = 3f;
			break;
		case EnemyProjectileType.Fish:
			rectangle = new Rectangle(947, 669, 22, 12);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.1f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = 2f;
			break;
		case EnemyProjectileType.Dog:
			rectangle = new Rectangle(986, 695, 22, 20);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.1f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = 2f;
			break;
		case EnemyProjectileType.Cat:
			rectangle = new Rectangle(991, 648, 14, 20);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.1f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = 2.5f;
			break;
		case EnemyProjectileType.GhostWisp:
			rectangle = new Rectangle(370, 674, 21, 39);
			animatedgameobject.SetUpAnimation(rectangle, 6, StartOnRandomFrame: true, 0.05f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = 2f;
			break;
		case EnemyProjectileType.Enemy_BlackAxe:
			rectangle = new Rectangle(0, 0, 0, 0);
			animatedgameobject.SetUpAnimation(rectangle, 5, StartOnRandomFrame: true, 0.05f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.EV_FallingStar:
			rectangle = new Rectangle(684, 900, 24, 43);
			animatedgameobject.SetUpAnimation(rectangle, 6, StartOnRandomFrame: true, 0.05f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.EV_CactularTotem:
			rectangle = new Rectangle(133, 712, 15, 39);
			animatedgameobject.SetUpAnimation(rectangle, 3, StartOnRandomFrame: true, 0.05f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.EV_XmasPresent:
			rectangle = new Rectangle(295, 718, 15, 33);
			animatedgameobject.SetUpAnimation(rectangle, 4, StartOnRandomFrame: true, 0.05f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.EV_Griffin_IceRock:
			rectangle = new Rectangle(742, 872, 22, 27);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.05f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.EV_ClockBomb:
			rectangle = new Rectangle(423, 700, 18, 25);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.05f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = SceneData.PixelScale;
			break;
		case EnemyProjectileType.EV_FireBoneDragon_Fireball:
			rectangle = new Rectangle(881, 109, 23, 64);
			animatedgameobject.SetUpAnimation(rectangle, 6, StartOnRandomFrame: true, 0.05f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = 2f;
			break;
		case EnemyProjectileType.EV_RedWaterBalloon:
			rectangle = new Rectangle(482, 636, 39, 34);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.05f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = 2f;
			break;
		case EnemyProjectileType.EV_YellowWaterBalloon:
			rectangle = new Rectangle(482, 706, 39, 34);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.05f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = 2f;
			break;
		case EnemyProjectileType.EV_PurpleWaterBalloon:
			rectangle = new Rectangle(482, 671, 39, 34);
			animatedgameobject.SetUpAnimation(rectangle, 1, StartOnRandomFrame: false, 0.05f, 0.1f, Game1.Rnd);
			animatedgameobject.scale = 2f;
			break;
		case EnemyProjectileType.Melee:
			break;
		}
	}
}
