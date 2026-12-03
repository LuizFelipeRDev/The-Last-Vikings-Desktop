using SEngine;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Boats;
using TinyNiceVikings.TownMenu.BoatYard;

namespace TinyNiceVikings;

internal class BoatDataManager
{
	public PlayerBoatData[] playerboatdata;

	public BoatDataManager()
	{
		playerboatdata = new PlayerBoatData[14];
		for (int i = 0; i < playerboatdata.Length; i++)
		{
			playerboatdata[i] = new PlayerBoatData((BoatType)i);
		}
		playerboatdata[0].SeatsBuilt = 1;
	}

	public PlayerBoatData GetMostRecentlySelectedBoatData()
	{
		bool flag = false;
		for (int i = 0; i < playerboatdata.Length; i++)
		{
			if (playerboatdata[i].IsMostRecentlyUsedBoat)
			{
				return playerboatdata[i];
			}
		}
		if (!flag)
		{
			for (int num = playerboatdata.Length - 1; num > -1; num--)
			{
				if (!flag && playerboatdata[num].SeatsBuilt > 0)
				{
					playerboatdata[num].IsMostRecentlyUsedBoat = true;
					flag = true;
					return playerboatdata[num];
				}
			}
			if (!flag)
			{
				playerboatdata[0].IsMostRecentlyUsedBoat = true;
				return playerboatdata[0];
			}
		}
		return null;
	}

	public void UnlockNewBoat(BoatType boattypetobuy, Player player)
	{
		if (TryToBuySeat.TryToBuyBoatNow(player, boattypetobuy))
		{
			for (int i = 0; i < playerboatdata.Length; i++)
			{
				playerboatdata[i].IsMostRecentlyUsedBoat = false;
			}
			playerboatdata[(int)boattypetobuy].IsMostRecentlyUsedBoat = true;
			playerboatdata[(int)boattypetobuy].SeatsBuilt = 1;
			player.achievements.PlayerBuiltBoat((int)boattypetobuy);
			player.pvp_ticketsystem.SetUploadArmy();
			GpgsMain.PlayerPurchasedNewBoat(boattypetobuy);
		}
	}

	public void SaveThisBoatDataManager(Writer writer)
	{
		writer.WriteInt("h", playerboatdata.Length);
		for (int i = 0; i < playerboatdata.Length; i++)
		{
			playerboatdata[i].SaveThisBoatData(writer);
		}
	}

	public void LoadThisBoatDataManager(Reader reader, int VersionNumber_ForLoad, Player player)
	{
		playerboatdata = new PlayerBoatData[14];
		for (int i = 0; i < playerboatdata.Length; i++)
		{
			playerboatdata[i] = new PlayerBoatData((BoatType)i);
		}
		int _out = 0;
		reader.ReadInt("h", ref _out);
		for (int j = 0; j < _out; j++)
		{
			playerboatdata[j] = new PlayerBoatData((BoatType)j);
			playerboatdata[j].LoadThisBoatData(reader, VersionNumber_ForLoad);
		}
		if (VersionNumber_ForLoad >= 21)
		{
			return;
		}
		for (int k = 0; k < player.trophy_andworldprogress.trophiesandprogress_FullWave.Count; k++)
		{
			for (int l = 0; l < player.trophy_andworldprogress.trophiesandprogress_FullWave[k].relicstatuses.Length; l++)
			{
				if (player.trophy_andworldprogress.trophiesandprogress_FullWave[k].relicstatuses[l].Thisrelicstatus != RELICSTATUS.NOTHELD)
				{
					player.LevelCompleteCheckTargetRewards(k, l);
				}
			}
		}
	}

	public void SaveV20(Writer writer)
	{
		for (int i = 0; i < playerboatdata.Length; i++)
		{
			playerboatdata[i].SaveV20(writer);
		}
	}

	public void LoadV20(Reader reader)
	{
		for (int i = 0; i < playerboatdata.Length; i++)
		{
			playerboatdata[i].LoadV20(reader);
		}
	}
}
