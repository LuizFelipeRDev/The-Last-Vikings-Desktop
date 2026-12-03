using Microsoft.Xna.Framework;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.Game.World.Data;

internal class CloudData
{
	internal static Rectangle GetCloudRectangle(GameCloudType cloudtype, ref TEXTUREToDrawWith texturetouse)
	{
		int num = Game1.Rnd.Next(0, 3);
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		texturetouse = TEXTUREToDrawWith.Tex_VikingIslands;
		switch (cloudtype)
		{
		case GameCloudType.Ghibli:
			result = Game1.Rnd.Next(0, 3) switch
			{
				0 => new Rectangle(0, 464, 211, 99), 
				1 => new Rectangle(0, 366, 141, 97), 
				_ => new Rectangle(0, 292, 115, 73), 
			};
			break;
		case GameCloudType.OrangeGhibli:
			num = Game1.Rnd.Next(0, 3);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			result = num switch
			{
				0 => new Rectangle(0, 464, 211, 99), 
				1 => new Rectangle(0, 366, 141, 97), 
				_ => new Rectangle(0, 292, 115, 73), 
			};
			break;
		case GameCloudType.EV_StarsAsClouds:
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			result = new Rectangle(102, 0, 288, 221);
			break;
		}
		return result;
	}
}
