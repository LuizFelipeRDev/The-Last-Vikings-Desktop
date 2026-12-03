using System.Collections.Generic;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.Pets.InGame.PetDataStuff;

namespace TinyNiceVikings.Gashapon.PetG;

internal class PetCoinGacha
{
	private static PetGachaData[] petdata;

	public List<PetGachaData> Getallpetsthatcanbefoundhere(int Town, int Wave, bool TrimList = false, Player player = null)
	{
		List<PetGachaData> list = new List<PetGachaData>();
		List<PETTYPE> PetsList = new List<PETTYPE>();
		if (petdata == null)
		{
			SetPetData();
		}
		for (int i = 0; i < petdata.Length; i++)
		{
			if (petdata[i].StartingStage >= Town && (petdata[i].EndingStageStage <= Town || petdata[i].EndingStageStage == -1) && Wave >= petdata[i].StartingWave && (Wave <= petdata[i].EndingWave || petdata[i].EndingWave == -1))
			{
				PetsList.Add(petdata[i].pettype);
			}
		}
		if (TrimList)
		{
			PetData.TrimThisList(ref PetsList, player);
		}
		for (int j = 0; j < PetsList.Count; j++)
		{
			list.Add(petdata[(int)PetsList[j]]);
		}
		return list;
	}

	public PETTYPE getpetdroponforthislandbattle(int Town, int Wave, Player player)
	{
		PETTYPE result = PETTYPE.None;
		if (petdata == null)
		{
			SetPetData();
		}
		List<PetGachaData> list = Getallpetsthatcanbefoundhere(Town, Wave, TrimList: true, player);
		if (list.Count != 0)
		{
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				num += list[i].FindingweightAgainstOtherPets;
			}
			int num2 = Game1.Rnd.Next(0, num);
			for (int j = 0; j < list.Count; j++)
			{
				if (num2 > 0)
				{
					num2 -= list[j].FindingweightAgainstOtherPets;
					if (num2 <= 0 && Game1.Rnd.Next(0, 100) < list[j].Rarity)
					{
						result = list[j].pettype;
					}
				}
			}
		}
		return result;
	}

	internal static RarityDropType GetPetRarity(PETTYPE pettype)
	{
		RarityDropType result = RarityDropType.Normal;
		if (petdata == null)
		{
			SetPetData();
		}
		int rarity = petdata[(int)pettype].Rarity;
		if (rarity <= 20)
		{
			result = RarityDropType.UltraRare;
		}
		else if (rarity <= 39)
		{
			result = RarityDropType.VeryRare;
		}
		else if (rarity <= 49)
		{
			result = RarityDropType.Rare;
		}
		return result;
	}

	private static void SetPetData()
	{
		petdata = new PetGachaData[15]
		{
			new PetGachaData(60, 100, PETTYPE.ResidentEye, 20, 20, 1, -1),
			new PetGachaData(50, 100, PETTYPE.Wolf, 3, 3, 0, -1),
			new PetGachaData(40, 100, PETTYPE.BlueDragon, 15, 15, 3, -1),
			new PetGachaData(30, 100, PETTYPE.FairyElf, 13, 13, 5, -1),
			new PetGachaData(20, 100, PETTYPE.Umbra, 18, 18, 4, -1),
			new PetGachaData(40, 100, PETTYPE.FlameSpirit, 7, 7, 1, -1),
			new PetGachaData(20, 100, PETTYPE.Ev_FlyingFox, 17, 17, 0, -1),
			new PetGachaData(35, 100, PETTYPE.Bat, 10, 10, 0, -1),
			new PetGachaData(20, 80, PETTYPE.Ev_Gullinkambi, 24, 24, 0, -1),
			new PetGachaData(20, 80, PETTYPE.Minotaur, 2, 2, 3, -1),
			new PetGachaData(50, 80, PETTYPE.MuninMinion, 22, 22, 2, -1),
			new PetGachaData(50, 50, PETTYPE.Ev_HuginMinion, 22, 22, 2, -1),
			new PetGachaData(40, 80, PETTYPE.BabyOwl, 5, 5, 0, -1),
			new PetGachaData(50, 80, PETTYPE.BabyEnt, 1, 1, 0, -1),
			new PetGachaData(20, 80, PETTYPE.Ev_Jellyfish, 9, 9, 0, -1)
		};
	}
}
