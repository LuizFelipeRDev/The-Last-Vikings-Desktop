using System.Collections.Generic;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.TownMenu.MapViewer.PhoenixBar;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings;

internal class PetInventory
{
	public PetStatus[] petstatuses;

	public List<int> EquipedPets;

	public int PhoenixTokens_Depricated;

	public NumberObfiscatorV1 PhoenixCharge;

	private NumberObfiscatorV1 numbob;

	private int LastSavedPetStatusesLength;

	public PetInventory()
	{
		numbob = new NumberObfiscatorV1(Game1.Rnd);
		EquipedPets = new List<int>();
		petstatuses = new PetStatus[18];
		for (int i = 0; i < petstatuses.Length; i++)
		{
			petstatuses[i] = new PetStatus();
		}
		PhoenixCharge = new NumberObfiscatorV1(Game1.Rnd);
	}

	public bool HasSomething(Player player)
	{
		bool result = false;
		int num = 0;
		for (int i = 0; i < petstatuses.Length; i++)
		{
			if (petstatuses[i].GetUnlcoked())
			{
				num++;
			}
		}
		int MaxPetSize;
		bool flag = IsPetPartyFull(player, out MaxPetSize);
		if (num < MaxPetSize && num > EquipedPets.Count)
		{
			result = true;
		}
		return result;
	}

	public bool IsShopOpen(Player player)
	{
		bool result = false;
		if (player.stats.LandBattlesWon > 2 || player.petinventory.HasPetsUnlocked())
		{
			result = true;
		}
		return result;
	}

	public bool HasPetsUnlocked()
	{
		for (int i = 0; i < petstatuses.Length; i++)
		{
			if (petstatuses[i].GetUnlcoked())
			{
				return true;
			}
		}
		return false;
	}

	public void EquipThisPet(PETTYPE pet, Player player)
	{
		bool flag = false;
		for (int i = 0; i < EquipedPets.Count; i++)
		{
			if (EquipedPets[i] == (int)pet)
			{
				flag = false;
			}
		}
		if (!flag && !IsPetPartyFull(player, out var _))
		{
			EquipedPets.Add((int)pet);
		}
	}

	public bool IsThisPetEquipped(PETTYPE pettype)
	{
		for (int i = 0; i < EquipedPets.Count; i++)
		{
			if (EquipedPets[i] == (int)pettype)
			{
				return true;
			}
		}
		return false;
	}

	public void UnEquipThisPet(PETTYPE pettype)
	{
		for (int num = EquipedPets.Count - 1; num > -1; num--)
		{
			if (EquipedPets[num] == (int)pettype)
			{
				EquipedPets.RemoveAt(num);
			}
		}
	}

	public bool IsPetPartyFull(Player player, out int MaxPetSize)
	{
		MaxPetSize = 3;
		if (player.checkInSystem.GetSubscription())
		{
			MaxPetSize = 5;
		}
		if (EquipedPets.Count < MaxPetSize)
		{
			return false;
		}
		if (player.checkInSystem.GetSubscription() && EquipedPets.Count < MaxPetSize)
		{
			return false;
		}
		return true;
	}

	public void FoundPetTockenInGacha(PETTYPE pettype, int Count)
	{
		petstatuses[(int)pettype].GiveToken(Count);
	}

	public void BoatJustSank(Player player)
	{
		if (PhoenixBarManager.WillPheonixAutoActivate(player, out var _))
		{
		}
		if (RouteSelectionManager.currentlyselectedRoute == Route.WorldBoss)
		{
			return;
		}
		bool VallidationSucceeded = false;
		int num = PhoenixCharge.GetvallidateValue(ref VallidationSucceeded);
		if (VallidationSucceeded)
		{
			if (num < 5)
			{
				PhoenixCharge.SetNewValue(num + 1);
			}
		}
		else
		{
			PhoenixCharge.SetNewValue(0);
		}
	}

	public void AtivatePhoenix()
	{
		PhoenixCharge.SetNewValue(0);
	}

	public void UnlockPet(PETTYPE pettype, bool ForceOK = false)
	{
		if (!(VallidatePets(IsSet: false) || ForceOK))
		{
			return;
		}
		if (!petstatuses[(int)pettype].GetUnlcoked())
		{
			if (ForceOK)
			{
				petstatuses[(int)pettype].SetUnlocked(_IsUnlocked: true);
				if (petstatuses[(int)pettype].GetEXPLevel() == 0)
				{
					petstatuses[(int)pettype].SetEXPLevel(1);
				}
			}
			else
			{
				petstatuses[(int)pettype].TryToUnlockNow();
			}
		}
		VallidatePets(IsSet: true);
	}

	private bool VallidatePets(bool IsSet)
	{
		bool result = false;
		int num = 0;
		for (int i = 0; i < petstatuses.Length; i++)
		{
			if (petstatuses[i].GetUnlcoked())
			{
				num += i;
			}
		}
		if (IsSet)
		{
			result = true;
			numbob.ForceSetNewValue(Game1.Rnd, num);
		}
		else
		{
			bool VallidationSucceeded = false;
			int num2 = numbob.GetvallidateValue(ref VallidationSucceeded);
			if (VallidationSucceeded && num2 == num)
			{
				result = true;
			}
		}
		return result;
	}

	public void EquipPet(PETTYPE pettype)
	{
		bool flag = false;
		for (int i = 0; i < EquipedPets.Count; i++)
		{
			if (EquipedPets[i] == (int)pettype)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			EquipedPets.Add((int)pettype);
		}
	}

	public void SavePets(Writer writer)
	{
		writer.WriteInt("p", PhoenixTokens_Depricated);
		writer.WriteInt("p", EquipedPets.Count);
		for (int i = 0; i < EquipedPets.Count; i++)
		{
			writer.WriteInt("p", EquipedPets[i]);
		}
		writer.WriteInt("p", petstatuses.Length);
		for (int j = 0; j < petstatuses.Length; j++)
		{
			petstatuses[j].SaveThisPet(writer);
		}
	}

	public void LoadPets(Reader reader)
	{
		reader.ReadInt("p", ref PhoenixTokens_Depricated);
		int _out = 0;
		reader.ReadInt("p", ref _out);
		EquipedPets = new List<int>();
		for (int i = 0; i < _out; i++)
		{
			int _out2 = 0;
			reader.ReadInt("p", ref _out2);
			EquipedPets.Add(_out2);
		}
		petstatuses = new PetStatus[18];
		for (int j = 0; j < petstatuses.Length; j++)
		{
			petstatuses[j] = new PetStatus();
		}
		reader.ReadInt("p", ref _out);
		LastSavedPetStatusesLength = _out;
		for (int k = 0; k < _out; k++)
		{
			petstatuses[k].LoadThisPet(reader);
		}
	}

	public void SavePetsV43(Writer writer)
	{
		PhoenixCharge.SaveObfiscator(writer);
	}

	public void LoadOetsV43(Reader reader)
	{
		PhoenixCharge.LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
	}

	public void SavePetsV47(Writer writer)
	{
		numbob.SaveObfiscator(writer);
		for (int i = 0; i < petstatuses.Length; i++)
		{
			petstatuses[i].SaveV47(writer);
		}
	}

	public void LoadOetsV47(Reader reader)
	{
		numbob.LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
		for (int i = 0; i < LastSavedPetStatusesLength; i++)
		{
			petstatuses[i].LoadV47(reader);
		}
	}
}
