using Microsoft.Xna.Framework;

namespace TinyNiceVikings.LevelUpView.Environment;

internal class LevelUpData
{
	public static Rectangle GetPillarWithLightRect()
	{
		return new Rectangle(262, 650, 97, 49);
	}

	public static Rectangle GetPillarRect()
	{
		return new Rectangle(360, 650, 97, 49);
	}

	public static Rectangle GetGlowTriangleRect()
	{
		return new Rectangle(215, 76, 30, 31);
	}

	public static Rectangle GetDustCloudRect()
	{
		return new Rectangle(247, 12, 30, 22);
	}

	public static Rectangle GetLightBeamsRect()
	{
		return new Rectangle(242, 9, 35, 1);
	}
}
