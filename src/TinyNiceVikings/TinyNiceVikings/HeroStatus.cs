using System;
using SEngine;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings;

internal class HeroStatus
{
	public int XP;

	private int AsscensionLevel_private;

	public int SubAssencion_XPLevel;

	public byte StarsCollected;

	private HeroCollectedState herocollectedstatus;

	public bool IsNew;

	private DateTime TimerHeroWillComeBackToLife;

	private int EvolutionLevel_private;

	public HeroStatus()
	{
		SubAssencion_XPLevel = 0;
		IsNew = false;
		herocollectedstatus = HeroCollectedState.NeverBeenFound;
		AsscensionLevel_private = 0;
		EvolutionLevel_private = 0;
	}

	public bool CheckIsreadyToLevelUp(int ThisHeroIndex)
	{
		bool result = false;
		if (HeroXPData.HeroIsAtAssencionCap(SubAssencion_XPLevel, GetAsscensionLevel(), out var IsBelowTopAscension) && IsBelowTopAscension)
		{
			result = true;
		}
		return result;
	}

	public bool AddXP_CalledDuringLandBattleOnly(int NewXP)
	{
		bool CurrentlyAtTopeLevel;
		int xPTarget_ForNextLevel = HeroXPData.GetXPTarget_ForNextLevel(SubAssencion_XPLevel, GetAsscensionLevel(), out CurrentlyAtTopeLevel);
		if (xPTarget_ForNextLevel > XP + NewXP)
		{
			XP += NewXP;
			NewXP = 0;
		}
		else if (!CurrentlyAtTopeLevel)
		{
			int num = xPTarget_ForNextLevel - XP;
			NewXP -= num;
			XP = 0;
			SubAssencion_XPLevel++;
		}
		else
		{
			NewXP = 0;
		}
		return CurrentlyAtTopeLevel;
	}

	public bool LevelUpThisHero(int ThisHeroIndex, Player player, bool Force = false)
	{
		bool result = false;
		if (GetAsscensionLevel() < HeroData.MaximumHeroLevel_StartsAtZero)
		{
			if (CheckIsreadyToLevelUp(ThisHeroIndex) || Force)
			{
				result = true;
				SetAssencionLevel(GetAsscensionLevel() + 1, player);
				player.achievements.HasAsscendedUpAHero(GetAsscensionLevel());
				XP = 0;
				SubAssencion_XPLevel = 0;
			}
		}
		else
		{
			player.stats.CheatIndex = CheatType.OverLevelledHero;
		}
		return result;
	}

	public HeroCollectedState Getherocollectedstatus()
	{
		return herocollectedstatus;
	}

	public void Setherocollectedstatus(HeroCollectedState newherocollectedstatus, Player player, bool IsIniakize = false)
	{
		if (IsIniakize)
		{
			herocollectedstatus = newherocollectedstatus;
		}
		else if (player.herostatusinfo.DoVD(ForceOK: false))
		{
			herocollectedstatus = newherocollectedstatus;
			player.herostatusinfo.DoVD(ForceOK: true);
		}
		else
		{
			player.herostatusinfo.DoVD(ForceOK: true);
			herocollectedstatus = newherocollectedstatus;
			player.herostatusinfo.DoVD(ForceOK: true);
		}
	}

	public int GetAsscensionLevel()
	{
		return AsscensionLevel_private;
	}

	public void SetAssencionLevel(int NewValue, Player player)
	{
		if (player.herostatusinfo.DoVD(ForceOK: false))
		{
			AsscensionLevel_private = NewValue;
			player.herostatusinfo.DoVD(ForceOK: true);
		}
		else
		{
			player.herostatusinfo.DoVD(ForceOK: true);
			AsscensionLevel_private = NewValue;
			player.herostatusinfo.DoVD(ForceOK: true);
		}
	}

	public int GetEvolutionLevel()
	{
		return EvolutionLevel_private;
	}

	public void SetEvolutionLevel(int NewValue, Player player)
	{
		if (player.herostatusinfo.DoVD(ForceOK: false))
		{
			EvolutionLevel_private = NewValue;
			player.herostatusinfo.DoVD(ForceOK: true);
		}
		else
		{
			player.herostatusinfo.DoVD(ForceOK: true);
			EvolutionLevel_private = NewValue;
			player.herostatusinfo.DoVD(ForceOK: true);
		}
	}

	public void LoseHeroToOdin(int HeroID)
	{
		if (herocollectedstatus != HeroCollectedState.FoundAndDead)
		{
			bool WasServerTime = false;
			TimerHeroWillComeBackToLife = Game1.timemanager.GetDateTimeNow(out WasServerTime);
			TimerHeroWillComeBackToLife = TimerHeroWillComeBackToLife.AddHours(Hero_ReturnFromOdinTimes.getNumberOfHoursBeforeReturn(HeroID, GetAsscensionLevel()));
			herocollectedstatus = HeroCollectedState.FoundAndDead;
		}
	}

	public void SaveHeroStatus(Writer writer)
	{
		writer.WriteInt("f", XP);
		writer.WriteInt("f", AsscensionLevel_private);
		writer.WriteByte("f", StarsCollected);
		writer.WriteByte("f", (byte)herocollectedstatus);
		writer.WriteBool("f", IsNew);
		writer.WriteLong("f", TimerHeroWillComeBackToLife.Ticks);
		writer.WriteInt("f", SubAssencion_XPLevel);
	}

	public void LoadHeroStatus(Reader reader)
	{
		reader.ReadInt("f", ref XP);
		reader.ReadInt("f", ref AsscensionLevel_private);
		reader.ReadByte("f", ref StarsCollected);
		byte _out = 0;
		reader.ReadByte("f", ref _out);
		herocollectedstatus = (HeroCollectedState)_out;
		reader.ReadBool("f", ref IsNew);
		long _out2 = 0L;
		reader.ReadLong("f", ref _out2);
		TimerHeroWillComeBackToLife = new DateTime(_out2);
		reader.ReadInt("f", ref SubAssencion_XPLevel);
	}

	public void SaveV32(Writer writer)
	{
		writer.WriteInt("f", EvolutionLevel_private);
	}

	public void LoadV32(Reader reader)
	{
		reader.ReadInt("f", ref EvolutionLevel_private);
	}
}
