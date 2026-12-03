using Microsoft.Xna.Framework;

namespace TinyNiceVikings.TownMenu.RoutePicker;

internal class IconData
{
	internal static Rectangle LockedPVPRect = new Rectangle(34, 507, 77, 76);

	internal static Rectangle LockedPVPRaceRect = new Rectangle(0, 661, 77, 76);

	internal static Rectangle GetIconBaseRect(Route route)
	{
		Rectangle result = new Rectangle(0, 0, 100, 100);
		switch (route)
		{
		case Route.MultiPlayer:
			result = new Rectangle(34, 353, 77, 76);
			break;
		case Route.WorldBoss:
			result = new Rectangle(34, 430, 77, 76);
			break;
		case Route.Mercenaries:
			result = new Rectangle(112, 467, 115, 37);
			break;
		case Route.SinglePlayerGame:
			result = new Rectangle(112, 353, 115, 37);
			break;
		case Route.DailyCI:
			result = new Rectangle(112, 391, 115, 37);
			break;
		case Route.Mission02:
			result = new Rectangle(112, 429, 115, 37);
			break;
		}
		return result;
	}
}
