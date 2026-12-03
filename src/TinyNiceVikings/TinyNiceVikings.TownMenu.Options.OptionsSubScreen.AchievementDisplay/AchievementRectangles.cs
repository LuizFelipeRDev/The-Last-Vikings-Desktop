using Microsoft.Xna.Framework;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.AchievementDisplay;

internal class AchievementRectangles
{
	internal static Rectangle GetDrawRectForAchievement(ACHIEVEMENT_TYPE achievement)
	{
		Rectangle result = new Rectangle(0, 0, 1, 1);
		switch (achievement)
		{
		case ACHIEVEMENT_TYPE.hasBuiltTheSecondBoat:
			result = new Rectangle(0, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.hasBuiltTheThirdBoat:
			result = new Rectangle(33, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.hasBuiltTheFifthBoat:
			result = new Rectangle(66, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.hasBuiltTheTenthBoat:
			result = new Rectangle(99, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasMetMaria:
			result = new Rectangle(132, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasMetMariaFiftyTimes:
			result = new Rectangle(165, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasCheckedInOn10DifferentDays:
			result = new Rectangle(198, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasCheckedInOn25DifferentDays:
			result = new Rectangle(231, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.hasCheckedInOn50DifferentDays:
			result = new Rectangle(264, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.hasCheckedInOn100DifferentDays:
			result = new Rectangle(297, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.hasBeatenWave5:
			result = new Rectangle(330, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.hasBeatenWave15:
			result = new Rectangle(363, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasReachedTheSecondJourney:
			result = new Rectangle(396, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasReachedTheThrirdJourney:
			result = new Rectangle(429, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasReachedBuiltTheTownStatue:
			result = new Rectangle(462, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasUnlocked10Heroes:
			result = new Rectangle(495, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasUnlocked40Heroes:
			result = new Rectangle(528, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasLevelledUpAHero:
			result = new Rectangle(561, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasLevelledUpAHeroToLevel5:
			result = new Rectangle(594, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.hasCollected10UniqueWeapons:
			result = new Rectangle(627, 194, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.hasCollected50UniqueWeapons:
			result = new Rectangle(0, 227, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasForgedAWeapon:
			result = new Rectangle(33, 227, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasForgedAweaponToMaximimLevel:
			result = new Rectangle(66, 227, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasForgedTenWeapons:
			result = new Rectangle(99, 227, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasForgedOneHundredWeapons:
			result = new Rectangle(132, 227, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasForgedOneThousandWeapons:
			result = new Rectangle(165, 227, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasDestroyedafriendsrelic:
			result = new Rectangle(198, 227, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.HasDestroyedTenfriendsrelics:
			result = new Rectangle(231, 227, 32, 32);
			break;
		case ACHIEVEMENT_TYPE.Secret_HasShownMercy:
			result = new Rectangle(264, 227, 32, 32);
			break;
		}
		return result;
	}
}
