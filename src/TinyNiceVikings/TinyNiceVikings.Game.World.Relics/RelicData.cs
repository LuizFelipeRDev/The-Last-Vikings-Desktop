using Microsoft.Xna.Framework;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.Game.World.Relics;

internal class RelicData
{
	internal static Rectangle GetRelicRectangle(TownName townname)
	{
		Rectangle result = new Rectangle(823, 0, 12, 18);
		switch (townname)
		{
		case TownName.England1:
			result = new Rectangle(823, 0, 12, 18);
			break;
		case TownName.England2:
			result = new Rectangle(699, 0, 14, 16);
			break;
		case TownName.England3:
			result = new Rectangle(752, 0, 14, 19);
			break;
		case TownName.England4:
			result = new Rectangle(804, 0, 18, 17);
			break;
		case TownName.England5:
			result = new Rectangle(786, 0, 17, 17);
			break;
		case TownName.England6:
			result = new Rectangle(714, 0, 9, 18);
			break;
		case TownName.England7:
			result = new Rectangle(724, 0, 13, 13);
			break;
		case TownName.England8:
			result = new Rectangle(738, 0, 14, 17);
			break;
		case TownName.England9:
			result = new Rectangle(683, 0, 15, 14);
			break;
		case TownName.England10:
			result = new Rectangle(767, 0, 18, 17);
			break;
		case TownName.England11:
			result = new Rectangle(670, 0, 12, 16);
			break;
		case TownName.England12:
			result = new Rectangle(657, 0, 12, 18);
			break;
		case TownName.England13:
			result = new Rectangle(641, 0, 15, 15);
			break;
		case TownName.England14:
			result = new Rectangle(624, 0, 16, 14);
			break;
		case TownName.England15:
			result = new Rectangle(608, 0, 15, 15);
			break;
		case TownName.England16:
			result = new Rectangle(580, 17, 12, 16);
			break;
		case TownName.England17:
			result = new Rectangle(593, 17, 15, 13);
			break;
		case TownName.England18:
			result = new Rectangle(620, 16, 15, 14);
			break;
		case TownName.England19:
			result = new Rectangle(581, 0, 9, 15);
			break;
		case TownName.England20:
			result = new Rectangle(591, 0, 16, 16);
			break;
		case TownName.England21:
			result = new Rectangle(637, 33, 15, 13);
			break;
		case TownName.England22:
			result = new Rectangle(609, 16, 10, 16);
			break;
		case TownName.England23:
			result = new Rectangle(636, 16, 16, 16);
			break;
		case TownName.England24:
			result = new Rectangle(564, 0, 16, 14);
			break;
		case TownName.England25:
			result = new Rectangle(606, 33, 12, 16);
			break;
		}
		return result;
	}
}
