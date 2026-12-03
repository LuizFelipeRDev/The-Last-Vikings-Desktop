using Microsoft.Xna.Framework;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner;

internal class ResultsBannerData
{
	internal static Rectangle GetBannerRect(bool Won, bool Draw)
	{
		Rectangle result = new Rectangle(85, 597, 88, 12);
		if (Draw)
		{
			result = new Rectangle(85, 623, 52, 12);
		}
		else if (!Won)
		{
			result = new Rectangle(85, 610, 74, 12);
		}
		return result;
	}

	internal static Rectangle GetAllyRect()
	{
		return new Rectangle(85, 636, 90, 13);
	}
}
