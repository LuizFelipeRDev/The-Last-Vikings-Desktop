using Microsoft.Xna.Framework;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.Game.World.Data;

internal class TreeLineData
{
	internal static Rectangle GetTreeLineRectangle(TreeLineType treelinetype, ref TEXTUREToDrawWith texturetouse)
	{
		texturetouse = TEXTUREToDrawWith.Tex_VikingIslands;
		Rectangle result = new Rectangle(129, 1009, 512, 15);
		switch (treelinetype)
		{
		case TreeLineType.GreenTreesTreeLine:
			result = new Rectangle(129, 1009, 512, 15);
			break;
		case TreeLineType.OrangeTreesTreeLine:
			result = new Rectangle(129, 1009, 512, 15);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case TreeLineType.RedTreesTreeLine:
			result = new Rectangle(496, 422, 256, 15);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case TreeLineType.BrightSunLine:
			result = new Rectangle(146, 571, 256, 41);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case TreeLineType.NightSpruceTreeLine:
			result = new Rectangle(512, 1010, 512, 20);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands3;
			break;
		case TreeLineType.EV_StarLine:
			result = new Rectangle(102, 0, 288, 221);
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			break;
		case TreeLineType.EV_WinterWonderlandLine:
			result = new Rectangle(1, 592, 256, 14);
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			break;
		}
		return result;
	}
}
