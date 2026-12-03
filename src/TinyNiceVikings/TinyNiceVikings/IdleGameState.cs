using SEngine;
using SEngine.Objects;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Audio;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings;

internal class IdleGameState
{
	private NumberObfiscatorV1 Collecteds;

	private NumberObfiscatorV1 RewardsGotSoFar;

	private CurveContainer curvecontainer;

	public int NextTGT;

	public int NextReward;

	public int CollectedSoFar;

	private int BaseValue = 10;

	public bool HasRewardReady = false;

	public LootType NextLootType;

	private int NextRewardCount;

	private IdleGameEventType currenteventtype;

	public IdleGameState()
	{
		currenteventtype = IdleGameEventType.Xmas16;
		HasRewardReady = false;
		curvecontainer = new CurveContainer();
		Collecteds = new NumberObfiscatorV1(Game1.Rnd);
		RewardsGotSoFar = new NumberObfiscatorV1(Game1.Rnd);
		SetNextReward();
	}

	public void AddTap(Player player)
	{
		Collecteds.AddOrRemoveValue(1);
		bool VallidationSucceeded = false;
		CollectedSoFar = Collecteds.GetvallidateValue(ref VallidationSucceeded);
		if (!VallidationSucceeded)
		{
			Collecteds.ForceSetNewValue(Game1.Rnd, 0);
		}
		if (CollectedSoFar >= NextTGT)
		{
			HasRewardReady = true;
			GetReward(player);
		}
	}

	public bool GetReward(Player player)
	{
		bool result = false;
		bool flag = true;
		HasRewardReady = false;
		bool VallidationSucceeded = false;
		CollectedSoFar = Collecteds.GetvallidateValue(ref VallidationSucceeded);
		if (!VallidationSucceeded)
		{
			flag = false;
			Collecteds.ForceSetNewValue(Game1.Rnd, 0);
		}
		int num = RewardsGotSoFar.GetvallidateValue(ref VallidationSucceeded);
		if (!VallidationSucceeded)
		{
			RewardsGotSoFar.ForceSetNewValue(Game1.Rnd, 0);
			flag = false;
		}
		NextTGT = (int)curvecontainer.GetCost(num, 107, (ulong)BaseValue);
		if (flag && CollectedSoFar >= NextTGT)
		{
			int RewardCount;
			LootType lootDrop = GetLootDrop(num, out RewardCount);
			CollectedSoFar -= NextTGT;
			if (CollectedSoFar < 0)
			{
				CollectedSoFar = 0;
			}
			if (lootDrop == LootType.Wool_HackSilverInIdleGame)
			{
				if (RewardCount < 11)
				{
					player.inventory.Gipc(RewardCount, PCSource.EventReward);
				}
			}
			else
			{
				player.inventory.GiveLootToPlayer(lootDrop, RewardCount, player.pvp_ticketsystem, PCSource.EventReward);
			}
			SoundEffectsManager.PlaySpecificSound(SoundEffectType.Menu_Splash);
			Collecteds.ForceSetNewValue(Game1.Rnd, CollectedSoFar);
			RewardsGotSoFar.AddOrRemoveValue(1);
			result = true;
			SetNextReward();
		}
		return result;
	}

	private void SetNextReward()
	{
		int unvallidatedValue = RewardsGotSoFar.GetUnvallidatedValue();
		NextLootType = GetLootDrop(unvallidatedValue, out NextReward);
	}

	public LootType GetLootDrop(int NumberOfRewardsCollectedEvar, out int RewardCount)
	{
		LootType result = LootType.Gold;
		int num = NumberOfRewardsCollectedEvar % 5;
		int num2 = NumberOfRewardsCollectedEvar % 10 + 1;
		int num3 = 0;
		switch (num)
		{
		case 0:
			num3 = 10 * num2;
			result = LootType.Gold;
			break;
		case 1:
			num3 = 2 * num2;
			result = LootType.Rope;
			break;
		case 2:
			num3 = 2 * num2;
			result = LootType.Wood;
			break;
		case 3:
			num3 = 2 * num2;
			result = LootType.Nails;
			break;
		case 4:
			num3 = 2 * num2;
			result = LootType.Cloth;
			break;
		}
		if (NumberOfRewardsCollectedEvar % 10 == 0)
		{
			result = LootType.Wool_HackSilverInIdleGame;
			num3 = num2 / 2;
			if (num3 < 1)
			{
				num3 = 1;
			}
			if (num3 > 10)
			{
				num3 = 10;
			}
		}
		RewardCount = num3;
		return result;
	}

	public void SaveIdleGameState(Writer writer)
	{
		Collecteds.SaveObfiscator(writer);
		RewardsGotSoFar.SaveObfiscator(writer);
	}

	public void LoadIdleGameState(Reader reader)
	{
		Collecteds.LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
		RewardsGotSoFar.LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
		bool VallidationSucceeded = false;
		CollectedSoFar = Collecteds.GetvallidateValue(ref VallidationSucceeded);
		int buldingsPurcahsedSoFar = RewardsGotSoFar.GetvallidateValue(ref VallidationSucceeded);
		NextTGT = (int)curvecontainer.GetCost(buldingsPurcahsedSoFar, 107, (ulong)BaseValue);
		SetNextReward();
	}

	public void SaveIdleGame58(Writer writer)
	{
		writer.WriteInt("i", (int)currenteventtype);
	}

	public void LoadIdleGameV58(Reader reader)
	{
		int _out = 0;
		reader.ReadInt("i", ref _out);
		currenteventtype = (IdleGameEventType)_out;
		if (GameFlags.IsCNY || GameFlags.IsSongkran || GameFlags.IsEaster)
		{
		}
		if (GameFlags.IsCNYTwo && currenteventtype != IdleGameEventType.CNY18)
		{
			currenteventtype = IdleGameEventType.CNY18;
			Collecteds = new NumberObfiscatorV1(Game1.Rnd);
			RewardsGotSoFar = new NumberObfiscatorV1(Game1.Rnd);
			CollectedSoFar = 0;
			bool VallidationSucceeded = true;
			int buldingsPurcahsedSoFar = RewardsGotSoFar.GetvallidateValue(ref VallidationSucceeded);
			NextTGT = (int)curvecontainer.GetCost(buldingsPurcahsedSoFar, 107, (ulong)BaseValue);
			SetNextReward();
		}
	}
}
