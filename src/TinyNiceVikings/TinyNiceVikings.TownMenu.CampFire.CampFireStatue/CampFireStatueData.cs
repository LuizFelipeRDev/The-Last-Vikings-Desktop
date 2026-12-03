using Microsoft.Xna.Framework;

namespace TinyNiceVikings.TownMenu.CampFire.CampFireStatue;

internal class CampFireStatueData
{
	internal static Rectangle GetRectForRightFoot(ref Vector2 DrawOrigin)
	{
		Rectangle result = new Rectangle(333, 746, 72, 55);
		DrawOrigin = new Vector2(-12f, 55f);
		return result;
	}

	internal static Rectangle GetRectForLeftFoot(ref Vector2 DrawOrigin)
	{
		Rectangle result = new Rectangle(280, 815, 48, 43);
		DrawOrigin = new Vector2(53f, 43f);
		return result;
	}

	internal static Rectangle GetRectForLowerBody(ref Vector2 DrawOrigin)
	{
		Rectangle result = new Rectangle(333, 802, 89, 35);
		DrawOrigin = new Vector2(47f, 63f);
		return result;
	}

	internal static Rectangle GetRectForUpperBody(ref Vector2 DrawOrigin)
	{
		Rectangle result = new Rectangle(363, 838, 123, 53);
		DrawOrigin = new Vector2(75f, 95f);
		return result;
	}

	internal static Rectangle GetRectForLeftHand(ref Vector2 DrawOrigin)
	{
		Rectangle result = new Rectangle(412, 893, 47, 65);
		DrawOrigin = new Vector2(89f, 65f);
		return result;
	}

	internal static Rectangle GetRectForRightHand(ref Vector2 DrawOrigin)
	{
		Rectangle result = new Rectangle(363, 892, 48, 66);
		DrawOrigin = new Vector2(-31f, 136f);
		return result;
	}

	internal static Rectangle GetRectForLowerHead(ref Vector2 DrawOrigin)
	{
		Rectangle result = new Rectangle(362, 959, 136, 65);
		DrawOrigin = new Vector2(90f, 136f);
		return result;
	}

	internal static Rectangle GetRectForUpperHeadLeft(ref Vector2 DrawOrigin)
	{
		Rectangle result = new Rectangle(0, 736, 115, 76);
		DrawOrigin = new Vector2(115f, 166f);
		return result;
	}

	internal static Rectangle GetRectForUpperHeadRight(ref Vector2 DrawOrigin)
	{
		Rectangle result = new Rectangle(280, 859, 82, 62);
		DrawOrigin = new Vector2(44f, 171f);
		return result;
	}

	internal static Rectangle GetRectForHelmetLeft(ref Vector2 DrawOrigin)
	{
		Rectangle result = new Rectangle(207, 730, 125, 84);
		DrawOrigin = new Vector2(123f, 217f);
		return result;
	}

	internal static Rectangle GetRectForHelmetRight(ref Vector2 DrawOrigin)
	{
		Rectangle result = new Rectangle(116, 717, 90, 95);
		DrawOrigin = new Vector2(36f, 249f);
		return result;
	}

	internal static Rectangle GetRectForTorchBase(ref Vector2 DrawOrigin)
	{
		Rectangle result = new Rectangle(249, 815, 30, 106);
		DrawOrigin = new Vector2(-66f, 217f);
		return result;
	}

	internal static Rectangle GetRectForTorchTop(ref Vector2 DrawOrigin)
	{
		Rectangle result = new Rectangle(249, 922, 112, 102);
		DrawOrigin = new Vector2(-13f, 301f);
		return result;
	}

	internal static Rectangle GetRectForTorchOrb(ref Vector2 DrawOrigin)
	{
		Rectangle result = new Rectangle(0, 813, 248, 211);
		DrawOrigin = new Vector2(122f, 301f);
		return result;
	}
}
