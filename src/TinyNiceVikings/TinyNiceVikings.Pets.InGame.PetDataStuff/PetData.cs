using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Pets.InGame.PetDataStuff;

internal class PetData
{
	internal static PetPowerPack GetPetPower(PETTYPE pettype, int Level, Player player)
	{
		float num = 1f;
		if (pettype == PETTYPE.Ev_HuginMinion || pettype == PETTYPE.MuninMinion)
		{
			int num2 = 0;
			for (int i = 0; i < player.petinventory.EquipedPets.Count; i++)
			{
				if (player.petinventory.EquipedPets[i] == 11 || player.petinventory.EquipedPets[i] == 10)
				{
					num2++;
				}
			}
			if (num2 == 2)
			{
				num = 2f;
			}
		}
		PetPowerPack petPowerPack = new PetPowerPack();
		switch (pettype)
		{
		case PETTYPE.Saviour:
			petPowerPack.AmmoCapcity = 4;
			petPowerPack.ReleoadTime = 0.5f;
			petPowerPack.RateOfFire = 0.2f;
			SetUpPowerPack(petPowerPack, 1, 4, 4, 0.5f, 0.5f, 0.2f, 0.2f, 99.99f, 99.99f);
			break;
		case PETTYPE.ResidentEye:
			SetUpPowerPack(petPowerPack, Level, 1, 3, 5f, 3f, 1.5f, 1f, 1f, 3f);
			break;
		case PETTYPE.Wolf:
			SetUpPowerPack(petPowerPack, Level, 3, 5, 3f, 2f, 0.8f, 0.3f, 2f, 4f);
			break;
		case PETTYPE.BlueDragon:
			SetUpPowerPack(petPowerPack, Level, 1, 1, 6f, 4f, 1f, 1f, 2f, 6f);
			break;
		case PETTYPE.FairyElf:
			SetUpPowerPack(petPowerPack, Level, 4, 8, 15f, 5f, 0.8f, 0.3f, 1f, 2.5f);
			break;
		case PETTYPE.Umbra:
			SetUpPowerPack(petPowerPack, Level, 1, 4, 6f, 4f, 1.5f, 1.2f, 2f, 4.5f);
			break;
		case PETTYPE.FlameSpirit:
			SetUpPowerPack(petPowerPack, Level, 1, 5, 5f, 3f, 2f, 1f, 1f, 3.5f);
			break;
		case PETTYPE.Ev_FlyingFox:
			SetUpPowerPack(petPowerPack, Level, 1, 5, 20f, 15f, 1.5f, 0.4f, 0.5f, 8.5f);
			break;
		case PETTYPE.Bat:
			SetUpPowerPack(petPowerPack, Level, 1, 4, 4f, 2.5f, 1.4f, 0.7f, 1f, 3f);
			break;
		case PETTYPE.Ev_Gullinkambi:
			SetUpPowerPack(petPowerPack, Level, 1, 1, 25f, 15.5f, 1f, 1f, 4f, 35f);
			break;
		case PETTYPE.Minotaur:
			SetUpPowerPack(petPowerPack, Level, 2, 4, 5f, 3f, 2.5f, 1.7f, 2f, 8f);
			break;
		case PETTYPE.MuninMinion:
			SetUpPowerPack(petPowerPack, Level, 2, 5, 15f, 8f, 0.8f, 0.25f, 1f * num, 6f * num);
			break;
		case PETTYPE.Ev_HuginMinion:
			SetUpPowerPack(petPowerPack, Level, 2, 5, 15f, 8f, 0.8f, 0.25f, 1f * num, 6f * num);
			break;
		case PETTYPE.BabyOwl:
			SetUpPowerPack(petPowerPack, Level, 2, 6, 10f, 7f, 2.4f, 1.2f, 2.5f, 15f);
			break;
		case PETTYPE.BabyEnt:
			SetUpPowerPack(petPowerPack, Level, 1, 4, 8f, 7f, 1.1f, 0.7f, 1.5f, 3.5f);
			break;
		case PETTYPE.Ev_Jellyfish:
			SetUpPowerPack(petPowerPack, Level, 3, 5, 9f, 6.5f, 1.5f, 1f, 1f, 9f);
			break;
		case PETTYPE.EV_Chicken:
			SetUpPowerPack(petPowerPack, Level, 2, 5, 6f, 5f, 0.8f, 0.6f, 1f, 4f);
			break;
		case PETTYPE.EV_HeartBeater:
			SetUpPowerPack(petPowerPack, Level, 2, 5, 5f, 4f, 0.9f, 0.5f, 1f, 3.5f);
			break;
		case PETTYPE.EV_Dog:
			SetUpPowerPack(petPowerPack, Level, 2, 5, 5f, 2f, 0.7f, 0.2f, 1f, 3f);
			break;
		}
		return petPowerPack;
	}

	private static void SetUpPowerPack(PetPowerPack powerpack, int PetLevel, int AmmoCapacityMin, int AmmoCapacityMax, float ReloadTimeAtStart, float ReloadTimeAtEnd, float RateOfFireAtStart, float RateOfDireATEnd, float DamageMin, float DamageMax)
	{
		powerpack.AmmoCapcity = (int)Math.Round(GetValueFromLevel(AmmoCapacityMin, AmmoCapacityMax, PetLevel));
		powerpack.ReleoadTime = GetValueFromLevel(ReloadTimeAtStart, ReloadTimeAtEnd, PetLevel);
		powerpack.RateOfFire = GetValueFromLevel(RateOfFireAtStart, RateOfDireATEnd, PetLevel);
		powerpack.Damage = GetValueFromLevel(DamageMin, DamageMax, PetLevel);
	}

	private static float GetValueFromLevel(float Min, float Max, int Level)
	{
		float num = Max - Min;
		num *= (float)Level / (float)PetStatus.MaxPetLevel;
		return num + Min;
	}

	internal static Rectangle GetPetTokenRectangle(PETTYPE pettype)
	{
		Rectangle result = Game1.WHitePixelRect;
		switch (pettype)
		{
		case PETTYPE.Saviour:
			result = new Rectangle(809, 0, 53, 36);
			break;
		case PETTYPE.Wolf:
			result = new Rectangle(144, 741, 28, 26);
			break;
		case PETTYPE.ResidentEye:
			result = new Rectangle(740, 311, 28, 26);
			break;
		case PETTYPE.BlueDragon:
			result = new Rectangle(851, 257, 28, 26);
			break;
		case PETTYPE.FairyElf:
			result = new Rectangle(938, 257, 28, 26);
			break;
		case PETTYPE.Umbra:
			result = new Rectangle(880, 257, 28, 26);
			break;
		case PETTYPE.FlameSpirit:
			result = new Rectangle(735, 257, 28, 26);
			break;
		case PETTYPE.Ev_FlyingFox:
			result = new Rectangle(909, 257, 28, 26);
			break;
		case PETTYPE.Bat:
			result = new Rectangle(769, 284, 28, 26);
			break;
		case PETTYPE.Ev_Gullinkambi:
			result = new Rectangle(996, 257, 28, 26);
			break;
		case PETTYPE.Minotaur:
			result = new Rectangle(764, 257, 28, 26);
			break;
		case PETTYPE.MuninMinion:
			result = new Rectangle(793, 257, 28, 26);
			break;
		case PETTYPE.Ev_HuginMinion:
			result = new Rectangle(822, 257, 28, 26);
			break;
		case PETTYPE.BabyOwl:
			result = new Rectangle(740, 284, 28, 26);
			break;
		case PETTYPE.BabyEnt:
			result = new Rectangle(769, 311, 28, 26);
			break;
		case PETTYPE.Ev_Jellyfish:
			result = new Rectangle(967, 257, 28, 26);
			break;
		case PETTYPE.EV_Chicken:
			result = new Rectangle(783, 338, 28, 26);
			break;
		case PETTYPE.EV_HeartBeater:
			result = new Rectangle(140, 991, 28, 26);
			break;
		case PETTYPE.EV_Dog:
			result = new Rectangle(147, 505, 28, 26);
			break;
		}
		return result;
	}

	internal static void TrimThisList(ref List<PETTYPE> PetsList, Player player)
	{
		for (int num = PetsList.Count - 1; num > -1; num--)
		{
			bool flag = false;
			if (player.petinventory.petstatuses[(int)PetsList[num]].IsAtMaxLevel())
			{
				flag = true;
				PetsList.RemoveAt(num);
			}
			if (!flag && (!IsThisPetAPremiumPet(PetsList[num]) || !player.petinventory.petstatuses[(int)PetsList[num]].GetUnlcoked()))
			{
				if (IsThisPetAPremiumPet(PetsList[num]) && player.petinventory.petstatuses[(int)PetsList[num]].GetUnlcoked())
				{
					flag = true;
					PetsList.RemoveAt(num);
				}
				else if (IsThisPetAnEvent_OrPremiumPet(PetsList[num]) && !player.checkInSystem.GetSubscription())
				{
					flag = true;
					PetsList.RemoveAt(num);
				}
			}
		}
	}

	internal static Rectangle GetPetAnimation(PETTYPE pettype, ref int Farmes, ref float FrameRate, ref Texture2D texture, ref Weapon weapon)
	{
		Rectangle result = Game1.WHitePixelRect;
		switch (pettype)
		{
		case PETTYPE.Saviour:
			result = new Rectangle(809, 0, 53, 36);
			texture = AssetContainer.PeopleSheet;
			Farmes = 4;
			FrameRate = 0.12f;
			weapon = Weapon.PET_Fireball;
			break;
		case PETTYPE.Wolf:
			result = new Rectangle(749, 885, 19, 27);
			texture = AssetContainer.PeopleSheet;
			Farmes = 4;
			FrameRate = 0.12f;
			weapon = Weapon.PET_Feather;
			break;
		case PETTYPE.ResidentEye:
			result = new Rectangle(473, 992, 10, 14);
			texture = AssetContainer.PeopleSheet;
			Farmes = 4;
			FrameRate = 0.12f;
			weapon = Weapon.PET_ResidentEyeAttack;
			break;
		case PETTYPE.BlueDragon:
			result = new Rectangle(561, 28, 21, 13);
			texture = AssetContainer.PeopleSheet;
			Farmes = 8;
			FrameRate = 0.1f;
			weapon = Weapon.PET_Fireball;
			break;
		case PETTYPE.FairyElf:
			result = new Rectangle(847, 826, 19, 19);
			texture = AssetContainer.PeopleSheet;
			Farmes = 2;
			FrameRate = 0.1f;
			weapon = Weapon.PET_FairyDust;
			break;
		case PETTYPE.Umbra:
			result = new Rectangle(175, 807, 17, 16);
			texture = AssetContainer.PeopleSheet;
			Farmes = 4;
			FrameRate = 0.1f;
			weapon = Weapon.PET_UmbraAttack;
			break;
		case PETTYPE.FlameSpirit:
			result = new Rectangle(831, 696, 9, 19);
			texture = AssetContainer.PeopleSheet;
			Farmes = 4;
			FrameRate = 0.12f;
			weapon = Weapon.PET_GreenFireball;
			break;
		case PETTYPE.Ev_FlyingFox:
			result = new Rectangle(2, 369, 20, 23);
			texture = AssetContainer.PeopleSheet;
			Farmes = 4;
			FrameRate = 0.12f;
			weapon = Weapon.PET_Fireball;
			break;
		case PETTYPE.Bat:
			result = new Rectangle(647, 931, 15, 12);
			texture = AssetContainer.PeopleSheet;
			Farmes = 4;
			FrameRate = 0.1f;
			weapon = Weapon.PET_PurpleBatAttack;
			break;
		case PETTYPE.Ev_Gullinkambi:
			result = new Rectangle(0, 476, 13, 15);
			texture = AssetContainer.PeopleSheet;
			Farmes = 4;
			FrameRate = 0.1f;
			weapon = Weapon.PET_FireDust;
			break;
		case PETTYPE.Minotaur:
			result = new Rectangle(886, 745, 17, 10);
			texture = AssetContainer.PeopleSheet;
			Farmes = 4;
			FrameRate = 0.1f;
			weapon = Weapon.PET_Fireball;
			break;
		case PETTYPE.MuninMinion:
			result = new Rectangle(114, 753, 21, 22);
			texture = AssetContainer.PeopleSheet;
			Farmes = 4;
			FrameRate = 0.1f;
			weapon = Weapon.PET_PurpleBatAttack;
			break;
		case PETTYPE.Ev_HuginMinion:
			result = new Rectangle(83, 609, 21, 22);
			texture = AssetContainer.PeopleSheet;
			Farmes = 4;
			FrameRate = 0.1f;
			weapon = Weapon.PET_PurpleBatAttack;
			break;
		case PETTYPE.BabyOwl:
			result = new Rectangle(1, 465, 13, 10);
			texture = AssetContainer.PeopleSheet;
			Farmes = 5;
			FrameRate = 0.1f;
			weapon = Weapon.PET_Feather;
			break;
		case PETTYPE.BabyEnt:
			result = new Rectangle(39, 449, 7, 14);
			texture = AssetContainer.PeopleSheet;
			Farmes = 4;
			FrameRate = 0.1f;
			weapon = Weapon.LB_TreeBranch;
			break;
		case PETTYPE.Ev_Jellyfish:
			result = new Rectangle(134, 595, 13, 13);
			texture = AssetContainer.PeopleSheet;
			Farmes = 7;
			FrameRate = 0.1f;
			weapon = Weapon.PET_PurpleBatAttack;
			break;
		case PETTYPE.EV_Chicken:
			result = new Rectangle(0, 492, 13, 10);
			texture = AssetContainer.PeopleSheet;
			Farmes = 4;
			FrameRate = 0.1f;
			weapon = Weapon.PET_Feather;
			break;
		case PETTYPE.EV_HeartBeater:
			result = new Rectangle(729, 18, 16, 9);
			texture = AssetContainer.PeopleSheet;
			Farmes = 4;
			FrameRate = 0.1f;
			weapon = Weapon.PET_Heart;
			break;
		case PETTYPE.EV_Dog:
			result = new Rectangle(804, 36, 18, 17);
			texture = AssetContainer.PeopleSheet;
			Farmes = 4;
			FrameRate = 0.1f;
			weapon = Weapon.PET_Feather;
			break;
		}
		return result;
	}

	internal static bool IsThisPetAnEvent_OrPremiumPet(PETTYPE pet)
	{
		bool result = false;
		switch (pet)
		{
		case PETTYPE.Wolf:
			result = true;
			break;
		case PETTYPE.Ev_FlyingFox:
			result = true;
			break;
		case PETTYPE.Ev_Gullinkambi:
			result = true;
			break;
		case PETTYPE.Ev_Jellyfish:
			result = true;
			break;
		case PETTYPE.Ev_HuginMinion:
			result = true;
			break;
		case PETTYPE.EV_Chicken:
			result = true;
			break;
		case PETTYPE.EV_HeartBeater:
			result = true;
			break;
		case PETTYPE.EV_Dog:
			result = true;
			break;
		}
		return result;
	}

	internal static bool IsThisPetAPremiumPet(PETTYPE pettyoe)
	{
		return pettyoe == PETTYPE.Wolf;
	}

	internal static int GetTokns(int PetLevel)
	{
		int num = 0;
		num = ((PetLevel != 0) ? (PetLevel * -20) : (-50));
		return num * -1 / 2;
	}

	internal static List<int> GetDisplayOrderForPets(Player player)
	{
		bool flag = false;
		flag = true;
		List<int> list = new List<int>();
		list.Add(13);
		list.Add(12);
		list.Add(7);
		list.Add(5);
		list.Add(0);
		list.Add(9);
		list.Add(10);
		list.Add(11);
		list.Add(2);
		list.Add(4);
		list.Add(3);
		list.Add(14);
		list.Add(6);
		list.Add(8);
		list.Add(15);
		list.Add(16);
		list.Add(17);
		if (flag)
		{
			list.Add(1);
		}
		return list;
	}

	internal static string GetPetNameToString(PETTYPE pettype)
	{
		string text = Localization.GetText(1298);
		switch (pettype)
		{
		case PETTYPE.ResidentEye:
			text = Localization.GetText(1299);
			break;
		case PETTYPE.Wolf:
			text = Localization.GetText(1300);
			break;
		case PETTYPE.BlueDragon:
			text = Localization.GetText(1301);
			break;
		case PETTYPE.FairyElf:
			text = Localization.GetText(1302);
			break;
		case PETTYPE.Umbra:
			text = Localization.GetText(1303);
			break;
		case PETTYPE.FlameSpirit:
			text = Localization.GetText(1304);
			break;
		case PETTYPE.Ev_FlyingFox:
			text = Localization.GetText(1305);
			break;
		case PETTYPE.Bat:
			text = Localization.GetText(1306);
			break;
		case PETTYPE.Ev_Gullinkambi:
			text = Localization.GetText(1307);
			break;
		case PETTYPE.Minotaur:
			text = Localization.GetText(1308);
			break;
		case PETTYPE.MuninMinion:
			text = Localization.GetText(1309);
			break;
		case PETTYPE.Ev_HuginMinion:
			text = Localization.GetText(1310);
			break;
		case PETTYPE.BabyOwl:
			text = Localization.GetText(1311);
			break;
		case PETTYPE.BabyEnt:
			text = Localization.GetText(1312);
			break;
		case PETTYPE.Ev_Jellyfish:
			text = Localization.GetText(1313);
			break;
		case PETTYPE.EV_Chicken:
			text = Localization.GetText(2745);
			break;
		case PETTYPE.EV_HeartBeater:
			text = Localization.GetText(2746);
			break;
		case PETTYPE.EV_Dog:
			text = Localization.GetText(2747);
			break;
		}
		return text;
	}
}
