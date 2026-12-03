using Microsoft.Xna.Framework;
using TinyNiceVikings.Annalytics.gpgs;

namespace TinyNiceVikings.LandBattles.LevlledButtons;

internal class LevelButtonData
{
	internal static LocationOfSpend GetLevellButtonTypeToLocationOfSpend(LevellButtonType buttontype)
	{
		LocationOfSpend locationOfSpend = LocationOfSpend.None;
		switch (buttontype)
		{
		case LevellButtonType.SiegeTower_MoreHeroes:
			locationOfSpend = LocationOfSpend.SiegeTower_Herores;
			break;
		case LevellButtonType.SiegeTower_MoreRecruits:
			locationOfSpend = LocationOfSpend.SiegeTower_Barracks;
			break;
		case LevellButtonType.SiegeTower_MoreBarSpeed:
			locationOfSpend = LocationOfSpend.SiegeTower_BarSpeed;
			break;
		case LevellButtonType.SiegeTower_TrainTroops:
			locationOfSpend = LocationOfSpend.SiegeTower_RecruitTraining;
			break;
		}
		if (locationOfSpend == LocationOfSpend.None)
		{
		}
		return locationOfSpend;
	}

	internal static Rectangle GetLevelButtonRectangle(LevellButtonType leveltype)
	{
		Rectangle result = new Rectangle(0, 0, 1, 1);
		switch (leveltype)
		{
		case LevellButtonType.SiegeTower_MoreRecruits:
			result = new Rectangle(193, 326, 21, 21);
			break;
		case LevellButtonType.SiegeTower_MoreHeroes:
			result = new Rectangle(215, 282, 21, 21);
			break;
		case LevellButtonType.SiegeTower_MoreBarSpeed:
			result = new Rectangle(215, 326, 21, 21);
			break;
		case LevellButtonType.SiegeTower_TrainTroops:
			result = new Rectangle(215, 304, 21, 21);
			break;
		case LevellButtonType.Game_ExtraAttack:
			result = new Rectangle(193, 260, 21, 21);
			break;
		case LevellButtonType.Game_ExtraCritical:
			result = new Rectangle(193, 304, 21, 21);
			break;
		case LevellButtonType.Game_ExtraEvade:
			result = new Rectangle(193, 282, 21, 21);
			break;
		case LevellButtonType.Game_ExtraBarSpeed:
			result = new Rectangle(215, 326, 21, 21);
			break;
		case LevellButtonType.Game_ReplenishATroop:
			result = new Rectangle(193, 326, 21, 21);
			break;
		case LevellButtonType.Game_Special:
			result = new Rectangle(193, 348, 21, 21);
			break;
		}
		return result;
	}
}
