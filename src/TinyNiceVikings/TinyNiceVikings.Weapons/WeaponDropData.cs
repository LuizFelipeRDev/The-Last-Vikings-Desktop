using System.Collections.Generic;

namespace TinyNiceVikings.Weapons;

internal class WeaponDropData
{
	private WeaponDropDataEntry[] weapondropdataentries;

	private WeaponsByLevel[] weaponsbylevel;

	private void makeweapondropdataentries()
	{
		weapondropdataentries = new WeaponDropDataEntry[50];
		weapondropdataentries[0] = new WeaponDropDataEntry(30, new int[3] { 19, 21, 24 }, 1, -1);
		weapondropdataentries[1] = new WeaponDropDataEntry(70, new int[6] { 1, 2, 4, 6, 7, 11 }, 0, 2);
		weapondropdataentries[2] = new WeaponDropDataEntry(65, new int[5] { 3, 7, 8, 13, 15 }, 0, 2);
		weapondropdataentries[3] = new WeaponDropDataEntry(80, new int[5] { 0, 1, 2, 5, 9 }, 0, 2);
		weapondropdataentries[4] = new WeaponDropDataEntry(40, new int[4] { 15, 16, 19, 22 }, 0, 4);
		weapondropdataentries[5] = new WeaponDropDataEntry(55, new int[6] { 4, 6, 7, 17, 20, 23 }, 0, 2);
		weapondropdataentries[6] = new WeaponDropDataEntry(55, new int[6] { 0, 1, 3, 6, 10, 20 }, 1, -1);
		weapondropdataentries[7] = new WeaponDropDataEntry(20, new int[4] { 7, 12, 17, 18 }, 1, -1);
		weapondropdataentries[8] = new WeaponDropDataEntry(10, new int[4] { 8, 9, 13, 21 }, 4, -1);
		weapondropdataentries[9] = new WeaponDropDataEntry(60, new int[4] { 8, 10, 14, 21 }, 0, 4);
		weapondropdataentries[10] = new WeaponDropDataEntry(40, new int[6] { 1, 2, 3, 9, 13, 23 }, 1, -1);
		weapondropdataentries[11] = new WeaponDropDataEntry(80, new int[5] { 0, 1, 3, 7, 14 }, 0, 2);
		weapondropdataentries[12] = new WeaponDropDataEntry(30, new int[5] { 5, 12, 14, 20, 23 }, 2, -1);
		weapondropdataentries[13] = new WeaponDropDataEntry(3, new int[3] { 7, 13, 2 }, 6, -1);
		weapondropdataentries[14] = new WeaponDropDataEntry(40, new int[6] { 2, 5, 8, 11, 14, 16 }, 1, -1);
		weapondropdataentries[15] = new WeaponDropDataEntry(30, new int[4] { 9, 14, 18, 24 }, 3, -1);
		weapondropdataentries[16] = new WeaponDropDataEntry(3, new int[2] { 9, 19 }, 7, -1);
		weapondropdataentries[17] = new WeaponDropDataEntry(50, new int[4] { 12, 17, 20, 24 }, 0, 4);
		weapondropdataentries[18] = new WeaponDropDataEntry(65, new int[5] { 5, 8, 10, 12, 18 }, 0, 2);
		weapondropdataentries[19] = new WeaponDropDataEntry(15, new int[3] { 10, 19, 24 }, 2, -1);
		weapondropdataentries[20] = new WeaponDropDataEntry(10, new int[3] { 17, 23, 24 }, 5, -1);
		weapondropdataentries[21] = new WeaponDropDataEntry(15, new int[3] { 16, 17, 19 }, 4, -1);
		weapondropdataentries[22] = new WeaponDropDataEntry(60, new int[4] { 7, 9, 11, 21 }, 0, 4);
		weapondropdataentries[23] = new WeaponDropDataEntry(5, new int[3] { 4, 14, 24 }, 7, -1);
		weapondropdataentries[24] = new WeaponDropDataEntry(10, new int[5] { 3, 4, 19, 22, 24 }, 3, -1);
		weapondropdataentries[25] = new WeaponDropDataEntry(65, new int[4] { 13, 16, 18, 22 }, 0, 4);
		weapondropdataentries[26] = new WeaponDropDataEntry(25, new int[4] { 4, 9, 13, 21 }, 1, -1);
		weapondropdataentries[27] = new WeaponDropDataEntry(5, new int[4] { 6, 11, 14, 23 }, 5, -1);
		weapondropdataentries[28] = new WeaponDropDataEntry(20, new int[5] { 4, 6, 8, 15, 22 }, 1, -1);
		weapondropdataentries[29] = new WeaponDropDataEntry(3, new int[3] { 7, 10, 15 }, 4, -1);
		weapondropdataentries[30] = new WeaponDropDataEntry(10, new int[4] { 11, 15, 16, 22 }, 2, -1);
		weapondropdataentries[31] = new WeaponDropDataEntry(5, new int[3] { 8, 18, 24 }, 5, -1);
		weapondropdataentries[32] = new WeaponDropDataEntry(25, new int[3] { 19, 23, 24 }, 0, 4);
		weapondropdataentries[33] = new WeaponDropDataEntry(0, new int[0], 0, 0);
		weapondropdataentries[34] = new WeaponDropDataEntry(0, new int[0], 0, 0);
		weapondropdataentries[35] = new WeaponDropDataEntry(0, new int[0], 0, 0);
		weapondropdataentries[36] = new WeaponDropDataEntry(0, new int[0], 0, 0);
		weapondropdataentries[37] = new WeaponDropDataEntry(0, new int[0], 0, 0);
		weapondropdataentries[38] = new WeaponDropDataEntry(0, new int[0], 0, 0);
		weapondropdataentries[39] = new WeaponDropDataEntry(0, new int[0], 0, 0);
		weapondropdataentries[40] = new WeaponDropDataEntry(0, new int[0], 0, 0);
		weapondropdataentries[41] = new WeaponDropDataEntry(0, new int[0], 0, 0);
		weapondropdataentries[42] = new WeaponDropDataEntry(0, new int[0], 0, 0);
		weapondropdataentries[43] = new WeaponDropDataEntry(0, new int[0], 0, 0);
		weapondropdataentries[44] = new WeaponDropDataEntry(40, new int[3] { 6, 8, 9 }, 0, 3);
		weapondropdataentries[45] = new WeaponDropDataEntry(0, new int[0], 0, 0);
		weapondropdataentries[46] = new WeaponDropDataEntry(0, new int[0], 0, 0);
		weapondropdataentries[47] = new WeaponDropDataEntry(0, new int[0], 0, 0);
		weapondropdataentries[48] = new WeaponDropDataEntry(0, new int[0], 0, 0);
		weapondropdataentries[49] = new WeaponDropDataEntry(0, new int[0], 0, 0);
		weaponsbylevel = new WeaponsByLevel[25];
		for (int i = 0; i < weapondropdataentries.Length; i++)
		{
			for (int j = 0; j < weapondropdataentries[i].TownsFoundIn.Length; j++)
			{
				if (weaponsbylevel[weapondropdataentries[i].TownsFoundIn[j]] == null)
				{
					weaponsbylevel[weapondropdataentries[i].TownsFoundIn[j]] = new WeaponsByLevel();
				}
				weaponsbylevel[weapondropdataentries[i].TownsFoundIn[j]].weaponsInThisLevel.Add(i);
			}
		}
	}

	public List<int> GetAllWeaponsThatCanBeFoundInThisSTage(int TwonIndex, int Wave)
	{
		if (weapondropdataentries == null)
		{
			makeweapondropdataentries();
		}
		List<int> list = new List<int>();
		for (int i = 0; i < weaponsbylevel[TwonIndex].weaponsInThisLevel.Count; i++)
		{
			if ((Wave >= weapondropdataentries[weaponsbylevel[TwonIndex].weaponsInThisLevel[i]].StartingWave || weapondropdataentries[weaponsbylevel[TwonIndex].weaponsInThisLevel[i]].StartingWave == -1) && (Wave <= weapondropdataentries[weaponsbylevel[TwonIndex].weaponsInThisLevel[i]].EndingWave_UseSameAsPreviousIfOneWaveOnly || weapondropdataentries[weaponsbylevel[TwonIndex].weaponsInThisLevel[i]].EndingWave_UseSameAsPreviousIfOneWaveOnly == -1))
			{
				list.Add(weaponsbylevel[TwonIndex].weaponsInThisLevel[i]);
			}
		}
		return list;
	}

	public Weapon GetWeaponForThisStage(int TwonIndex, int Wave)
	{
		Weapon result = Weapon.None;
		if (weapondropdataentries == null)
		{
			makeweapondropdataentries();
		}
		int num = 0;
		for (int i = 0; i < weaponsbylevel[TwonIndex].weaponsInThisLevel.Count; i++)
		{
			if ((Wave >= weapondropdataentries[weaponsbylevel[TwonIndex].weaponsInThisLevel[i]].StartingWave || weapondropdataentries[weaponsbylevel[TwonIndex].weaponsInThisLevel[i]].StartingWave == -1) && (Wave <= weapondropdataentries[weaponsbylevel[TwonIndex].weaponsInThisLevel[i]].EndingWave_UseSameAsPreviousIfOneWaveOnly || weapondropdataentries[weaponsbylevel[TwonIndex].weaponsInThisLevel[i]].EndingWave_UseSameAsPreviousIfOneWaveOnly == -1))
			{
				num += weapondropdataentries[weaponsbylevel[TwonIndex].weaponsInThisLevel[i]].DropWeight_RarityPercent;
			}
		}
		int num2 = Game1.Rnd.Next(0, num);
		num = 0;
		int num3 = -1;
		for (int j = 0; j < weaponsbylevel[TwonIndex].weaponsInThisLevel.Count; j++)
		{
			if ((Wave >= weapondropdataentries[weaponsbylevel[TwonIndex].weaponsInThisLevel[j]].StartingWave || weapondropdataentries[weaponsbylevel[TwonIndex].weaponsInThisLevel[j]].StartingWave == -1) && (Wave <= weapondropdataentries[weaponsbylevel[TwonIndex].weaponsInThisLevel[j]].EndingWave_UseSameAsPreviousIfOneWaveOnly || weapondropdataentries[weaponsbylevel[TwonIndex].weaponsInThisLevel[j]].EndingWave_UseSameAsPreviousIfOneWaveOnly == -1) && num3 == -1)
			{
				num += weapondropdataentries[weaponsbylevel[TwonIndex].weaponsInThisLevel[j]].DropWeight_RarityPercent;
				if (num2 <= num)
				{
					num3 = weaponsbylevel[TwonIndex].weaponsInThisLevel[j];
				}
			}
		}
		if (num3 == -1)
		{
			switch (Game1.Rnd.Next(0, 3))
			{
			case 0:
				result = Weapon.IronSword;
				break;
			case 1:
				result = Weapon.Dagger;
				break;
			case 2:
				result = Weapon.ShortBow;
				break;
			}
		}
		else
		{
			result = (Weapon)num3;
		}
		return result;
	}
}
