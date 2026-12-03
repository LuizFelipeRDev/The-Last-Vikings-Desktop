using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Game.World.Data;

internal class TownPieceData
{
	internal static Rectangle GetDrawRectforTownPiece(TownStructure townstruct)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		switch (townstruct)
		{
		case TownStructure.Castle:
			result = new Rectangle(963, 16, 45, 27);
			break;
		case TownStructure.Hut01:
			result = new Rectangle(996, 0, 28, 15);
			break;
		case TownStructure.Hut02:
			result = new Rectangle(974, 0, 21, 15);
			break;
		case TownStructure.Hut03:
			result = new Rectangle(952, 0, 21, 15);
			break;
		case TownStructure.Hut04:
			result = new Rectangle(930, 0, 21, 15);
			break;
		case TownStructure.Lighthouse:
			result = new Rectangle(1009, 16, 15, 33);
			break;
		case TownStructure.Belltower:
			result = new Rectangle(903, 28, 12, 37);
			break;
		case TownStructure.CowLeft:
			result = new Rectangle(978, 44, 6, 5);
			break;
		case TownStructure.CowRight:
			result = new Rectangle(985, 44, 6, 5);
			break;
		case TownStructure.HorseLeft:
			result = new Rectangle(964, 44, 6, 5);
			break;
		case TownStructure.HorseRight:
			result = new Rectangle(971, 44, 6, 5);
			break;
		case TownStructure.Fence:
			result = new Rectangle(993, 44, 15, 5);
			break;
		case TownStructure.Boat:
			result = new Rectangle(998, 50, 13, 10);
			break;
		case TownStructure.ClothesRack:
			result = new Rectangle(969, 50, 19, 6);
			break;
		case TownStructure.Well01:
			result = new Rectangle(989, 50, 8, 8);
			break;
		case TownStructure.Well02:
			result = new Rectangle(989, 59, 8, 10);
			break;
		case TownStructure.WindMill:
			result = new Rectangle(949, 16, 13, 20);
			break;
		case TownStructure.Catapult:
			result = new Rectangle(1011, 51, 13, 13);
			break;
		case TownStructure.Brickhouse01:
			result = new Rectangle(923, 16, 26, 20);
			break;
		case TownStructure.Brickhouse02:
			result = new Rectangle(917, 37, 27, 20);
			break;
		case TownStructure.Brickhouse03:
			result = new Rectangle(946, 37, 16, 17);
			break;
		case TownStructure.Brickhouse04:
			result = new Rectangle(886, 28, 16, 18);
			break;
		case TownStructure.Grasshouse01:
			result = new Rectangle(898, 0, 31, 11);
			break;
		case TownStructure.Grasshouse02:
			result = new Rectangle(891, 12, 31, 15);
			break;
		case TownStructure.Grasshouse03:
			result = new Rectangle(873, 0, 24, 11);
			break;
		case TownStructure.StiltHouse01:
			result = new Rectangle(939, 57, 17, 14);
			break;
		case TownStructure.StiltHouse02:
			result = new Rectangle(957, 56, 17, 14);
			break;
		case TownStructure.Tree01:
			result = new Rectangle(1008, 70, 16, 12);
			break;
		case TownStructure.Tree02:
			result = new Rectangle(993, 70, 14, 14);
			break;
		case TownStructure.Bush01:
			result = new Rectangle(976, 67, 13, 5);
			break;
		case TownStructure.Bush02:
			result = new Rectangle(874, 47, 28, 6);
			break;
		case TownStructure.Torch01:
			result = new Rectangle(998, 61, 7, 8);
			break;
		case TownStructure.Vikingboat:
			result = new Rectangle(975, 56, 13, 10);
			break;
		case TownStructure.Tower01:
			result = new Rectangle(874, 12, 11, 22);
			break;
		case TownStructure.GiantTreehouse:
			result = new Rectangle(766, 0, 106, 74);
			break;
		case TownStructure.GreatWall:
			result = new Rectangle(935, 118, 89, 14);
			break;
		case TownStructure.WallFlag:
			result = new Rectangle(982, 73, 10, 11);
			break;
		case TownStructure.WallCastle:
			result = new Rectangle(849, 75, 74, 44);
			break;
		case TownStructure.PortugalHouse1:
			result = new Rectangle(931, 133, 9, 24);
			break;
		case TownStructure.PortugalHouse2:
			result = new Rectangle(941, 133, 9, 22);
			break;
		case TownStructure.PortugalHouse3:
			result = new Rectangle(951, 133, 13, 25);
			break;
		case TownStructure.PortugalCastle:
			result = new Rectangle(965, 133, 59, 30);
			break;
		case TownStructure.Boat02:
			result = new Rectangle(912, 66, 12, 7);
			break;
		case TownStructure.Boat03:
			result = new Rectangle(890, 64, 13, 9);
			break;
		case TownStructure.Boat04:
			result = new Rectangle(883, 54, 20, 9);
			break;
		case TownStructure.Hay01:
			result = new Rectangle(939, 72, 8, 6);
			break;
		case TownStructure.Hay02:
			result = new Rectangle(948, 72, 10, 6);
			break;
		case TownStructure.Hay03:
			result = new Rectangle(959, 73, 15, 5);
			break;
		case TownStructure.Bush03:
			result = new Rectangle(855, 201, 28, 6);
			break;
		case TownStructure.Tree03:
			result = new Rectangle(871, 187, 12, 13);
			break;
		case TownStructure.Tree04:
			result = new Rectangle(857, 187, 13, 12);
			break;
		case TownStructure.Bigtree01:
			result = new Rectangle(884, 184, 23, 27);
			break;
		case TownStructure.Bigtree02:
			result = new Rectangle(908, 184, 23, 27);
			break;
		case TownStructure.Talltree01:
			result = new Rectangle(826, 127, 5, 17);
			break;
		case TownStructure.Talltree02:
			result = new Rectangle(818, 127, 7, 22);
			break;
		case TownStructure.Talltree03:
			result = new Rectangle(811, 127, 6, 18);
			break;
		case TownStructure.Tallredtree01:
			result = new Rectangle(826, 145, 5, 17);
			break;
		case TownStructure.Tallredtree02:
			result = new Rectangle(811, 146, 7, 22);
			break;
		case TownStructure.Tallredtree03:
			result = new Rectangle(819, 150, 6, 18);
			break;
		case TownStructure.Fattree01:
			result = new Rectangle(868, 153, 19, 16);
			break;
		case TownStructure.Fattree02:
			result = new Rectangle(858, 170, 19, 16);
			break;
		case TownStructure.Redtallhouse:
			result = new Rectangle(468, 132, 45, 22);
			break;
		case TownStructure.Redwidehouse:
			result = new Rectangle(461, 155, 56, 24);
			break;
		case TownStructure.Redmainhouse:
			result = new Rectangle(514, 115, 138, 28);
			break;
		case TownStructure.Whitecastle:
			result = new Rectangle(915, 243, 109, 42);
			break;
		case TownStructure.Whitecastlewall:
			result = new Rectangle(862, 212, 71, 30);
			break;
		case TownStructure.Whitesmallhouse:
			result = new Rectangle(760, 105, 12, 9);
			break;
		case TownStructure.Pond01:
			result = new Rectangle(864, 243, 50, 10);
			break;
		case TownStructure.Orangehouse01:
			result = new Rectangle(1008, 224, 16, 17);
			break;
		case TownStructure.Orangehouse02:
			result = new Rectangle(981, 222, 26, 20);
			break;
		case TownStructure.Orangehouse03:
			result = new Rectangle(964, 223, 16, 18);
			break;
		case TownStructure.Orangehouse04:
			result = new Rectangle(935, 222, 28, 20);
			break;
		case TownStructure.Slantedcastle:
			result = new Rectangle(932, 164, 92, 57);
			break;
		case TownStructure.Bluewatermill:
			result = new Rectangle(878, 172, 31, 11);
			break;
		case TownStructure.Blueroofhouse01:
			result = new Rectangle(888, 153, 19, 18);
			break;
		case TownStructure.Blueroofhouse02:
			result = new Rectangle(908, 153, 22, 20);
			break;
		case TownStructure.Blueroofhouse03:
			result = new Rectangle(914, 174, 16, 9);
			break;
		case TownStructure.Bluewindmill:
			result = new Rectangle(925, 58, 13, 20);
			break;
		case TownStructure.Castlewithriver:
			result = new Rectangle(832, 120, 98, 32);
			break;
		case TownStructure.Leftriver:
			result = new Rectangle(782, 75, 66, 22);
			break;
		case TownStructure.Rightriver:
			result = new Rectangle(801, 98, 47, 16);
			break;
		case TownStructure.Brownwatermill:
			result = new Rectangle(801, 115, 26, 11);
			break;
		case TownStructure.Woodenhouse01:
			result = new Rectangle(777, 108, 23, 15);
			break;
		case TownStructure.Woodenhouse02:
			result = new Rectangle(789, 98, 11, 9);
			break;
		case TownStructure.Woodenhouse03:
			result = new Rectangle(765, 75, 16, 15);
			break;
		case TownStructure.Jetty:
			result = new Rectangle(760, 91, 21, 13);
			break;
		case TownStructure.Waterwreck01:
			result = new Rectangle(620, 0, 56, 29);
			break;
		case TownStructure.Waterwreck02:
			result = new Rectangle(677, 0, 42, 29);
			break;
		case TownStructure.Shipwreck01:
			result = new Rectangle(720, 0, 45, 29);
			break;
		case TownStructure.Shipwreck02:
			result = new Rectangle(644, 30, 38, 17);
			break;
		case TownStructure.Shipwreck03:
			result = new Rectangle(730, 30, 35, 18);
			break;
		case TownStructure.Smallbrownhouse:
			result = new Rectangle(690, 45, 3, 4);
			break;
		case TownStructure.Castlesandtower01:
			result = new Rectangle(694, 30, 35, 20);
			break;
		case TownStructure.Castlesandtower02:
			result = new Rectangle(683, 30, 10, 14);
			break;
		case TownStructure.MountainHouse:
			result = new Rectangle(542, 71, 54, 43);
			break;
		case TownStructure.HillHouse01:
			result = new Rectangle(597, 78, 28, 12);
			break;
		case TownStructure.HillHouse02:
			result = new Rectangle(626, 83, 29, 12);
			break;
		case TownStructure.HillHouse03:
			result = new Rectangle(656, 86, 27, 12);
			break;
		case TownStructure.HillHouse04:
			result = new Rectangle(626, 72, 31, 10);
			break;
		case TownStructure.HillHouse05:
			result = new Rectangle(663, 79, 16, 6);
			break;
		case TownStructure.HillHouse06:
			result = new Rectangle(717, 81, 24, 15);
			break;
		case TownStructure.BarnHouse01:
			result = new Rectangle(597, 91, 28, 23);
			break;
		case TownStructure.BarnHouse02:
			result = new Rectangle(626, 96, 28, 18);
			break;
		case TownStructure.BarnHouse03:
			result = new Rectangle(655, 99, 28, 15);
			break;
		case TownStructure.BarnHouse04:
			result = new Rectangle(684, 98, 19, 16);
			break;
		case TownStructure.BarnHouse05:
			result = new Rectangle(684, 81, 19, 16);
			break;
		case TownStructure.BarnTower:
			result = new Rectangle(745, 81, 14, 33);
			break;
		case TownStructure.StrawHut01:
			result = new Rectangle(717, 97, 27, 17);
			break;
		case TownStructure.WatchTower:
			result = new Rectangle(704, 82, 12, 32);
			break;
		case TownStructure.YurtMain:
			result = new Rectangle(615, 30, 17, 13);
			break;
		case TownStructure.Yurt01:
			result = new Rectangle(727, 115, 15, 9);
			break;
		case TownStructure.Yurt02:
			result = new Rectangle(748, 115, 15, 9);
			break;
		case TownStructure.Yurt03:
			result = new Rectangle(474, 60, 17, 11);
			break;
		case TownStructure.Yurt04:
			result = new Rectangle(711, 15, 15, 9);
			break;
		case TownStructure.Yurt05:
			result = new Rectangle(615, 44, 15, 10);
			break;
		case TownStructure.YurtWagon:
			result = new Rectangle(604, 64, 21, 13);
			break;
		case TownStructure.StiltHouse03:
			result = new Rectangle(761, 153, 18, 25);
			break;
		case TownStructure.StiltHouse04:
			result = new Rectangle(780, 153, 30, 21);
			break;
		case TownStructure.StiltHouse05:
			result = new Rectangle(759, 179, 44, 22);
			break;
		case TownStructure.StiltHouse06:
			result = new Rectangle(770, 127, 40, 25);
			break;
		case TownStructure.StiltHouse07:
			result = new Rectangle(759, 202, 41, 31);
			break;
		case TownStructure.StiltHouse08:
			result = new Rectangle(811, 169, 43, 24);
			break;
		case TownStructure.LanternHouse01:
			result = new Rectangle(566, 144, 56, 18);
			break;
		case TownStructure.LanternHouse02:
			result = new Rectangle(760, 117, 16, 9);
			break;
		case TownStructure.LanternHouse03:
			result = new Rectangle(566, 163, 23, 12);
			break;
		case TownStructure.LanternHouse04:
			result = new Rectangle(623, 157, 20, 11);
			break;
		case TownStructure.LanternHouse05:
			result = new Rectangle(658, 115, 18, 9);
			break;
		case TownStructure.LanternHouse06:
			result = new Rectangle(590, 163, 22, 12);
			break;
		case TownStructure.Archway:
			result = new Rectangle(623, 144, 22, 12);
			break;
		case TownStructure.GrassRoofHouse01:
			result = new Rectangle(518, 144, 47, 12);
			break;
		case TownStructure.GrassRoofHouse02:
			result = new Rectangle(518, 157, 30, 12);
			break;
		case TownStructure.GrassRoofHouse03:
			result = new Rectangle(476, 12, 12, 12);
			break;
		case TownStructure.GrassRoofHouse04:
			result = new Rectangle(549, 157, 16, 12);
			break;
		case TownStructure.GrassRoofHouse05:
			result = new Rectangle(694, 115, 16, 8);
			break;
		case TownStructure.GrassRoofHouse06:
			result = new Rectangle(677, 115, 16, 9);
			break;
		case TownStructure.Fence02:
			result = new Rectangle(836, 163, 15, 3);
			break;
		case TownStructure.CastleWithTrees:
			result = new Rectangle(781, 234, 76, 37);
			break;
		case TownStructure.TowerWithTrees01:
			result = new Rectangle(858, 254, 39, 31);
			break;
		case TownStructure.TowerWithTrees02:
			result = new Rectangle(804, 194, 42, 37);
			break;
		case TownStructure.TeepeeMain:
			result = new Rectangle(430, 60, 43, 18);
			break;
		case TownStructure.Teepee01:
			result = new Rectangle(633, 30, 7, 9);
			break;
		case TownStructure.Teepee02:
			result = new Rectangle(633, 40, 6, 10);
			break;
		case TownStructure.Teepee03:
			result = new Rectangle(597, 68, 6, 9);
			break;
		case TownStructure.Teepee04:
			result = new Rectangle(615, 55, 8, 5);
			break;
		case TownStructure.Teepee05:
			result = new Rectangle(594, 62, 9, 5);
			break;
		case TownStructure.Teepee06:
			result = new Rectangle(492, 67, 26, 11);
			break;
		case TownStructure.Teepee07:
			result = new Rectangle(489, 79, 19, 12);
			break;
		case TownStructure.Treehouse01:
			result = new Rectangle(781, 272, 47, 62);
			break;
		case TownStructure.Treehouse02:
			result = new Rectangle(829, 286, 30, 49);
			break;
		case TownStructure.Treehouse03:
			result = new Rectangle(860, 286, 31, 42);
			break;
		case TownStructure.SmallTreehouse01:
			result = new Rectangle(624, 55, 7, 8);
			break;
		case TownStructure.SmallTreehouse02:
			result = new Rectangle(626, 65, 5, 6);
			break;
		case TownStructure.Flowerbush01:
			result = new Rectangle(492, 60, 18, 6);
			break;
		case TownStructure.Flowerbush02:
			result = new Rectangle(528, 60, 49, 3);
			break;
		case TownStructure.Flowerbush03:
			result = new Rectangle(537, 64, 40, 5);
			break;
		case TownStructure.Blueroofhouse04:
			result = new Rectangle(379, 96, 25, 20);
			break;
		case TownStructure.Blueroofhouse05:
			result = new Rectangle(405, 96, 16, 20);
			break;
		case TownStructure.Blueroofhouse06:
			result = new Rectangle(422, 96, 28, 20);
			break;
		case TownStructure.Tree05:
			result = new Rectangle(451, 96, 7, 22);
			break;
		case TownStructure.Tree06:
			result = new Rectangle(459, 101, 5, 17);
			break;
		case TownStructure.Tree07:
			result = new Rectangle(608, 11, 6, 18);
			break;
		case TownStructure.PalmTree01:
			result = new Rectangle(586, 0, 21, 29);
			break;
		case TownStructure.PalmTree02:
			result = new Rectangle(509, 89, 17, 25);
			break;
		case TownStructure.SandTower01:
			result = new Rectangle(527, 79, 14, 35);
			break;
		case TownStructure.SandTower02:
			result = new Rectangle(847, 208, 10, 24);
			break;
		case TownStructure.SandTower03:
			result = new Rectangle(761, 132, 8, 20);
			break;
		case TownStructure.SandWall01:
			result = new Rectangle(965, 322, 59, 27);
			break;
		case TownStructure.SandWall02:
			result = new Rectangle(781, 336, 49, 18);
			break;
		case TownStructure.Caravan01:
			result = new Rectangle(578, 60, 15, 10);
			break;
		case TownStructure.Caravan02:
			result = new Rectangle(838, 153, 13, 9);
			break;
		case TownStructure.Caravan03:
			result = new Rectangle(854, 153, 13, 9);
			break;
		case TownStructure.HayCave01:
			result = new Rectangle(829, 272, 21, 9);
			break;
		case TownStructure.HayCave02:
			result = new Rectangle(898, 254, 14, 5);
			break;
		case TownStructure.HayCave03:
			result = new Rectangle(898, 260, 14, 4);
			break;
		case TownStructure.HayCave04:
			result = new Rectangle(593, 176, 18, 6);
			break;
		case TownStructure.HayCave05:
			result = new Rectangle(593, 183, 18, 6);
			break;
		case TownStructure.HayCave06:
			result = new Rectangle(613, 169, 18, 8);
			break;
		case TownStructure.HayCave07:
			result = new Rectangle(612, 178, 20, 5);
			break;
		case TownStructure.SteepRoof01:
			result = new Rectangle(831, 336, 38, 16);
			break;
		case TownStructure.SteepRoof02:
			result = new Rectangle(870, 329, 14, 10);
			break;
		case TownStructure.SteepRoof03:
			result = new Rectangle(870, 340, 14, 10);
			break;
		case TownStructure.SteepRoof04:
			result = new Rectangle(898, 265, 14, 10);
			break;
		case TownStructure.SteepRoof05:
			result = new Rectangle(892, 286, 10, 13);
			break;
		case TownStructure.SteepRoof06:
			result = new Rectangle(892, 300, 9, 11);
			break;
		case TownStructure.Steeple01:
			result = new Rectangle(942, 322, 22, 29);
			break;
		case TownStructure.Steeple02:
			result = new Rectangle(912, 322, 25, 27);
			break;
		case TownStructure.Steeple03:
			result = new Rectangle(897, 327, 11, 28);
			break;
		case TownStructure.Steeple04:
			result = new Rectangle(885, 329, 11, 21);
			break;
		case TownStructure.Steeple05:
			result = new Rectangle(633, 169, 11, 20);
			break;
		case TownStructure.Steeple06:
			result = new Rectangle(487, 95, 21, 23);
			break;
		case TownStructure.Silhouette01:
			result = new Rectangle(924, 85, 100, 8);
			break;
		case TownStructure.Silhouette02:
			result = new Rectangle(930, 94, 94, 10);
			break;
		case TownStructure.Silhouette03:
			result = new Rectangle(928, 105, 96, 12);
			break;
		case TownStructure.Silhouette04:
			result = new Rectangle(680, 69, 84, 11);
			break;
		case TownStructure.Silhouette05:
			result = new Rectangle(632, 51, 133, 17);
			break;
		case TownStructure.Silhouette06:
			result = new Rectangle(906, 286, 118, 35);
			break;
		case TownStructure.Silhouette07:
			result = new Rectangle(240, 61, 44, 7);
			break;
		case TownStructure.Silhouette08:
			result = new Rectangle(240, 69, 44, 7);
			break;
		case TownStructure.Silhouette09:
			result = new Rectangle(898, 609, 114, 26);
			break;
		}
		return result;
	}
}
