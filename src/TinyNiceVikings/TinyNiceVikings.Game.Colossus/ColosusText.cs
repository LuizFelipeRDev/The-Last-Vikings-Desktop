using SEngine.Localization;

namespace TinyNiceVikings.Game.Colossus;

internal class ColosusText
{
	internal static string GetColosusText(int RewardIndex, bool IsForGuardianDefeat)
	{
		string result = " ";
		int num = 0;
		switch (RewardIndex)
		{
		case 0:
			num = Game1.Rnd.Next(0, 3);
			if (!IsForGuardianDefeat)
			{
				switch (num)
				{
				case 0:
					result = Localization.GetText(358);
					break;
				case 1:
					result = Localization.GetText(359);
					break;
				case 2:
					result = Localization.GetText(360);
					break;
				}
			}
			else
			{
				result = Localization.GetText(361);
			}
			break;
		case 1:
			num = Game1.Rnd.Next(0, 3);
			if (!IsForGuardianDefeat)
			{
				switch (num)
				{
				case 0:
					result = Localization.GetText(362);
					break;
				case 1:
					result = Localization.GetText(363);
					break;
				case 2:
					result = Localization.GetText(364);
					break;
				}
			}
			else
			{
				result = Localization.GetText(365);
			}
			break;
		case 2:
			num = Game1.Rnd.Next(0, 3);
			if (!IsForGuardianDefeat)
			{
				switch (num)
				{
				case 0:
					result = Localization.GetText(366);
					break;
				case 1:
					result = Localization.GetText(367);
					break;
				case 2:
					result = Localization.GetText(368);
					break;
				}
			}
			else
			{
				result = Localization.GetText(369);
			}
			break;
		case 3:
			num = Game1.Rnd.Next(0, 2);
			if (!IsForGuardianDefeat)
			{
				switch (num)
				{
				case 0:
					result = Localization.GetText(370);
					break;
				case 1:
					result = Localization.GetText(371);
					break;
				}
			}
			else
			{
				result = Localization.GetText(372);
			}
			break;
		case 4:
			num = Game1.Rnd.Next(0, 2);
			if (!IsForGuardianDefeat)
			{
				switch (num)
				{
				case 0:
					result = Localization.GetText(373);
					break;
				case 1:
					result = Localization.GetText(374);
					break;
				}
			}
			else
			{
				result = Localization.GetText(375);
			}
			break;
		case 5:
			num = Game1.Rnd.Next(0, 2);
			if (!IsForGuardianDefeat)
			{
				switch (num)
				{
				case 0:
					result = Localization.GetText(376);
					break;
				case 1:
					result = Localization.GetText(377);
					break;
				}
			}
			else
			{
				result = Localization.GetText(378);
			}
			break;
		case 6:
			num = Game1.Rnd.Next(0, 2);
			if (!IsForGuardianDefeat)
			{
				switch (num)
				{
				case 0:
					result = Localization.GetText(379);
					break;
				case 1:
					result = Localization.GetText(380);
					break;
				}
			}
			else
			{
				result = Localization.GetText(381);
			}
			break;
		case 7:
			num = Game1.Rnd.Next(0, 2);
			if (!IsForGuardianDefeat)
			{
				switch (num)
				{
				case 0:
					result = Localization.GetText(379);
					break;
				case 1:
					result = Localization.GetText(380);
					break;
				}
			}
			else
			{
				result = Localization.GetText(381);
			}
			break;
		case 8:
			num = Game1.Rnd.Next(0, 2);
			if (!IsForGuardianDefeat)
			{
				switch (num)
				{
				case 0:
					result = Localization.GetText(385);
					break;
				case 1:
					result = Localization.GetText(386);
					break;
				}
			}
			else
			{
				result = Localization.GetText(387);
			}
			break;
		case 9:
			num = Game1.Rnd.Next(0, 2);
			if (!IsForGuardianDefeat)
			{
				switch (num)
				{
				case 0:
					result = Localization.GetText(388);
					break;
				case 1:
					result = Localization.GetText(389);
					break;
				}
			}
			else
			{
				result = Localization.GetText(390);
			}
			break;
		case 10:
			num = Game1.Rnd.Next(0, 2);
			if (!IsForGuardianDefeat)
			{
				switch (num)
				{
				case 0:
					result = Localization.GetText(391);
					break;
				case 1:
					result = Localization.GetText(392);
					break;
				}
			}
			else
			{
				result = Localization.GetText(393);
			}
			break;
		case 11:
			num = Game1.Rnd.Next(0, 2);
			if (!IsForGuardianDefeat)
			{
				switch (num)
				{
				case 0:
					result = Localization.GetText(394);
					break;
				case 1:
					result = Localization.GetText(395);
					break;
				}
			}
			else
			{
				result = Localization.GetText(396);
			}
			break;
		case 12:
			num = Game1.Rnd.Next(0, 2);
			if (!IsForGuardianDefeat)
			{
				switch (num)
				{
				case 0:
					result = Localization.GetText(397);
					break;
				case 1:
					result = Localization.GetText(398);
					break;
				}
			}
			else
			{
				result = Localization.GetText(399);
			}
			break;
		case 13:
			num = Game1.Rnd.Next(0, 2);
			if (!IsForGuardianDefeat)
			{
				switch (num)
				{
				case 0:
					result = Localization.GetText(400);
					break;
				case 1:
					result = Localization.GetText(401);
					break;
				}
			}
			else
			{
				result = Localization.GetText(402);
			}
			break;
		case 14:
			num = Game1.Rnd.Next(0, 2);
			if (!IsForGuardianDefeat)
			{
				switch (num)
				{
				case 0:
					result = Localization.GetText(403);
					break;
				case 1:
					result = Localization.GetText(404);
					break;
				}
			}
			else
			{
				result = Localization.GetText(405);
			}
			break;
		case 15:
			num = Game1.Rnd.Next(0, 2);
			if (!IsForGuardianDefeat)
			{
				switch (num)
				{
				case 0:
					result = Localization.GetText(406);
					break;
				case 1:
					result = Localization.GetText(407);
					break;
				}
			}
			else
			{
				result = Localization.GetText(408);
			}
			break;
		}
		return result;
	}
}
