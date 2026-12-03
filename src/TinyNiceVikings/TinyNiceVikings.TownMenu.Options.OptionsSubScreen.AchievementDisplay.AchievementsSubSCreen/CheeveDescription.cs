using SEngine.Localization;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.AchievementDisplay.AchievementsSubSCreen;

internal class CheeveDescription
{
	internal static string GetDescription(int Index, Player player, bool CanClaimReward)
	{
		string text = Localization.GetText(1760);
		bool hasBeenEarned = player.achievements.achievemnts_Statuses[Index].HasBeenEarned;
		bool rewardclaimed = player.achievements.achievemnts_Statuses[Index].rewardclaimed;
		switch ((ACHIEVEMENT_TYPE)Index)
		{
		case ACHIEVEMENT_TYPE.hasBuiltTheSecondBoat:
			text = (hasBeenEarned ? Localization.GetText(1796) : Localization.GetText(1761));
			break;
		case ACHIEVEMENT_TYPE.hasBuiltTheThirdBoat:
			text = (hasBeenEarned ? Localization.GetText(1797) : Localization.GetText(1762));
			break;
		case ACHIEVEMENT_TYPE.hasBuiltTheFifthBoat:
			text = (hasBeenEarned ? Localization.GetText(1798) : Localization.GetText(1763));
			break;
		case ACHIEVEMENT_TYPE.hasBuiltTheTenthBoat:
			text = (hasBeenEarned ? Localization.GetText(1799) : Localization.GetText(1764));
			break;
		case ACHIEVEMENT_TYPE.HasMetMaria:
			text = (hasBeenEarned ? Localization.GetText(1800) : Localization.GetText(1765));
			break;
		case ACHIEVEMENT_TYPE.HasMetMariaFiftyTimes:
			text = (hasBeenEarned ? Localization.GetText(1801) : (Localization.GetText(1767) + string.Format(Localization.GetText(1767), player.stats.MariaTreasureTaken)));
			break;
		case ACHIEVEMENT_TYPE.HasCheckedInOn10DifferentDays:
			text = (hasBeenEarned ? Localization.GetText(1802) : (string.Format(Localization.GetText(1768), 10) + string.Format(Localization.GetText(1769), player.checkInSystem.TotalUniqueDaysCheckedIn)));
			break;
		case ACHIEVEMENT_TYPE.HasCheckedInOn25DifferentDays:
			text = (hasBeenEarned ? Localization.GetText(1803) : (string.Format(Localization.GetText(1768), 25) + string.Format(Localization.GetText(1769), player.checkInSystem.TotalUniqueDaysCheckedIn)));
			break;
		case ACHIEVEMENT_TYPE.hasCheckedInOn50DifferentDays:
			text = (hasBeenEarned ? Localization.GetText(1804) : (string.Format(Localization.GetText(1768), 50) + string.Format(Localization.GetText(1769), player.checkInSystem.TotalUniqueDaysCheckedIn)));
			break;
		case ACHIEVEMENT_TYPE.hasCheckedInOn100DifferentDays:
			text = (hasBeenEarned ? Localization.GetText(1805) : (string.Format(Localization.GetText(1768), 100) + string.Format(Localization.GetText(1769), player.checkInSystem.TotalUniqueDaysCheckedIn)));
			break;
		case ACHIEVEMENT_TYPE.hasBeatenWave5:
			text = (hasBeenEarned ? Localization.GetText(1806) : Localization.GetText(1776));
			break;
		case ACHIEVEMENT_TYPE.hasBeatenWave15:
			text = (hasBeenEarned ? Localization.GetText(1807) : Localization.GetText(1777));
			break;
		case ACHIEVEMENT_TYPE.HasReachedTheSecondJourney:
			text = (hasBeenEarned ? Localization.GetText(1808) : Localization.GetText(1778));
			break;
		case ACHIEVEMENT_TYPE.HasReachedTheThrirdJourney:
			text = (hasBeenEarned ? Localization.GetText(1809) : Localization.GetText(1779));
			break;
		case ACHIEVEMENT_TYPE.HasReachedBuiltTheTownStatue:
			text = (hasBeenEarned ? Localization.GetText(1810) : Localization.GetText(1780));
			break;
		case ACHIEVEMENT_TYPE.HasUnlocked10Heroes:
			text = (hasBeenEarned ? string.Format(Localization.GetText(1811), 10) : string.Format(Localization.GetText(1781), 10));
			break;
		case ACHIEVEMENT_TYPE.HasUnlocked40Heroes:
			text = (hasBeenEarned ? string.Format(Localization.GetText(1811), 40) : string.Format(Localization.GetText(1781), 40));
			break;
		case ACHIEVEMENT_TYPE.HasLevelledUpAHero:
			text = (hasBeenEarned ? Localization.GetText(1813) : Localization.GetText(1783));
			break;
		case ACHIEVEMENT_TYPE.HasLevelledUpAHeroToLevel5:
			text = (hasBeenEarned ? Localization.GetText(1814) : Localization.GetText(1784));
			break;
		case ACHIEVEMENT_TYPE.hasCollected10UniqueWeapons:
			text = (hasBeenEarned ? string.Format(Localization.GetText(1815), 10) : string.Format(Localization.GetText(1785), 10));
			break;
		case ACHIEVEMENT_TYPE.hasCollected50UniqueWeapons:
			text = (hasBeenEarned ? string.Format(Localization.GetText(1815), 50) : string.Format(Localization.GetText(1785), 50));
			break;
		case ACHIEVEMENT_TYPE.HasForgedAWeapon:
			text = (hasBeenEarned ? Localization.GetText(1817) : Localization.GetText(1787));
			break;
		case ACHIEVEMENT_TYPE.HasForgedAweaponToMaximimLevel:
			text = (hasBeenEarned ? Localization.GetText(1818) : Localization.GetText(1788));
			break;
		case ACHIEVEMENT_TYPE.HasForgedTenWeapons:
			text = (hasBeenEarned ? string.Format(Localization.GetText(1819), 10) : (string.Format(Localization.GetText(1789), 10) + string.Format(Localization.GetText(1792), player.stats.TotalWeaponsMergedSuccessfully)));
			break;
		case ACHIEVEMENT_TYPE.HasForgedOneHundredWeapons:
			text = (hasBeenEarned ? string.Format(Localization.GetText(1819), 100) : (string.Format(Localization.GetText(1789), 100) + string.Format(Localization.GetText(1792), player.stats.TotalWeaponsMergedSuccessfully)));
			break;
		case ACHIEVEMENT_TYPE.HasForgedOneThousandWeapons:
			text = (hasBeenEarned ? (string.Format(Localization.GetText(1819), 1000) + Localization.GetText(1823)) : (string.Format(Localization.GetText(1789), 1000) + string.Format(Localization.GetText(1792), player.stats.TotalWeaponsMergedSuccessfully)));
			break;
		case ACHIEVEMENT_TYPE.HasDestroyedafriendsrelic:
			text = (hasBeenEarned ? Localization.GetText(1824) : Localization.GetText(1793));
			break;
		case ACHIEVEMENT_TYPE.HasDestroyedTenfriendsrelics:
			text = (hasBeenEarned ? Localization.GetText(1825) : string.Format(Localization.GetText(1794), player.stats.SmashesToFriends));
			break;
		case ACHIEVEMENT_TYPE.Secret_HasShownMercy:
			text = (hasBeenEarned ? Localization.GetText(1826) : Localization.GetText(1795));
			break;
		}
		if (CanClaimReward)
		{
			text += Localization.GetText(1827);
		}
		return text;
	}
}
