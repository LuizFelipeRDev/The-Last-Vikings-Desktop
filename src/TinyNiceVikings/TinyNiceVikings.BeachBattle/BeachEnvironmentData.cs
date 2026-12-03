using Microsoft.Xna.Framework;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.BeachBattle;

internal class BeachEnvironmentData
{
	internal static BeachGroundType GetModulousValue(TownName townname)
	{
		int num = 0;
		int num2 = 1;
		if (townname < TownName.England11)
		{
			num2 = 3;
		}
		else if (townname < TownName.England12)
		{
			num2 = 2;
			num = 2;
		}
		else if (townname < TownName.France14)
		{
			num2 = 4;
			num = 0;
		}
		return (BeachGroundType)(num + (int)townname % num2);
	}

	internal static BattleFieldGroundType GetBattleFieldGroundType(TownName townname)
	{
		int num = 6;
		return (BattleFieldGroundType)((int)townname % num);
	}

	internal static BattleFieldTopEdgeType getTopBattleFieldTopEdgeType(TownName townname)
	{
		int num = 3;
		return (BattleFieldTopEdgeType)((int)townname % num);
	}

	internal static BeachWaterType GetWaterModulousValue(TownName townname)
	{
		int num = 0;
		int num2 = 1;
		if (townname < TownName.England11)
		{
			num2 = 3;
		}
		else if (townname < TownName.England12)
		{
			num2 = 2;
			num = 2;
		}
		else if (townname < TownName.France14)
		{
			num2 = 4;
			num = 0;
		}
		return (BeachWaterType)(num + (int)townname % num2);
	}

	internal static Rectangle GetBeachRect(BeachGroundType beachgroundType, ref TEXTUREToDrawWith texture)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		switch (beachgroundType)
		{
		case BeachGroundType.Sand:
			result = new Rectangle(0, 87, 125, 31);
			break;
		case BeachGroundType.Castle:
			result = new Rectangle(721, 946, 87, 20);
			break;
		case BeachGroundType.Grit:
			result = new Rectangle(0, 0, 125, 29);
			texture = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachGroundType.Stilts:
			result = new Rectangle(0, 30, 136, 34);
			texture = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachGroundType.pebbles:
			result = new Rectangle(83, 146, 125, 33);
			break;
		case BeachGroundType.SandWithFishingRods:
			result = new Rectangle(644, 920, 125, 43);
			texture = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachGroundType.GrayBrick:
			result = new Rectangle(800, 720, 52, 19);
			texture = TEXTUREToDrawWith.Tex_VikingIslands3;
			break;
		case BeachGroundType.PVPRaid_GroundTime:
			result = new Rectangle(80, 193, 189, 32);
			break;
		}
		return result;
	}

	internal static Rectangle GetWaterRect(BeachWaterType beachwaterType)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		switch (beachwaterType)
		{
		case BeachWaterType.ClearBlue:
			result = new Rectangle(0, 119, 256, 12);
			break;
		case BeachWaterType.Red:
			result = new Rectangle(499, 596, 256, 12);
			break;
		case BeachWaterType.PvPRaid_NightWater:
			result = new Rectangle(80, 180, 256, 12);
			break;
		}
		return result;
	}
}
