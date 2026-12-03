using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Game.World.Town;

namespace TinyNiceVikings.WorldLayout;

internal class TownLoyoutData
{
	internal static BuildingData[] GetBuildingDataForThisTown(TownName townname)
	{
		BuildingData[] array = new BuildingData[0];
		array = new BuildingData[3]
		{
			new BuildingData(TownStructure.Belltower, 0f),
			new BuildingData(TownStructure.Castle, 100f),
			new BuildingData(TownStructure.Brickhouse02, -100f)
		};
		switch (townname)
		{
		case TownName.England1:
			array = new BuildingData[28]
			{
				new BuildingData(TownStructure.Silhouette01, -550f),
				new BuildingData(TownStructure.Silhouette02, -100f),
				new BuildingData(TownStructure.Silhouette03, 600f),
				new BuildingData(TownStructure.Silhouette02, 300f),
				new BuildingData(TownStructure.Tree02, -500f),
				new BuildingData(TownStructure.Tree02, -400f),
				new BuildingData(TownStructure.Tree02, -350f),
				new BuildingData(TownStructure.Hut01, -1000f),
				new BuildingData(TownStructure.Hut02, -780f),
				new BuildingData(TownStructure.Hut03, -580f),
				new BuildingData(TownStructure.Fence, -460f),
				new BuildingData(TownStructure.Well01, -410f),
				new BuildingData(TownStructure.Boat, -420f),
				new BuildingData(TownStructure.Lighthouse, -180f),
				new BuildingData(TownStructure.CowLeft, -250f),
				new BuildingData(TownStructure.CowRight, -165f),
				new BuildingData(TownStructure.Fence, -50f),
				new BuildingData(TownStructure.Catapult, -90f),
				new BuildingData(TownStructure.Hut04, 80f),
				new BuildingData(TownStructure.Catapult, 230f),
				new BuildingData(TownStructure.Catapult, 330f),
				new BuildingData(TownStructure.Hut01, 510f),
				new BuildingData(TownStructure.Boat, 600f),
				new BuildingData(TownStructure.Hut01, 900f),
				new BuildingData(TownStructure.ClothesRack, 700f),
				new BuildingData(TownStructure.CowRight, 800f),
				new BuildingData(TownStructure.Well01, 1100f),
				new BuildingData(TownStructure.Tree01, 180f)
			};
			break;
		case TownName.England2:
			array = new BuildingData[30]
			{
				new BuildingData(TownStructure.GiantTreehouse, -600f),
				new BuildingData(TownStructure.Silhouette01, -850f),
				new BuildingData(TownStructure.Silhouette02, -700f),
				new BuildingData(TownStructure.Silhouette03, 600f),
				new BuildingData(TownStructure.Silhouette02, 0f),
				new BuildingData(TownStructure.Tree02, -1100f),
				new BuildingData(TownStructure.Tree02, -1000f),
				new BuildingData(TownStructure.Tree02, -850f),
				new BuildingData(TownStructure.Bush01, -1150f),
				new BuildingData(TownStructure.Grasshouse03, -1300f),
				new BuildingData(TownStructure.Grasshouse03, -1000f),
				new BuildingData(TownStructure.Grasshouse02, -680f),
				new BuildingData(TownStructure.Boat, -820f),
				new BuildingData(TownStructure.Fence, -460f),
				new BuildingData(TownStructure.Well02, -410f),
				new BuildingData(TownStructure.Boat, -420f),
				new BuildingData(TownStructure.HorseLeft, -180f),
				new BuildingData(TownStructure.HorseRight, -250f),
				new BuildingData(TownStructure.CowRight, -165f),
				new BuildingData(TownStructure.Fence, -50f),
				new BuildingData(TownStructure.Grasshouse01, 80f),
				new BuildingData(TownStructure.Catapult, 230f),
				new BuildingData(TownStructure.WindMill, 330f),
				new BuildingData(TownStructure.Grasshouse02, 510f),
				new BuildingData(TownStructure.Boat, 600f),
				new BuildingData(TownStructure.ClothesRack, 700f),
				new BuildingData(TownStructure.HorseRight, 800f),
				new BuildingData(TownStructure.Fence, 1000f),
				new BuildingData(TownStructure.Tree01, 650f),
				new BuildingData(TownStructure.Tree01, -380f)
			};
			break;
		case TownName.England3:
			array = new BuildingData[43]
			{
				new BuildingData(TownStructure.Silhouette01, -850f),
				new BuildingData(TownStructure.Silhouette02, -600f),
				new BuildingData(TownStructure.Silhouette03, 800f),
				new BuildingData(TownStructure.Silhouette02, 300f),
				new BuildingData(TownStructure.Tree02, -500f),
				new BuildingData(TownStructure.Tree02, -400f),
				new BuildingData(TownStructure.Tree02, -350f),
				new BuildingData(TownStructure.StiltHouse01, -1000f),
				new BuildingData(TownStructure.Brickhouse04, -850f),
				new BuildingData(TownStructure.Catapult, -780f),
				new BuildingData(TownStructure.StiltHouse02, -580f),
				new BuildingData(TownStructure.Fence, -460f),
				new BuildingData(TownStructure.CowLeft, -1250f),
				new BuildingData(TownStructure.CowLeft, -1200f),
				new BuildingData(TownStructure.CowRight, -765f),
				new BuildingData(TownStructure.CowLeft, -650f),
				new BuildingData(TownStructure.Torch01, -300f),
				new BuildingData(TownStructure.Torch01, -350f),
				new BuildingData(TownStructure.Torch01, -410f),
				new BuildingData(TownStructure.Torch01, -450f),
				new BuildingData(TownStructure.CowRight, -365f),
				new BuildingData(TownStructure.Vikingboat, -420f),
				new BuildingData(TownStructure.Lighthouse, -180f),
				new BuildingData(TownStructure.Torch01, -250f),
				new BuildingData(TownStructure.Torch01, -165f),
				new BuildingData(TownStructure.CowLeft, -250f),
				new BuildingData(TownStructure.Fence, -50f),
				new BuildingData(TownStructure.Catapult, -90f),
				new BuildingData(TownStructure.CowRight, -105f),
				new BuildingData(TownStructure.StiltHouse02, 80f),
				new BuildingData(TownStructure.WindMill, 230f),
				new BuildingData(TownStructure.Catapult, 330f),
				new BuildingData(TownStructure.Brickhouse04, 510f),
				new BuildingData(TownStructure.CowLeft, 410f),
				new BuildingData(TownStructure.Vikingboat, 600f),
				new BuildingData(TownStructure.StiltHouse02, 900f),
				new BuildingData(TownStructure.Castle, 800f),
				new BuildingData(TownStructure.CowLeft, 700f),
				new BuildingData(TownStructure.CowRight, 720f),
				new BuildingData(TownStructure.CowLeft, 870f),
				new BuildingData(TownStructure.HorseLeft, 800f),
				new BuildingData(TownStructure.Well01, 1100f),
				new BuildingData(TownStructure.Tree01, 180f)
			};
			break;
		case TownName.England4:
			array = new BuildingData[29]
			{
				new BuildingData(TownStructure.Silhouette01, -550f),
				new BuildingData(TownStructure.Silhouette02, -100f),
				new BuildingData(TownStructure.Silhouette03, 600f),
				new BuildingData(TownStructure.Silhouette02, 300f),
				new BuildingData(TownStructure.Tree02, -500f),
				new BuildingData(TownStructure.Tree02, -400f),
				new BuildingData(TownStructure.Tree02, -350f),
				new BuildingData(TownStructure.Brickhouse01, -1000f),
				new BuildingData(TownStructure.Brickhouse03, -780f),
				new BuildingData(TownStructure.Brickhouse04, -580f),
				new BuildingData(TownStructure.Fence, -460f),
				new BuildingData(TownStructure.Well01, -410f),
				new BuildingData(TownStructure.Boat, -420f),
				new BuildingData(TownStructure.Bush01, -280f),
				new BuildingData(TownStructure.Lighthouse, -180f),
				new BuildingData(TownStructure.Brickhouse03, -50f),
				new BuildingData(TownStructure.Catapult, -90f),
				new BuildingData(TownStructure.Brickhouse04, 80f),
				new BuildingData(TownStructure.Catapult, 230f),
				new BuildingData(TownStructure.Catapult, 330f),
				new BuildingData(TownStructure.Belltower, 510f),
				new BuildingData(TownStructure.CowRight, 450f),
				new BuildingData(TownStructure.CowLeft, 565f),
				new BuildingData(TownStructure.Vikingboat, 600f),
				new BuildingData(TownStructure.Brickhouse02, 900f),
				new BuildingData(TownStructure.ClothesRack, 700f),
				new BuildingData(TownStructure.CowRight, 800f),
				new BuildingData(TownStructure.Well01, 1100f),
				new BuildingData(TownStructure.Tree01, 180f)
			};
			break;
		case TownName.England5:
			array = new BuildingData[22]
			{
				new BuildingData(TownStructure.WallCastle, -600f),
				new BuildingData(TownStructure.WallCastle, 150f),
				new BuildingData(TownStructure.Castle, -200f),
				new BuildingData(TownStructure.WallFlag, -880f),
				new BuildingData(TownStructure.WallFlag, -680f),
				new BuildingData(TownStructure.WallFlag, -480f),
				new BuildingData(TownStructure.WallFlag, 180f),
				new BuildingData(TownStructure.WallFlag, 380f),
				new BuildingData(TownStructure.WallFlag, 580f),
				new BuildingData(TownStructure.GreatWall, -700f),
				new BuildingData(TownStructure.GreatWall, 300f),
				new BuildingData(TownStructure.Catapult, -600f),
				new BuildingData(TownStructure.Catapult, -520f),
				new BuildingData(TownStructure.Tree01, -300f),
				new BuildingData(TownStructure.Tree01, 180f),
				new BuildingData(TownStructure.Bush02, -800f),
				new BuildingData(TownStructure.Bush02, -650f),
				new BuildingData(TownStructure.Bush02, 500f),
				new BuildingData(TownStructure.Boat, -420f),
				new BuildingData(TownStructure.Boat, 520f),
				new BuildingData(TownStructure.Boat, -120f),
				new BuildingData(TownStructure.Boat, 720f)
			};
			break;
		case TownName.England6:
			array = new BuildingData[35]
			{
				new BuildingData(TownStructure.Silhouette01, -550f),
				new BuildingData(TownStructure.Silhouette02, -100f),
				new BuildingData(TownStructure.Silhouette03, 600f),
				new BuildingData(TownStructure.Silhouette02, 300f),
				new BuildingData(TownStructure.Tree02, -550f),
				new BuildingData(TownStructure.Well01, -770f),
				new BuildingData(TownStructure.Talltree02, -700f),
				new BuildingData(TownStructure.Talltree03, -600f),
				new BuildingData(TownStructure.PortugalHouse2, -480f),
				new BuildingData(TownStructure.PortugalHouse1, -350f),
				new BuildingData(TownStructure.Talltree01, -420f),
				new BuildingData(TownStructure.Talltree02, -300f),
				new BuildingData(TownStructure.Boat, -620f),
				new BuildingData(TownStructure.Bush01, -280f),
				new BuildingData(TownStructure.PortugalHouse3, -180f),
				new BuildingData(TownStructure.PortugalCastle, 80f),
				new BuildingData(TownStructure.PortugalHouse2, -140f),
				new BuildingData(TownStructure.PortugalHouse1, -80f),
				new BuildingData(TownStructure.PortugalHouse2, 310f),
				new BuildingData(TownStructure.PortugalHouse1, 350f),
				new BuildingData(TownStructure.PortugalHouse3, 650f),
				new BuildingData(TownStructure.Boat04, 600f),
				new BuildingData(TownStructure.PortugalHouse2, 900f),
				new BuildingData(TownStructure.Fence, 700f),
				new BuildingData(TownStructure.Talltree02, 400f),
				new BuildingData(TownStructure.Talltree01, 470f),
				new BuildingData(TownStructure.Talltree02, 800f),
				new BuildingData(TownStructure.Talltree01, 860f),
				new BuildingData(TownStructure.Well02, 520f),
				new BuildingData(TownStructure.Smallbrownhouse, 200f),
				new BuildingData(TownStructure.Smallbrownhouse, 350f),
				new BuildingData(TownStructure.Smallbrownhouse, 400f),
				new BuildingData(TownStructure.Smallbrownhouse, 430f),
				new BuildingData(TownStructure.Smallbrownhouse, 620f),
				new BuildingData(TownStructure.Smallbrownhouse, 700f)
			};
			break;
		case TownName.England7:
			array = new BuildingData[26]
			{
				new BuildingData(TownStructure.Silhouette01, -50f),
				new BuildingData(TownStructure.Silhouette02, -450f),
				new BuildingData(TownStructure.Silhouette03, 800f),
				new BuildingData(TownStructure.Silhouette02, 200f),
				new BuildingData(TownStructure.Tree02, -500f),
				new BuildingData(TownStructure.Tree02, 400f),
				new BuildingData(TownStructure.Tree02, -350f),
				new BuildingData(TownStructure.Fence, -950f),
				new BuildingData(TownStructure.BarnHouse04, -50f),
				new BuildingData(TownStructure.BarnHouse04, -800f),
				new BuildingData(TownStructure.BarnHouse02, -580f),
				new BuildingData(TownStructure.ClothesRack, -400f),
				new BuildingData(TownStructure.Fence, 500f),
				new BuildingData(TownStructure.BarnHouse03, 320f),
				new BuildingData(TownStructure.Well01, -200f),
				new BuildingData(TownStructure.BarnHouse05, -300f),
				new BuildingData(TownStructure.Fence, 150f),
				new BuildingData(TownStructure.Catapult, 80f),
				new BuildingData(TownStructure.Boat, 100f),
				new BuildingData(TownStructure.BarnTower, 650f),
				new BuildingData(TownStructure.Fence, 750f),
				new BuildingData(TownStructure.BarnHouse01, 900f),
				new BuildingData(TownStructure.ClothesRack, 500f),
				new BuildingData(TownStructure.Boat, -650f),
				new BuildingData(TownStructure.WindMill, 1100f),
				new BuildingData(TownStructure.Tree01, 180f)
			};
			break;
		case TownName.England8:
			array = new BuildingData[13]
			{
				new BuildingData(TownStructure.PalmTree02, 150f),
				new BuildingData(TownStructure.PalmTree01, -450f),
				new BuildingData(TownStructure.PalmTree02, -1000f),
				new BuildingData(TownStructure.PalmTree01, 500f),
				new BuildingData(TownStructure.SandTower02, 415f),
				new BuildingData(TownStructure.SandWall02, 200f),
				new BuildingData(TownStructure.SandTower01, -100f),
				new BuildingData(TownStructure.SandTower03, -550f),
				new BuildingData(TownStructure.SandWall01, -350f),
				new BuildingData(TownStructure.Caravan02, 10f),
				new BuildingData(TownStructure.Caravan03, 550f),
				new BuildingData(TownStructure.Caravan03, 800f),
				new BuildingData(TownStructure.Caravan01, -770f)
			};
			break;
		case TownName.England9:
			array = new BuildingData[18]
			{
				new BuildingData(TownStructure.Silhouette01, -550f),
				new BuildingData(TownStructure.Silhouette02, 350f),
				new BuildingData(TownStructure.HillHouse04, -550f),
				new BuildingData(TownStructure.HillHouse05, 650f),
				new BuildingData(TownStructure.HillHouse01, -250f),
				new BuildingData(TownStructure.Catapult, -750f),
				new BuildingData(TownStructure.HillHouse02, -950f),
				new BuildingData(TownStructure.Torch01, -850f),
				new BuildingData(TownStructure.HillHouse03, 450f),
				new BuildingData(TownStructure.Torch01, 600f),
				new BuildingData(TownStructure.HillHouse06, 1100f),
				new BuildingData(TownStructure.HillHouse01, 800f),
				new BuildingData(TownStructure.Well01, 950f),
				new BuildingData(TownStructure.MountainHouse, 100f),
				new BuildingData(TownStructure.Torch01, -120f),
				new BuildingData(TownStructure.Torch01, 230f),
				new BuildingData(TownStructure.Boat02, -400f),
				new BuildingData(TownStructure.Boat02, 500f)
			};
			break;
		case TownName.England10:
			array = new BuildingData[21]
			{
				new BuildingData(TownStructure.Silhouette02, -100f),
				new BuildingData(TownStructure.Silhouette03, 600f),
				new BuildingData(TownStructure.YurtMain, 10f),
				new BuildingData(TownStructure.Fence, -460f),
				new BuildingData(TownStructure.Fence, -150f),
				new BuildingData(TownStructure.YurtWagon, -350f),
				new BuildingData(TownStructure.YurtWagon, 750f),
				new BuildingData(TownStructure.CowRight, -400f),
				new BuildingData(TownStructure.Fence, 150f),
				new BuildingData(TownStructure.Yurt01, -150f),
				new BuildingData(TownStructure.Yurt02, -550f),
				new BuildingData(TownStructure.Yurt05, -720f),
				new BuildingData(TownStructure.Yurt03, 200f),
				new BuildingData(TownStructure.Yurt02, 350f),
				new BuildingData(TownStructure.Yurt04, 500f),
				new BuildingData(TownStructure.Yurt05, 670f),
				new BuildingData(TownStructure.Boat, -420f),
				new BuildingData(TownStructure.Boat, 220f),
				new BuildingData(TownStructure.Catapult, -450f),
				new BuildingData(TownStructure.CowLeft, -50f),
				new BuildingData(TownStructure.CowRight, 800f)
			};
			break;
		case TownName.England11:
			array = new BuildingData[23]
			{
				new BuildingData(TownStructure.Silhouette06, -200f),
				new BuildingData(TownStructure.Silhouette06, 150f),
				new BuildingData(TownStructure.Bush01, -150f),
				new BuildingData(TownStructure.Bush02, 180f),
				new BuildingData(TownStructure.Bush01, -400f),
				new BuildingData(TownStructure.Bush02, 200f),
				new BuildingData(TownStructure.Bush02, 500f),
				new BuildingData(TownStructure.Treehouse03, -700f),
				new BuildingData(TownStructure.Treehouse02, -280f),
				new BuildingData(TownStructure.Treehouse02, 650f),
				new BuildingData(TownStructure.Treehouse03, 250f),
				new BuildingData(TownStructure.SmallTreehouse01, -20f),
				new BuildingData(TownStructure.SmallTreehouse02, -550f),
				new BuildingData(TownStructure.SmallTreehouse01, -600f),
				new BuildingData(TownStructure.SmallTreehouse02, -850f),
				new BuildingData(TownStructure.Treehouse01, 10f),
				new BuildingData(TownStructure.SmallTreehouse01, 150f),
				new BuildingData(TownStructure.SmallTreehouse02, -200f),
				new BuildingData(TownStructure.SmallTreehouse01, 560f),
				new BuildingData(TownStructure.SmallTreehouse02, 680f),
				new BuildingData(TownStructure.SmallTreehouse02, 410f),
				new BuildingData(TownStructure.Boat02, 60f),
				new BuildingData(TownStructure.Boat02, -450f)
			};
			break;
		case TownName.England12:
			array = new BuildingData[26]
			{
				new BuildingData(TownStructure.Silhouette01, -500f),
				new BuildingData(TownStructure.Silhouette03, 550f),
				new BuildingData(TownStructure.Silhouette02, -450f),
				new BuildingData(TownStructure.Silhouette02, 500f),
				new BuildingData(TownStructure.Orangehouse01, -425f),
				new BuildingData(TownStructure.Talltree02, 650f),
				new BuildingData(TownStructure.Talltree03, 700f),
				new BuildingData(TownStructure.Slantedcastle, 0f),
				new BuildingData(TownStructure.Fence, 950f),
				new BuildingData(TownStructure.Fence, -950f),
				new BuildingData(TownStructure.Well02, -850f),
				new BuildingData(TownStructure.Orangehouse02, -700f),
				new BuildingData(TownStructure.Orangehouse03, 750f),
				new BuildingData(TownStructure.Orangehouse04, 500f),
				new BuildingData(TownStructure.Catapult, 130f),
				new BuildingData(TownStructure.HorseLeft, -520f),
				new BuildingData(TownStructure.HorseRight, -600f),
				new BuildingData(TownStructure.HorseLeft, 980f),
				new BuildingData(TownStructure.HorseRight, 850f),
				new BuildingData(TownStructure.Talltree02, -1050f),
				new BuildingData(TownStructure.Talltree03, -1000f),
				new BuildingData(TownStructure.Talltree02, 1050f),
				new BuildingData(TownStructure.Talltree03, 1000f),
				new BuildingData(TownStructure.Talltree01, 1300f),
				new BuildingData(TownStructure.Jetty, -50f),
				new BuildingData(TownStructure.Boat04, -150f)
			};
			break;
		case TownName.England13:
			array = new BuildingData[26]
			{
				new BuildingData(TownStructure.Silhouette01, -550f),
				new BuildingData(TownStructure.Silhouette02, -100f),
				new BuildingData(TownStructure.Silhouette03, 400f),
				new BuildingData(TownStructure.Silhouette02, 200f),
				new BuildingData(TownStructure.Tree03, 550f),
				new BuildingData(TownStructure.Tree04, 700f),
				new BuildingData(TownStructure.Tree03, -950f),
				new BuildingData(TownStructure.Tallredtree02, 450f),
				new BuildingData(TownStructure.Tallredtree03, 500f),
				new BuildingData(TownStructure.Fence, 650f),
				new BuildingData(TownStructure.WindMill, 600f),
				new BuildingData(TownStructure.Whitecastle, 0f),
				new BuildingData(TownStructure.Whitecastlewall, -510f),
				new BuildingData(TownStructure.Pond01, 300f),
				new BuildingData(TownStructure.Tallredtree02, -850f),
				new BuildingData(TownStructure.Tallredtree03, -900f),
				new BuildingData(TownStructure.Whitesmallhouse, -910f),
				new BuildingData(TownStructure.Catapult, -430f),
				new BuildingData(TownStructure.ClothesRack, 800f),
				new BuildingData(TownStructure.CowRight, -720f),
				new BuildingData(TownStructure.HorseRight, -800f),
				new BuildingData(TownStructure.HorseLeft, 980f),
				new BuildingData(TownStructure.CowLeft, 850f),
				new BuildingData(TownStructure.Tallredtree02, 950f),
				new BuildingData(TownStructure.Tallredtree03, 900f),
				new BuildingData(TownStructure.Tallredtree01, 1200f)
			};
			break;
		case TownName.England14:
			array = new BuildingData[24]
			{
				new BuildingData(TownStructure.Silhouette01, -550f),
				new BuildingData(TownStructure.Silhouette02, -100f),
				new BuildingData(TownStructure.Silhouette03, 600f),
				new BuildingData(TownStructure.Silhouette02, 300f),
				new BuildingData(TownStructure.Talltree02, 550f),
				new BuildingData(TownStructure.Redmainhouse, 150f),
				new BuildingData(TownStructure.Talltree03, 1150f),
				new BuildingData(TownStructure.Talltree01, 950f),
				new BuildingData(TownStructure.Fattree01, 650f),
				new BuildingData(TownStructure.Fattree02, 1300f),
				new BuildingData(TownStructure.Talltree02, -1100f),
				new BuildingData(TownStructure.Talltree03, -1000f),
				new BuildingData(TownStructure.ClothesRack, 1100f),
				new BuildingData(TownStructure.Redwidehouse, 900f),
				new BuildingData(TownStructure.Fence, -480f),
				new BuildingData(TownStructure.Redtallhouse, -680f),
				new BuildingData(TownStructure.Fattree01, -920f),
				new BuildingData(TownStructure.HorseLeft, 1200f),
				new BuildingData(TownStructure.HorseLeft, -80f),
				new BuildingData(TownStructure.HorseRight, -150f),
				new BuildingData(TownStructure.Torch01, -480f),
				new BuildingData(TownStructure.Torch01, -420f),
				new BuildingData(TownStructure.Torch01, 485f),
				new BuildingData(TownStructure.Torch01, 425f)
			};
			break;
		case TownName.England15:
			array = new BuildingData[36]
			{
				new BuildingData(TownStructure.ClothesRack, 1000f),
				new BuildingData(TownStructure.Silhouette01, -450f),
				new BuildingData(TownStructure.Silhouette03, 600f),
				new BuildingData(TownStructure.Silhouette02, 300f),
				new BuildingData(TownStructure.Hay02, -950f),
				new BuildingData(TownStructure.Hay02, 980f),
				new BuildingData(TownStructure.Talltree02, 700f),
				new BuildingData(TownStructure.Talltree01, -1300f),
				new BuildingData(TownStructure.Bluewatermill, 600f),
				new BuildingData(TownStructure.Tree02, -700f),
				new BuildingData(TownStructure.Tree02, -550f),
				new BuildingData(TownStructure.Fence, -885f),
				new BuildingData(TownStructure.Blueroofhouse01, -800f),
				new BuildingData(TownStructure.Bluewindmill, -650f),
				new BuildingData(TownStructure.Fence, 960f),
				new BuildingData(TownStructure.Blueroofhouse02, -455f),
				new BuildingData(TownStructure.Blueroofhouse03, 900f),
				new BuildingData(TownStructure.Castlewithriver, 0f),
				new BuildingData(TownStructure.Talltree02, 250f),
				new BuildingData(TownStructure.Talltree03, 300f),
				new BuildingData(TownStructure.Bush02, -55f),
				new BuildingData(TownStructure.Well01, 1100f),
				new BuildingData(TownStructure.Tree01, 750f),
				new BuildingData(TownStructure.Talltree02, -1050f),
				new BuildingData(TownStructure.Talltree03, -1000f),
				new BuildingData(TownStructure.Talltree01, 1300f),
				new BuildingData(TownStructure.Hay01, 1200f),
				new BuildingData(TownStructure.Hay01, -1200f),
				new BuildingData(TownStructure.Hay03, -560f),
				new BuildingData(TownStructure.Hay01, -500f),
				new BuildingData(TownStructure.Hay03, 480f),
				new BuildingData(TownStructure.CowLeft, -1125f),
				new BuildingData(TownStructure.CowLeft, 600f),
				new BuildingData(TownStructure.CowLeft, 650f),
				new BuildingData(TownStructure.CowRight, 920f),
				new BuildingData(TownStructure.CowLeft, 1070f)
			};
			break;
		case TownName.England16:
			array = new BuildingData[19]
			{
				new BuildingData(TownStructure.Tree02, -500f),
				new BuildingData(TownStructure.Tree02, -50f),
				new BuildingData(TownStructure.StiltHouse03, 250f),
				new BuildingData(TownStructure.StiltHouse04, -350f),
				new BuildingData(TownStructure.StiltHouse05, -50f),
				new BuildingData(TownStructure.StiltHouse06, 500f),
				new BuildingData(TownStructure.StiltHouse07, -650f),
				new BuildingData(TownStructure.StiltHouse08, 900f),
				new BuildingData(TownStructure.Well01, -410f),
				new BuildingData(TownStructure.Boat, -620f),
				new BuildingData(TownStructure.CowLeft, -500f),
				new BuildingData(TownStructure.CowRight, -105f),
				new BuildingData(TownStructure.Boat, 400f),
				new BuildingData(TownStructure.Boat, 870f),
				new BuildingData(TownStructure.CowRight, 750f),
				new BuildingData(TownStructure.Well01, 1100f),
				new BuildingData(TownStructure.Tree01, 180f),
				new BuildingData(TownStructure.Tree01, -850f),
				new BuildingData(TownStructure.Tree01, 700f)
			};
			break;
		case TownName.England17:
			array = new BuildingData[25]
			{
				new BuildingData(TownStructure.Silhouette01, -550f),
				new BuildingData(TownStructure.Silhouette02, -100f),
				new BuildingData(TownStructure.Silhouette03, 600f),
				new BuildingData(TownStructure.Silhouette02, 300f),
				new BuildingData(TownStructure.Tree02, -600f),
				new BuildingData(TownStructure.Tree02, -400f),
				new BuildingData(TownStructure.Tree02, -100f),
				new BuildingData(TownStructure.Archway, -300f),
				new BuildingData(TownStructure.LanternHouse01, 30f),
				new BuildingData(TownStructure.LanternHouse03, 300f),
				new BuildingData(TownStructure.LanternHouse02, 500f),
				new BuildingData(TownStructure.LanternHouse04, -600f),
				new BuildingData(TownStructure.LanternHouse05, -750f),
				new BuildingData(TownStructure.LanternHouse06, 770f),
				new BuildingData(TownStructure.Well01, -450f),
				new BuildingData(TownStructure.Boat, -550f),
				new BuildingData(TownStructure.CowLeft, -350f),
				new BuildingData(TownStructure.CowRight, -150f),
				new BuildingData(TownStructure.Fence, -50f),
				new BuildingData(TownStructure.Well01, 200f),
				new BuildingData(TownStructure.Boat, 600f),
				new BuildingData(TownStructure.CowRight, 800f),
				new BuildingData(TownStructure.Catapult, 900f),
				new BuildingData(TownStructure.Tree01, 250f),
				new BuildingData(TownStructure.Tree01, 650f)
			};
			break;
		case TownName.England18:
			array = new BuildingData[10]
			{
				new BuildingData(TownStructure.CastleWithTrees, 50f),
				new BuildingData(TownStructure.TowerWithTrees02, 550f),
				new BuildingData(TownStructure.TowerWithTrees01, 450f),
				new BuildingData(TownStructure.TowerWithTrees01, -650f),
				new BuildingData(TownStructure.TowerWithTrees02, -350f),
				new BuildingData(TownStructure.Tallredtree01, 700f),
				new BuildingData(TownStructure.Tallredtree01, 920f),
				new BuildingData(TownStructure.Tallredtree03, 150f),
				new BuildingData(TownStructure.Tallredtree02, -800f),
				new BuildingData(TownStructure.Catapult, 800f)
			};
			break;
		case TownName.England19:
			array = new BuildingData[24]
			{
				new BuildingData(TownStructure.Silhouette04, -450f),
				new BuildingData(TownStructure.Silhouette04, 570f),
				new BuildingData(TownStructure.Woodenhouse01, -750f),
				new BuildingData(TownStructure.Leftriver, -300f),
				new BuildingData(TownStructure.Rightriver, 400f),
				new BuildingData(TownStructure.Brownwatermill, 150f),
				new BuildingData(TownStructure.Bush01, 0f),
				new BuildingData(TownStructure.Woodenhouse02, 25f),
				new BuildingData(TownStructure.Woodenhouse03, 860f),
				new BuildingData(TownStructure.Talltree03, 950f),
				new BuildingData(TownStructure.Talltree01, 925f),
				new BuildingData(TownStructure.Talltree03, -950f),
				new BuildingData(TownStructure.Talltree01, -985f),
				new BuildingData(TownStructure.Tree02, -800f),
				new BuildingData(TownStructure.Tree02, 600f),
				new BuildingData(TownStructure.Tree02, -650f),
				new BuildingData(TownStructure.Talltree02, 750f),
				new BuildingData(TownStructure.Talltree02, 1350f),
				new BuildingData(TownStructure.Talltree01, 1250f),
				new BuildingData(TownStructure.Jetty, 725f),
				new BuildingData(TownStructure.Boat, 600f),
				new BuildingData(TownStructure.Boat02, -650f),
				new BuildingData(TownStructure.Boat03, 530f),
				new BuildingData(TownStructure.Boat04, -350f)
			};
			break;
		case TownName.England20:
			array = new BuildingData[25]
			{
				new BuildingData(TownStructure.Silhouette05, -450f),
				new BuildingData(TownStructure.Silhouette05, 570f),
				new BuildingData(TownStructure.Silhouette03, 300f),
				new BuildingData(TownStructure.Talltree03, 950f),
				new BuildingData(TownStructure.Talltree01, 925f),
				new BuildingData(TownStructure.Talltree03, -950f),
				new BuildingData(TownStructure.Talltree01, -985f),
				new BuildingData(TownStructure.Fence, 960f),
				new BuildingData(TownStructure.CowRight, -185f),
				new BuildingData(TownStructure.Waterwreck01, -350f),
				new BuildingData(TownStructure.Waterwreck02, 525f),
				new BuildingData(TownStructure.Shipwreck03, 900f),
				new BuildingData(TownStructure.Castlesandtower02, 300f),
				new BuildingData(TownStructure.Fence, -530f),
				new BuildingData(TownStructure.Castlesandtower01, 0f),
				new BuildingData(TownStructure.Talltree02, 750f),
				new BuildingData(TownStructure.Talltree02, 1350f),
				new BuildingData(TownStructure.Talltree01, 1250f),
				new BuildingData(TownStructure.CowLeft, 1150f),
				new BuildingData(TownStructure.CowRight, 1225f),
				new BuildingData(TownStructure.Shipwreck02, -780f),
				new BuildingData(TownStructure.Shipwreck01, 180f),
				new BuildingData(TownStructure.Boat02, -650f),
				new BuildingData(TownStructure.Boat03, 530f),
				new BuildingData(TownStructure.Boat04, -350f)
			};
			break;
		case TownName.England21:
			array = new BuildingData[25]
			{
				new BuildingData(TownStructure.Silhouette02, -50f),
				new BuildingData(TownStructure.Silhouette02, 550f),
				new BuildingData(TownStructure.Flowerbush02, 50f),
				new BuildingData(TownStructure.Flowerbush02, 150f),
				new BuildingData(TownStructure.Flowerbush01, -200f),
				new BuildingData(TownStructure.Flowerbush03, 700f),
				new BuildingData(TownStructure.Flowerbush03, -700f),
				new BuildingData(TownStructure.Blueroofhouse04, -30f),
				new BuildingData(TownStructure.Blueroofhouse02, -400f),
				new BuildingData(TownStructure.Blueroofhouse05, 200f),
				new BuildingData(TownStructure.Blueroofhouse06, 420f),
				new BuildingData(TownStructure.Tree05, -750f),
				new BuildingData(TownStructure.Blueroofhouse05, -650f),
				new BuildingData(TownStructure.Flowerbush02, 1300f),
				new BuildingData(TownStructure.Blueroofhouse03, 850f),
				new BuildingData(TownStructure.Fence, 950f),
				new BuildingData(TownStructure.Blueroofhouse06, 1100f),
				new BuildingData(TownStructure.Tree07, 1150f),
				new BuildingData(TownStructure.Tree06, 1200f),
				new BuildingData(TownStructure.Tree06, -200f),
				new BuildingData(TownStructure.Tree05, 550f),
				new BuildingData(TownStructure.Fence, -500f),
				new BuildingData(TownStructure.Fence, 1200f),
				new BuildingData(TownStructure.Tree07, 900f),
				new BuildingData(TownStructure.Blueroofhouse03, 600f)
			};
			break;
		case TownName.England22:
			array = new BuildingData[23]
			{
				new BuildingData(TownStructure.Fattree02, -350f),
				new BuildingData(TownStructure.Fattree01, -570f),
				new BuildingData(TownStructure.Teepee06, 280f),
				new BuildingData(TownStructure.Teepee06, -600f),
				new BuildingData(TownStructure.Teepee07, -250f),
				new BuildingData(TownStructure.Teepee07, 580f),
				new BuildingData(TownStructure.TeepeeMain, 10f),
				new BuildingData(TownStructure.Teepee01, -200f),
				new BuildingData(TownStructure.Teepee04, -500f),
				new BuildingData(TownStructure.Teepee02, -50f),
				new BuildingData(TownStructure.Teepee03, 120f),
				new BuildingData(TownStructure.Teepee04, 250f),
				new BuildingData(TownStructure.Teepee05, 350f),
				new BuildingData(TownStructure.Fattree02, 420f),
				new BuildingData(TownStructure.Teepee03, 500f),
				new BuildingData(TownStructure.Fattree01, 650f),
				new BuildingData(TownStructure.Teepee02, 670f),
				new BuildingData(TownStructure.Teepee05, -400f),
				new BuildingData(TownStructure.Teepee03, -550f),
				new BuildingData(TownStructure.CowLeft, 820f),
				new BuildingData(TownStructure.Catapult, -700f),
				new BuildingData(TownStructure.CowRight, -750f),
				new BuildingData(TownStructure.CowRight, -300f)
			};
			break;
		case TownName.England23:
			array = new BuildingData[21]
			{
				new BuildingData(TownStructure.Silhouette07, 250f),
				new BuildingData(TownStructure.Silhouette08, -300f),
				new BuildingData(TownStructure.Talltree01, -150f),
				new BuildingData(TownStructure.Talltree01, 330f),
				new BuildingData(TownStructure.Talltree02, 80f),
				new BuildingData(TownStructure.Talltree03, 550f),
				new BuildingData(TownStructure.HayCave07, 230f),
				new BuildingData(TownStructure.HayCave01, 50f),
				new BuildingData(TownStructure.HayCave02, -70f),
				new BuildingData(TownStructure.HayCave04, 420f),
				new BuildingData(TownStructure.HayCave05, -320f),
				new BuildingData(TownStructure.HayCave06, -550f),
				new BuildingData(TownStructure.HayCave03, 700f),
				new BuildingData(TownStructure.Talltree02, -650f),
				new BuildingData(TownStructure.Boat02, 500f),
				new BuildingData(TownStructure.Boat02, -370f),
				new BuildingData(TownStructure.CowRight, 300f),
				new BuildingData(TownStructure.CowLeft, 790f),
				new BuildingData(TownStructure.CowRight, -190f),
				new BuildingData(TownStructure.Well01, 600f),
				new BuildingData(TownStructure.Talltree01, 770f)
			};
			break;
		case TownName.England24:
			array = new BuildingData[23]
			{
				new BuildingData(TownStructure.Silhouette01, -400f),
				new BuildingData(TownStructure.Silhouette02, -150f),
				new BuildingData(TownStructure.Silhouette01, 350f),
				new BuildingData(TownStructure.Silhouette02, 70f),
				new BuildingData(TownStructure.Talltree03, -330f),
				new BuildingData(TownStructure.Talltree02, 470f),
				new BuildingData(TownStructure.Talltree02, 10f),
				new BuildingData(TownStructure.SteepRoof01, -150f),
				new BuildingData(TownStructure.SteepRoof02, 130f),
				new BuildingData(TownStructure.SteepRoof03, 420f),
				new BuildingData(TownStructure.SteepRoof04, 300f),
				new BuildingData(TownStructure.SteepRoof04, -510f),
				new BuildingData(TownStructure.SteepRoof05, -650f),
				new BuildingData(TownStructure.SteepRoof05, 550f),
				new BuildingData(TownStructure.SteepRoof06, 650f),
				new BuildingData(TownStructure.Talltree01, 700f),
				new BuildingData(TownStructure.Well02, -400f),
				new BuildingData(TownStructure.CowRight, -350f),
				new BuildingData(TownStructure.CowLeft, -730f),
				new BuildingData(TownStructure.CowRight, 410f),
				new BuildingData(TownStructure.CowLeft, 750f),
				new BuildingData(TownStructure.Boat, 500f),
				new BuildingData(TownStructure.Boat, -550f)
			};
			break;
		case TownName.England25:
			array = new BuildingData[23]
			{
				new BuildingData(TownStructure.Silhouette09, 10f),
				new BuildingData(TownStructure.Bush02, 400f),
				new BuildingData(TownStructure.Bush01, -500f),
				new BuildingData(TownStructure.Tree01, 100f),
				new BuildingData(TownStructure.Tree02, -300f),
				new BuildingData(TownStructure.Tree02, 850f),
				new BuildingData(TownStructure.Well01, 660f),
				new BuildingData(TownStructure.Steeple01, -100f),
				new BuildingData(TownStructure.Steeple01, -900f),
				new BuildingData(TownStructure.Steeple03, 150f),
				new BuildingData(TownStructure.Steeple02, 270f),
				new BuildingData(TownStructure.Steeple06, 500f),
				new BuildingData(TownStructure.Steeple04, 750f),
				new BuildingData(TownStructure.Steeple05, -250f),
				new BuildingData(TownStructure.Steeple06, -500f),
				new BuildingData(TownStructure.Steeple04, -700f),
				new BuildingData(TownStructure.Tree02, -600f),
				new BuildingData(TownStructure.Bush01, -620f),
				new BuildingData(TownStructure.CowRight, 440f),
				new BuildingData(TownStructure.CowRight, -640f),
				new BuildingData(TownStructure.CowLeft, -1050f),
				new BuildingData(TownStructure.Boat, -400f),
				new BuildingData(TownStructure.Boat, 580f)
			};
			break;
		}
		return array;
	}
}
