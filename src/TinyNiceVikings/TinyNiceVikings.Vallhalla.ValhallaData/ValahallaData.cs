using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Vallhalla.ValhallaData;

internal class ValahallaData
{
	public static Rectangle GetGroundRectangle()
	{
		return new Rectangle(511, 770, 512, 70);
	}

	public static Rectangle GetMountainFrontRectangle()
	{
		return new Rectangle(566, 438, 456, 331);
	}

	public static Rectangle GetMountainMiddleRectangle()
	{
		return new Rectangle(509, 250, 512, 187);
	}

	public static Rectangle GetMountainFurthestRectangle()
	{
		return new Rectangle(812, 867, 97, 114);
	}

	public static Rectangle GetMountainFurthestRectangle2()
	{
		return new Rectangle(910, 841, 114, 140);
	}

	public static Rectangle GetCloudRectangle()
	{
		return new Rectangle(509, 0, 512, 249);
	}

	public static Rectangle GetSunRectangle(int GetSun_0_getRingClosestToSun_1_GetFurthestFromSun2)
	{
		Rectangle rectangle = new Rectangle(0, 0, 1000, 1000);
		return GetSun_0_getRingClosestToSun_1_GetFurthestFromSun2 switch
		{
			0 => new Rectangle(511, 841, 143, 183), 
			1 => new Rectangle(512, 725, 44, 44), 
			_ => new Rectangle(500, 659, 65, 65), 
		};
	}

	public static Rectangle GetStarRectangle(int BigStar_0_SmallStarParticle_1)
	{
		Rectangle rectangle = new Rectangle(0, 0, 1000, 1000);
		return (BigStar_0_SmallStarParticle_1 != 0) ? new Rectangle(987, 982, 10, 10) : new Rectangle(995, 992, 29, 29);
	}

	internal static Rectangle GetOdinRectangle()
	{
		return Game1.WHitePixelRect;
	}

	internal static Rectangle GetOdinGlowRectangle()
	{
		return Game1.WHitePixelRect;
	}

	internal static Rectangle GetSpearRectangle()
	{
		return Game1.WHitePixelRect;
	}
}
