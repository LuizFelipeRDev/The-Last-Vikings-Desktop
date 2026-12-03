namespace TinyNiceVikings.Economy;

internal class WeaponMerging
{
	internal static bool TryTomergeweapon(int Percentage, int LevelAimingFor, int NumberOfPreviousTries, PlayerStats stats, Achievements_tlv achievements, Player player)
	{
		bool flag = false;
		flag = player.checkInSystem.GetM(Percentage);
		if (!flag)
		{
			switch (LevelAimingFor)
			{
			case 1:
				if (NumberOfPreviousTries > 3)
				{
					flag = true;
				}
				break;
			case 2:
				if (NumberOfPreviousTries > 6)
				{
					flag = true;
				}
				break;
			case 3:
				if (NumberOfPreviousTries > 7)
				{
					flag = true;
				}
				break;
			case 4:
				if (NumberOfPreviousTries > 10)
				{
					flag = true;
				}
				break;
			case 5:
				if (NumberOfPreviousTries > 15)
				{
					flag = true;
				}
				break;
			}
		}
		if (stats.TotalWeaponsMergedSuccessfully == 0)
		{
			flag = true;
		}
		else if (stats.TotalWeaponsMergedSuccessfully < 4 && !flag && Game1.Rnd.Next(0, 3) == 0)
		{
			flag = true;
		}
		if (stats.TotalConsecutiveWeaponMergeFails > 4 && !flag && (Game1.Rnd.Next(0, 3) == 0 || stats.TotalConsecutiveWeaponMergeFails >= 7))
		{
			flag = true;
		}
		if (flag)
		{
			stats.TotalWeaponsMergedSuccessfully++;
			stats.TotalConsecutiveWeaponMergeFails = 0;
			achievements.hasForgedAweapon(stats.TotalWeaponsMergedSuccessfully, LevelAimingFor);
		}
		else
		{
			stats.TotalWeaponMergesFailed++;
		}
		return flag;
	}
}
