using Microsoft.Xna.Framework;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.DiceRoller;

internal class DiceData
{
	internal static Rectangle GetRectangle(int FrameBaseValue)
	{
		Rectangle result = new Rectangle(0, 429, 30, 33);
		result.X = FrameBaseValue * 30;
		result.Y += 33 * Game1.Rnd.Next(0, 4);
		if (FrameBaseValue == 6)
		{
			result = new Rectangle(0, 562, 34, 35);
		}
		if (FrameBaseValue == 7)
		{
			result = new Rectangle(35, 562, 34, 35);
		}
		if (FrameBaseValue == 8)
		{
			result = new Rectangle(70, 562, 34, 35);
		}
		return result;
	}
}
