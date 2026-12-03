using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.TownMenu.MapViewer.Icons;

internal class PositionSetUp
{
	internal static float IconLayoutMaxWidth = 800f;

	private static float NumberPerRow = 5f;

	internal static void SetUpPositionsForIcons(Icon[] icons, ref Vector2 Origin, ref bool ChainIsBroken, ref float WaveVerticalOrigin, float TitleHeight)
	{
		float num = IconLayoutMaxWidth / (NumberPerRow * 2f - 1f);
		float num2 = num;
		num2 *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		int num3 = 0;
		int num4 = 0;
		float num5 = 0f;
		for (int i = 0; i < icons.Length; i++)
		{
			icons[i].vLocation = new Vector2(num5 + (float)(num4 * 2) * num, TitleHeight + num2 * 0.5f + (float)num3 * num2);
			if (i % 10 >= 5)
			{
				icons[i].vLocation = new Vector2(num5 - (float)(num4 * 2) * num + num * 8f, TitleHeight + num2 * 0.5f + (float)num3 * num2);
			}
			num4++;
			bool flag = false;
			if (icons[i].reicstatus != RELICSTATUS.HELDBYPLAYER)
			{
				flag = true;
			}
			bool flag2 = true;
			IconBridgeType iconbridgetype = IconBridgeType.LeftToRightLocked;
			if (i + 1 < icons.Length)
			{
				if (icons[i + 1].reicstatus == RELICSTATUS.HELDBYPLAYER || icons[i + 1].reicstatus == RELICSTATUS.RELIC_JUST_TAKEN_IN_LAST_RAID_HOLDINGTOSHOWINREWARDSSCREEN)
				{
					flag2 = false;
					iconbridgetype = IconBridgeType.LeftToRightGold;
				}
				else
				{
					ChainIsBroken = true;
				}
			}
			if (num3 % 2 != 0)
			{
				iconbridgetype = (flag2 ? IconBridgeType.RightToLeftLocked : IconBridgeType.RightToLeftGold);
			}
			if (num4 == 5 && num3 % 2 == 1)
			{
				iconbridgetype = ((!flag2) ? IconBridgeType.AngleRightToLeftGold : IconBridgeType.AngleRightTpLeftLocked);
			}
			if ((float)num4 >= NumberPerRow)
			{
				num3++;
				num4 = 0;
				if (num3 % 2 == 0)
				{
					num5 = 0f;
				}
				else
				{
					num5 = num;
					iconbridgetype = ((!flag2) ? IconBridgeType.AngleLeftToRightGold : IconBridgeType.AngleLeftToRightLocked);
				}
			}
			icons[i].SetUpicondridge(iconbridgetype, num, ChainIsBroken || flag);
		}
		WaveVerticalOrigin += num2 * 1f + icons[icons.Length - 1].vLocation.Y;
	}
}
