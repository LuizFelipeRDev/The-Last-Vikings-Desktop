using SEngine;
using SEngine.Objects;
using TinyNiceVikings.Annalytics;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Economy;
using TinyNiceVikings.LandBattles.LevlledButtons;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.CloudSave;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.TownMenu.LootVault.LootLayout;

namespace TinyNiceVikings;

internal class PlayerInventory
{
	internal static bool PlayerPremiumCurrencyHasBeenCompromised;

	private LootList lootlist;

	public Potions potions;

	public LootList InvisibleLootlist;

	private int hcks;

	private int HackSilver_NoObf;

	private NumberObfiscatorV1 nb;

	public WeaponsInventory weaponsInventory;

	public GCount CurrentGhostBankCaps;

	private NumberObfiscatorV1 hs;

	private int herosouls;

	public PlayerInventory(bool IsOpponent = false)
	{
		InvisibleLootlist = new LootList(UseCon: true);
		potions = new Potions();
		weaponsInventory = new WeaponsInventory();
		lootlist = new LootList(UseCon: true);
		nb = new NumberObfiscatorV1(Game1.Rnd);
		if (!IsOpponent)
		{
			if (!FlagSettings.BlockStartingInventory)
			{
				lootlist.AddLootEntry(LootType.Gold, 2);
				lootlist.AddLootEntry(LootType.Rope, 1);
				lootlist.AddLootEntry(LootType.Nails, 3);
				lootlist.AddLootEntry(LootType.Cloth, 1);
				lootlist.AddLootEntry(LootType.Wood, 3);
			}
			if (FlagSettings.GivePlayerStuffAtStartOfGame)
			{
				lootlist.AddLootEntry(LootType.Gold, 2);
				lootlist.AddLootEntry(LootType.Rope, 1);
				lootlist.AddLootEntry(LootType.Nails, 3);
				lootlist.AddLootEntry(LootType.Cloth, 1);
				lootlist.AddLootEntry(LootType.Wood, 3);
				Gpgs_SoftCurrency.EarnedSoftCurrency(LootType.Gold, 2, PCSource.StartOfGame);
				Gpgs_SoftCurrency.EarnedSoftCurrency(LootType.Rope, 1, PCSource.StartOfGame);
				Gpgs_SoftCurrency.EarnedSoftCurrency(LootType.Nails, 3, PCSource.StartOfGame);
				Gpgs_SoftCurrency.EarnedSoftCurrency(LootType.Cloth, 1, PCSource.StartOfGame);
				Gpgs_SoftCurrency.EarnedSoftCurrency(LootType.Wood, 3, PCSource.StartOfGame);
				weaponsInventory.PreGiveWeaponFromGacha(Game1.Rnd.Next(0, 32));
				weaponsInventory.PreGiveWeaponFromGacha(Game1.Rnd.Next(0, 32));
				weaponsInventory.PreGiveWeaponFromGacha(Game1.Rnd.Next(0, 32));
				weaponsInventory.PreGiveWeaponFromGacha(Game1.Rnd.Next(0, 32));
				weaponsInventory.PreGiveWeaponFromGacha(1);
				weaponsInventory.PreGiveWeaponFromGacha(1);
			}
		}
		CurrentGhostBankCaps = new GCount();
		hs = new NumberObfiscatorV1(Game1.Rnd);
		herosouls = 0;
	}

	public void SpendGoldToLevelUpHero_ChinnyCallMightNotBeUsed(int GoldToSpend)
	{
		lootlist.SubtractLootEntry(LootType.Gold, GoldToSpend);
		Gpgs_SoftCurrency.SpentSoftCurrency(LootType.Gold, GoldToSpend, LocationOfSpend.AscendHero);
	}

	public void NemesisBattleOver(LootType loottype, int NumberOfThings)
	{
		if (NumberOfThings < 0)
		{
			NumberOfThings *= -1;
		}
		NumberOfThings = lootlist.SubtractAsMuchAsPoissible(loottype, NumberOfThings);
		Gpgs_SoftCurrency.SpentSoftCurrency(loottype, NumberOfThings, LocationOfSpend.PVPLoss);
	}

	public bool TryToBuySiegeTowerUpgrade(Player player, LevellButtonType TypeofUpgrade, bool UsedHackSilverToBuy)
	{
		LootList nextSiegeTowerCost = SiegeTowerCosts.GetNextSiegeTowerCost(TypeofUpgrade, player);
		bool flag = false;
		flag = lootlist.SubtractThisLootList(nextSiegeTowerCost);
		if (flag)
		{
			Gpgs_SoftCurrency.SpentSoftCurrency(nextSiegeTowerCost, LevelButtonData.GetLevellButtonTypeToLocationOfSpend(TypeofUpgrade));
		}
		return flag;
	}

	public LootList GetLootListForHowMuchThePlayerCannotAfford(LootList Costlootlist)
	{
		LootList lootList = new LootList(UseCon: false);
		LootList lootList2 = new LootList(UseCon: true);
		lootList.MergeList(Costlootlist);
		for (int i = 0; i < lootList.lootentries.Count; i++)
		{
			int itemCount = lootlist.GetItemCount(lootList.lootentries[i].loottype);
			int num = lootList.lootentries[i].GetPieceCount() - itemCount;
			if (num <= 0)
			{
				num = 0;
			}
			else
			{
				lootList2.AddLootEntry(lootList.lootentries[i].loottype, num);
			}
		}
		return lootList2;
	}

	public bool CanPlayerAffordThs(LootList Costlootlist)
	{
		return LootList.CanThisLootListBeAfforded(Costlootlist, lootlist);
	}

	public int GetItemCount(LootType loottype)
	{
		return lootlist.GetItemCount(loottype);
	}

	public void AddInventoryForOpponentDebugOpponentCreation(LootType loottype, int Count)
	{
		lootlist.AddLootEntry(loottype, Count);
	}

	public void GetBoxesCountForLootLayoutController(ref int TotalBoxes, ref int NumberOfWoodBoxes, ref int NumberOfNailBoxes, ref int NumberOfClothBoxes, ref int NumberOfRopeBoxes)
	{
		for (int i = 0; i < lootlist.lootentries.Count; i++)
		{
			if (lootlist.lootentries[i].loottype == LootType.Wood)
			{
				NumberOfWoodBoxes = LootLayoutCounter.GetBoxCountFromValue(lootlist.lootentries[i].GetPieceCount());
				TotalBoxes += NumberOfWoodBoxes;
			}
			else if (lootlist.lootentries[i].loottype == LootType.Nails)
			{
				NumberOfNailBoxes = LootLayoutCounter.GetBoxCountFromValue(lootlist.lootentries[i].GetPieceCount());
				TotalBoxes += NumberOfNailBoxes;
			}
			else if (lootlist.lootentries[i].loottype == LootType.Cloth)
			{
				NumberOfClothBoxes = LootLayoutCounter.GetBoxCountFromValue(lootlist.lootentries[i].GetPieceCount());
				TotalBoxes += NumberOfClothBoxes;
			}
			else if (lootlist.lootentries[i].loottype == LootType.Rope)
			{
				NumberOfRopeBoxes = LootLayoutCounter.GetBoxCountFromValue(lootlist.lootentries[i].GetPieceCount());
				TotalBoxes += NumberOfRopeBoxes;
			}
		}
	}

	public void Gipc(int NewHSGiven, PCSource pcsource)
	{
		if (pcsource == PCSource.FTBP || pcsource == PCSource.t05_hard || pcsource == PCSource.t10_hard || pcsource == PCSource.t20_hard || pcsource == PCSource.t50_hard || pcsource == PCSource.t60_hard)
		{
			CloudSaveNetworkManager.ForceCloudSave = true;
		}
		HackSilver_NoObf += NewHSGiven;
		SocialRequestManager.BlockSaveWhileGhosting = false;
		hcks += NewHSGiven;
		bool flag = false;
		flag = nb.AddOrRemoveValue(NewHSGiven);
		if (flag)
		{
			Gpgs_Economy.EarnedHackSilverExcludingTutorial(NewHSGiven, pcsource);
			hcks = nb.GetvallidateValue(ref flag);
		}
		else
		{
			Gpgs_Economy.HSFail(NewHSGiven);
			hcks = 0;
		}
	}

	public bool Spc(int MoneySpend, PcLoc loc)
	{
		SocialRequestManager.BlockSaveWhileGhosting = false;
		bool result = false;
		bool VallidationSucceeded = false;
		hcks = nb.GetvallidateValue(ref VallidationSucceeded);
		if (!VallidationSucceeded)
		{
			hcks = 0;
			PlayerPremiumCurrencyHasBeenCompromised = true;
			nb.ForceSetNewValue(Game1.Rnd, 0);
		}
		else if (MoneySpend <= hcks)
		{
			nb.AddOrRemoveValue(-MoneySpend);
			hcks -= MoneySpend;
			HackSilver_NoObf -= MoneySpend;
			result = true;
			Gpgs_Economy.TotalHackSilverSpent_ExcludingTutorial(MoneySpend, loc);
			AnalyticsHelper.LogHacksilverSpend(loc.ToString(), MoneySpend.ToString());
		}
		return result;
	}

	public int Gipc(bool VallidateValue = false)
	{
		if (!VallidateValue)
		{
			return hcks;
		}
		bool VallidationSucceeded = false;
		hcks = nb.GetvallidateValue(ref VallidationSucceeded);
		if (!VallidationSucceeded)
		{
			hcks = 0;
			PlayerPremiumCurrencyHasBeenCompromised = true;
			nb.ForceSetNewValue(Game1.Rnd, 0);
		}
		return hcks;
	}

	public bool TryToPurchaseNextGhostBackUpgrade(LootType loottypetoupgrade, Player player)
	{
		bool result = false;
		GhostBankCosts ghostBankCosts = new GhostBankCosts();
		int NextValue = 0;
		int ghostVaultCost = ghostBankCosts.GetGhostVaultCost(loottypetoupgrade, player, out NextValue);
		if (SpendLoot(loottypetoupgrade, ghostVaultCost, player.pvp_ticketsystem, LocationOfSpend.GhostVault))
		{
			result = true;
			int count = CurrentGhostBankCaps.GetCount(loottypetoupgrade, QuickGet: false);
			int itemCount = InvisibleLootlist.GetItemCount(loottypetoupgrade);
			int num = itemCount - count;
			if (num < 0)
			{
				num = 0;
			}
			CurrentGhostBankCaps.SetNewBaseValue(loottypetoupgrade, NextValue);
			int itemCount2 = lootlist.GetItemCount(loottypetoupgrade);
			if (itemCount2 < NextValue + num)
			{
				InvisibleLootlist.SubtractLootEntry(loottypetoupgrade, itemCount);
				InvisibleLootlist.AddLootEntry(loottypetoupgrade, itemCount2);
			}
			else
			{
				InvisibleLootlist.SubtractLootEntry(loottypetoupgrade, itemCount);
				InvisibleLootlist.AddLootEntry(loottypetoupgrade, NextValue + num);
			}
		}
		return result;
	}

	public void AddLootToOpponent(LootType loottpe, int Count)
	{
		lootlist.AddLootEntry(loottpe, Count);
	}

	public void AddLootFromAlchemist(LootList loot, PCSource pcsource, PVPTicketSystem pvpticketsystem)
	{
		for (int i = 0; i < loot.lootentries.Count; i++)
		{
			GiveLootToPlayer(loot.lootentries[i].loottype, loot.lootentries[i].GetPieceCount(), pvpticketsystem, pcsource);
		}
	}

	public void AddLootFromPremiumGacha(LootType loottpe, int Count, PVPTicketSystem pvpticketsystem, PCSource pcsource, PetInventory petinventory)
	{
		if (loottpe == LootType.Pet)
		{
			petinventory.UnlockPet((PETTYPE)Count, ForceOK: true);
			return;
		}
		GiveLootToPlayer(loottpe, Count, pvpticketsystem, pcsource);
		InvisibleLootlist.AddLootEntry(loottpe, Count);
		LiveStats.PlayerHasEarnedOrUsedResources = true;
	}

	public void AddLootFromMessage(LootType loottpe, int Count, PVPTicketSystem pvpticketsystem, PCSource source)
	{
		GiveLootToPlayer(loottpe, Count, pvpticketsystem, source);
		LiveStats.PlayerHasEarnedOrUsedResources = true;
	}

	public void GiveLootToPlayerFromRaid(LootType loottpe, int Count, PVPTicketSystem pvpticketsystem, PCSource source)
	{
		GiveLootToPlayer(loottpe, Count, pvpticketsystem, source);
	}

	public void GiveLootToPlayer(LootType loottpe, int Count, PVPTicketSystem pvpticketsystem, PCSource source)
	{
		if (loottpe == LootType.heroSoul)
		{
			GiveHeroSouls(Count);
			return;
		}
		lootlist.AddLootEntry(loottpe, Count);
		pvpticketsystem.SetUploadInventory();
		LiveStats.PlayerHasEarnedOrUsedResources = true;
		Gpgs_SoftCurrency.EarnedSoftCurrency(loottpe, Count, source);
	}

	public bool SpendLoot(LootType loottype, int NumberToSpend, PVPTicketSystem pvpticketsystem, LocationOfSpend locationOfSpend)
	{
		bool flag = lootlist.SubtractLootEntry(loottype, NumberToSpend);
		pvpticketsystem.SetUploadInventory();
		if (flag)
		{
			SpendInvisible(loottype, NumberToSpend);
		}
		Gpgs_SoftCurrency.SpentSoftCurrency(loottype, NumberToSpend, locationOfSpend);
		LiveStats.PlayerHasEarnedOrUsedResources = true;
		return flag;
	}

	public bool SpendLoot(LootList cost, PVPTicketSystem pvpticketsystem, LocationOfSpend locationOfSpend)
	{
		bool flag = lootlist.SubtractThisLootList(cost);
		pvpticketsystem.SetUploadInventory();
		if (flag)
		{
			for (int i = 0; i < cost.lootentries.Count; i++)
			{
				SpendInvisible(cost.lootentries[i].loottype, cost.lootentries[i].GetPieceCount());
			}
		}
		Gpgs_SoftCurrency.SpentSoftCurrency(cost, locationOfSpend);
		LiveStats.PlayerHasEarnedOrUsedResources = true;
		return flag;
	}

	private void SpendInvisible(LootType loottype, int NumberToSpend)
	{
		for (int i = 0; i < InvisibleLootlist.lootentries.Count; i++)
		{
			if (InvisibleLootlist.lootentries[i].loottype != loottype)
			{
				continue;
			}
			int pieceCount = InvisibleLootlist.lootentries[i].GetPieceCount();
			pieceCount = MathStuff.MinInt(pieceCount, NumberToSpend);
			if (pieceCount > 0)
			{
				InvisibleLootlist.lootentries[i].AddPieceCount(-pieceCount);
				continue;
			}
			pieceCount = InvisibleLootlist.lootentries[i].GetPieceCount();
			if (pieceCount < 0)
			{
				InvisibleLootlist.lootentries[i].AddPieceCount(-pieceCount);
			}
		}
	}

	public bool SpendGold(int GoldToSpend, PVPTicketSystem pvpticketsystem, LocationOfSpend locationOfSpend)
	{
		bool flag = false;
		if (lootlist.GetItemCount(LootType.Gold) >= GoldToSpend)
		{
			flag = lootlist.SubtractLootEntry(LootType.Gold, GoldToSpend);
			SpendInvisible(LootType.Gold, GoldToSpend);
			Gpgs_SoftCurrency.SpentSoftCurrency(LootType.Gold, GoldToSpend, locationOfSpend);
			if (flag)
			{
				pvpticketsystem.SetUploadInventory();
			}
		}
		LiveStats.PlayerHasEarnedOrUsedResources = true;
		return flag;
	}

	public void GiveHeroSouls(int SoulsToGive)
	{
		bool VallidationSucceeded = true;
		herosouls = hs.GetvallidateValue(ref VallidationSucceeded);
		if (VallidationSucceeded)
		{
			herosouls += SoulsToGive;
			hs.SetNewValue(herosouls);
		}
	}

	public int GetHeroSouls(bool QuickGet)
	{
		if (!QuickGet)
		{
			bool VallidationSucceeded = true;
			herosouls = hs.GetvallidateValue(ref VallidationSucceeded);
			if (VallidationSucceeded)
			{
				hs.ForceSetNewValue(Game1.Rnd, 0);
				herosouls = 0;
			}
		}
		return herosouls;
	}

	public bool SpendHeroSouls(int HeroSoulsToSpend)
	{
		bool result = false;
		bool VallidationSucceeded = true;
		int num = hs.GetvallidateValue(ref VallidationSucceeded);
		if (VallidationSucceeded)
		{
			herosouls = num;
			if (HeroSoulsToSpend <= num)
			{
				hs.SetNewValue(num - HeroSoulsToSpend);
				result = true;
				herosouls -= HeroSoulsToSpend;
			}
		}
		else
		{
			hs.ForceSetNewValue(Game1.Rnd, 0);
			herosouls = 0;
		}
		return result;
	}

	public void SavePlayerInventory(Writer writer)
	{
		potions.SaveThesePotions(writer);
		weaponsInventory.SaveWeaponsInvetory(writer);
		lootlist.SaveThisLootList(writer);
		writer.WriteInt("k", HackSilver_NoObf);
		writer.WriteInt("k", hcks);
		nb.SaveObfiscator(writer);
	}

	public void LoadPlayerInventory(Reader reader, int VersionNumber_ForLoad)
	{
		potions = new Potions();
		potions.LoadThesePotions(reader);
		weaponsInventory.LoadWeaponsInventory(reader);
		lootlist = new LootList(UseCon: true);
		lootlist.LoadThisLootList(reader);
		reader.ReadInt("k", ref HackSilver_NoObf);
		reader.ReadInt("k", ref hcks);
		nb = new NumberObfiscatorV1(Game1.Rnd);
		if (!nb.LoadObfiscatorValuesFromFile(Game1.Rnd, reader))
		{
			hcks = 0;
			nb.ForceSetNewValue(Game1.Rnd, 0);
			PlayerPremiumCurrencyHasBeenCompromised = true;
		}
	}

	public void SaveV18(Writer writer)
	{
		InvisibleLootlist.SaveThisLootList(writer);
		CurrentGhostBankCaps.SaveGCount(writer);
	}

	public void LoadV18(Reader reader)
	{
		InvisibleLootlist = new LootList(UseCon: true);
		InvisibleLootlist.LoadThisLootList(reader);
		CurrentGhostBankCaps = new GCount();
		CurrentGhostBankCaps.LoadGCount(reader);
	}

	public void Save30(Writer writer)
	{
		writer.WriteInt("g", herosouls);
		hs.SaveObfiscator(writer);
	}

	public void LoadV30(Reader reader)
	{
		reader.ReadInt("g", ref herosouls);
		hs.LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
	}

	public void Save33(Writer writer)
	{
		weaponsInventory.SaveV33(writer);
	}

	public void LoadV33(Reader reader)
	{
		weaponsInventory.LoadV33(reader);
	}
}
