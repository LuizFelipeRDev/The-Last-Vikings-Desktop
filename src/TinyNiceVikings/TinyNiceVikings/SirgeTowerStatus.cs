using SEngine;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Economy;
using TinyNiceVikings.LandBattles.LevlledButtons;

namespace TinyNiceVikings;

internal class SirgeTowerStatus
{
	private int TroopCapacityUpgradePurchased;

	private int HeroQuartersUpgradePurchased;

	private int TrainingRoomUpgradePurchased;

	private int AttackStratgists_BarSpeedUpgradePurchased;

	private int Cheque;

	private SiegeTowerCosts siegetowercosts;

	public int TroopCapacity_SubUpgradesPurchased;

	public int HeroQuarters_SubUpgradesPurchased;

	public int TrainingRoom_SubUpgradesPurchased;

	public int AttackStratgists_SubUpgradesPurchased;

	internal static int TroopStatsUpgrade = 2;

	public SirgeTowerStatus()
	{
		siegetowercosts = new SiegeTowerCosts();
	}

	public int GetTroopCapacityUpgradePurchased()
	{
		return TroopCapacityUpgradePurchased;
	}

	public int GetHeroQuartersUpgradePurchased()
	{
		return HeroQuartersUpgradePurchased;
	}

	public int getTrainingRoomUpgradePurchased()
	{
		return TrainingRoomUpgradePurchased;
	}

	public int GetAttackStratgists_BarSpeedUpgradePurchased()
	{
		return AttackStratgists_BarSpeedUpgradePurchased;
	}

	public void DoTraining(Player player)
	{
		int maxUpgradesOfThisType = SiegeTowerCosts.GetMaxUpgradesOfThisType(LevellButtonType.SiegeTower_TrainTroops);
		if (TrainingRoomUpgradePurchased < maxUpgradesOfThisType)
		{
			int numberOfLevelsForThisPurchase = SiegeTowerCosts.GetNumberOfLevelsForThisPurchase(LevellButtonType.SiegeTower_TrainTroops, player);
			if (TrainingRoom_SubUpgradesPurchased < numberOfLevelsForThisPurchase)
			{
				TrainingRoom_SubUpgradesPurchased++;
			}
			if (TrainingRoom_SubUpgradesPurchased >= numberOfLevelsForThisPurchase)
			{
				TrainingRoom_SubUpgradesPurchased = 0;
				if (AddTrainingRoomUpgradePurchased())
				{
					switch ((TrainingRoomUpgradePurchased - 1) % 3)
					{
					case 0:
						if (FlagSettings.UseNewRoundingForAttackUnits)
						{
							player.playerarmy.BasicUnitStrength.AttackDmg += TroopStatsUpgrade;
						}
						else
						{
							player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Y += 0.5f;
						}
						break;
					case 1:
						if (FlagSettings.UseNewRoundingForAttackUnits)
						{
							player.playerarmy.BasicUnitStrength.Evade += TroopStatsUpgrade;
						}
						else
						{
							player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Z += 0.5f;
						}
						break;
					case 2:
						if (FlagSettings.UseNewRoundingForAttackUnits)
						{
							player.playerarmy.BasicUnitStrength.Critical += TroopStatsUpgrade;
						}
						else
						{
							player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.X += 0.5f;
						}
						break;
					}
				}
			}
		}
		player.SaveThisPlayer();
	}

	public void GiveHero(Player player)
	{
		int maxUpgradesOfThisType = SiegeTowerCosts.GetMaxUpgradesOfThisType(LevellButtonType.SiegeTower_MoreHeroes);
		if (HeroQuartersUpgradePurchased < maxUpgradesOfThisType)
		{
			int numberOfLevelsForThisPurchase = SiegeTowerCosts.GetNumberOfLevelsForThisPurchase(LevellButtonType.SiegeTower_MoreHeroes, player);
			if (HeroQuarters_SubUpgradesPurchased < numberOfLevelsForThisPurchase)
			{
				HeroQuarters_SubUpgradesPurchased++;
			}
			if (HeroQuarters_SubUpgradesPurchased >= numberOfLevelsForThisPurchase)
			{
				HeroQuarters_SubUpgradesPurchased = 0;
				AddHeroQuartersUpgradePurchased();
			}
		}
		player.SaveThisPlayer();
	}

	public void GiveRecruitTroopCapacityUpgrade(Player player)
	{
		int maxUpgradesOfThisType = SiegeTowerCosts.GetMaxUpgradesOfThisType(LevellButtonType.SiegeTower_MoreRecruits);
		if (TroopCapacityUpgradePurchased < maxUpgradesOfThisType)
		{
			int numberOfLevelsForThisPurchase = SiegeTowerCosts.GetNumberOfLevelsForThisPurchase(LevellButtonType.SiegeTower_MoreRecruits, player);
			if (TroopCapacity_SubUpgradesPurchased < numberOfLevelsForThisPurchase)
			{
				TroopCapacity_SubUpgradesPurchased++;
			}
			if (TroopCapacity_SubUpgradesPurchased >= numberOfLevelsForThisPurchase)
			{
				TroopCapacity_SubUpgradesPurchased = 0;
				AddTroopCapacityUpgradePurchased();
			}
		}
		player.SaveThisPlayer();
	}

	public void GiveStartesictUpgrade(Player player)
	{
		int maxUpgradesOfThisType = SiegeTowerCosts.GetMaxUpgradesOfThisType(LevellButtonType.SiegeTower_MoreBarSpeed);
		if (AttackStratgists_BarSpeedUpgradePurchased < maxUpgradesOfThisType)
		{
			int numberOfLevelsForThisPurchase = SiegeTowerCosts.GetNumberOfLevelsForThisPurchase(LevellButtonType.SiegeTower_MoreBarSpeed, player);
			if (AttackStratgists_SubUpgradesPurchased < numberOfLevelsForThisPurchase)
			{
				AttackStratgists_SubUpgradesPurchased++;
			}
			if (AttackStratgists_SubUpgradesPurchased >= numberOfLevelsForThisPurchase)
			{
				AttackStratgists_SubUpgradesPurchased = 0;
				AddAttackStratgists_BarSpeedUpgradePurchased();
			}
		}
		player.SaveThisPlayer();
	}

	public bool AddTroopCapacityUpgradePurchased()
	{
		if (CheckUG())
		{
			if (TroopCapacityUpgradePurchased == 0)
			{
				Gpgs_SiegeTower.eventSiegetowerHasPurchasedATroopCapacityUpgrade();
			}
			TroopCapacityUpgradePurchased++;
			Gpgs_SiegeTower.eventSiegetowerTroopCapacityUpgradesPurchased();
			SetCheck();
			return true;
		}
		reset();
		return false;
	}

	public bool AddHeroQuartersUpgradePurchased()
	{
		if (CheckUG())
		{
			if (HeroQuartersUpgradePurchased == 0)
			{
				Gpgs_SiegeTower.eventSiegetowerHasPurchasedAHeroCapacityUpgrade();
			}
			HeroQuartersUpgradePurchased++;
			Gpgs_SiegeTower.eventSiegetowerHeroCapacityUpgradesPurchased();
			SetCheck();
			return true;
		}
		reset();
		return false;
	}

	public bool AddTrainingRoomUpgradePurchased()
	{
		if (CheckUG())
		{
			if (TrainingRoomUpgradePurchased == 0)
			{
				Gpgs_SiegeTower.eventSiegetowerHasPurchasedOneTrainingUpgrade();
			}
			TrainingRoomUpgradePurchased++;
			Gpgs_SiegeTower.eventSiegetowerTrainingUpgradesPurchased();
			SetCheck();
			return true;
		}
		reset();
		return false;
	}

	public bool AddAttackStratgists_BarSpeedUpgradePurchased()
	{
		if (CheckUG())
		{
			if (AttackStratgists_BarSpeedUpgradePurchased == 0)
			{
				Gpgs_SiegeTower.eventSiegetowerHasPurchasedABarspeedUpgrade();
			}
			AttackStratgists_BarSpeedUpgradePurchased++;
			Gpgs_SiegeTower.eventSiegetowerBarspeedUpgradesPurchased();
			SetCheck();
			return true;
		}
		reset();
		return false;
	}

	private void reset()
	{
		TroopCapacityUpgradePurchased = 0;
		HeroQuartersUpgradePurchased = 0;
		TrainingRoomUpgradePurchased = 0;
		AttackStratgists_BarSpeedUpgradePurchased = 0;
		SetCheck();
	}

	private bool CheckUG()
	{
		if (TroopCapacityUpgradePurchased + HeroQuartersUpgradePurchased + TrainingRoomUpgradePurchased + AttackStratgists_BarSpeedUpgradePurchased + AttackStratgists_BarSpeedUpgradePurchased + HeroQuartersUpgradePurchased == Cheque)
		{
			return true;
		}
		return false;
	}

	private void SetCheck()
	{
		Cheque = TroopCapacityUpgradePurchased + HeroQuartersUpgradePurchased + TrainingRoomUpgradePurchased + AttackStratgists_BarSpeedUpgradePurchased + AttackStratgists_BarSpeedUpgradePurchased + HeroQuartersUpgradePurchased;
	}

	public int GetNumberOfTroopsThatCanBeDeployed()
	{
		return siegetowercosts.getBaseTroops() * -1 + TroopCapacityUpgradePurchased;
	}

	public int GetNumberOfHeroesThatCanBeDeployed()
	{
		return siegetowercosts.getBaseHeroes() * -1 + GetHeroQuartersUpgradePurchased();
	}

	public void SaveSiegeTowerStatus(Writer writer)
	{
		writer.WriteInt("o", TroopCapacityUpgradePurchased);
		writer.WriteInt("o", HeroQuartersUpgradePurchased);
		writer.WriteInt("o", TrainingRoomUpgradePurchased);
		writer.WriteInt("o", AttackStratgists_BarSpeedUpgradePurchased);
		writer.WriteInt("o", Cheque);
	}

	public void LoadSiegeTowerStatus(Reader reader)
	{
		reader.ReadInt("o", ref TroopCapacityUpgradePurchased);
		reader.ReadInt("o", ref HeroQuartersUpgradePurchased);
		reader.ReadInt("o", ref TrainingRoomUpgradePurchased);
		reader.ReadInt("o", ref AttackStratgists_BarSpeedUpgradePurchased);
		reader.ReadInt("o", ref Cheque);
	}

	public void SaveV15(Writer writer)
	{
		writer.WriteInt("o", TroopCapacity_SubUpgradesPurchased);
		writer.WriteInt("o", HeroQuarters_SubUpgradesPurchased);
		writer.WriteInt("o", TrainingRoom_SubUpgradesPurchased);
		writer.WriteInt("o", AttackStratgists_SubUpgradesPurchased);
	}

	public void LoadV15(Reader reader)
	{
		reader.ReadInt("o", ref TroopCapacity_SubUpgradesPurchased);
		reader.ReadInt("o", ref HeroQuarters_SubUpgradesPurchased);
		reader.ReadInt("o", ref TrainingRoom_SubUpgradesPurchased);
		reader.ReadInt("o", ref AttackStratgists_SubUpgradesPurchased);
	}
}
