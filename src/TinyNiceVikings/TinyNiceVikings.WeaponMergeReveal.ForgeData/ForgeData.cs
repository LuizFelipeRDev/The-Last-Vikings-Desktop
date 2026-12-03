using Microsoft.Xna.Framework;

namespace TinyNiceVikings.WeaponMergeReveal.ForgeData;

internal class ForgeData
{
	public static Rectangle GetGroundRectangle()
	{
		return new Rectangle(3, 558, 524, 21);
	}

	public static Rectangle GetSpikesFrontRectangle()
	{
		return new Rectangle(4, 580, 482, 34);
	}

	public static Rectangle GetCeilingRocksFrontRectangle()
	{
		return new Rectangle(0, 122, 414, 168);
	}

	public static Rectangle GetCeilingRocksMiddleRectangle()
	{
		return new Rectangle(3, 438, 508, 119);
	}

	public static Rectangle GetCeilingRocksBackRectangle()
	{
		return new Rectangle(0, 293, 507, 144);
	}

	public static Rectangle GetPlatformRectangle()
	{
		return new Rectangle(312, 0, 43, 31);
	}

	public static Rectangle GetWeaponSmithRectangle()
	{
		return new Rectangle(215, 60, 26, 15);
	}

	public static Rectangle GetSparksRectangle()
	{
		return new Rectangle(223, 4, 7, 7);
	}

	public static Rectangle GetFireRectangle()
	{
		return new Rectangle(212, 36, 23, 23);
	}

	public static Rectangle GetCeilingGlowRectange()
	{
		return new Rectangle(3, 650, 129, 110);
	}

	public static Rectangle GetCeilingGlow2Rectange()
	{
		return new Rectangle(133, 650, 129, 110);
	}
}
