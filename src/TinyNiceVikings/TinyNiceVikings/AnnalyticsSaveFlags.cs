using SEngine;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;
using TinyNiceVikings.WorldLayout;

namespace TinyNiceVikings;

internal class AnnalyticsSaveFlags
{
	public bool[] FTUEFlags;

	private AnalyticFlagWave[] progressflags;

	private Player Ref_Parent;

	public AnnalyticsSaveFlags(Player _Ref_Parent)
	{
		Ref_Parent = _Ref_Parent;
		FTUEFlags = new bool[35];
		progressflags = new AnalyticFlagWave[3];
		for (int i = 0; i < progressflags.Length; i++)
		{
			progressflags[i] = new AnalyticFlagWave();
		}
	}

	public void TappedTitleScreen()
	{
		if (!FTUEFlags[0])
		{
			FTUEFlags[0] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0010_TappedTitleScreen, Ref_Parent);
		}
	}

	public void SwipedToPier()
	{
		if (!FTUEFlags[1])
		{
			FTUEFlags[1] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0020_SwipedToPier, Ref_Parent);
		}
	}

	public void TappedRaid()
	{
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowBarry)
		{
			StartedGhostShopTutorial();
		}
		if (!FTUEFlags[2])
		{
			FTUEFlags[2] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0030_TappedRaid, Ref_Parent);
		}
	}

	public void TappedRouteSelection(Player player)
	{
		if (!FTUEFlags[3])
		{
			FTUEFlags[3] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0035_TappedRouteSelection, Ref_Parent);
		}
	}

	public void TappedMapIcon(Player player)
	{
		if (!FTUEFlags[4])
		{
			FTUEFlags[4] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0040_TappedMapIcon, Ref_Parent);
		}
	}

	public void StartedveryFirstRowingMission(Player player)
	{
		Gpgs_Battle.StartedASeaBattle(player);
		if (player.stats.TotalRaidsAttempted == 0)
		{
			if (!FTUEFlags[5])
			{
				FTUEFlags[5] = true;
				GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0050_StartedveryFirstRowingMission, Ref_Parent);
			}
		}
		else if (player.stats.TotalRaidsAttempted == 1)
		{
			StartedSecondRaid();
		}
		else if (player.stats.TotalRaidsAttempted == 2)
		{
			StartedRaidAfterWPNEquip();
		}
	}

	public void HitFirstRowZoneInTutorial()
	{
		if (!FTUEFlags[6])
		{
			FTUEFlags[6] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0060_HitFirstRowZoneInTutorial, Ref_Parent);
		}
	}

	public void TappedTownAttackIcon()
	{
		if (!FTUEFlags[7])
		{
			FTUEFlags[7] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0070_TappedTownAttackIcon, Ref_Parent);
		}
	}

	public void TappedTarget()
	{
		if (!FTUEFlags[32])
		{
			FTUEFlags[32] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0075_TappedTargetInRaid, Ref_Parent);
		}
	}

	public void TappedLootComplete(Player player)
	{
		if (!FTUEFlags[8])
		{
			FTUEFlags[8] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0080_TappedLootComplete, Ref_Parent);
		}
		else if (player.stats.TotalRaidsAttempted == 2)
		{
			if (EnemyProjectilesWaveData.currenttown == TownName.England1)
			{
				CompletedSecondRaidOnFirstLevel();
			}
			else
			{
				CompletedSecondRaidOnSecondLevel();
			}
		}
	}

	public void ClickedThroughResultsScreen_Relic()
	{
		if (!FTUEFlags[9])
		{
			FTUEFlags[9] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0090_ClickedThroughResultsScreen_Relic, Ref_Parent);
		}
	}

	public void ClickedThroughResultsScreen_Army()
	{
		if (!FTUEFlags[10])
		{
			FTUEFlags[10] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0092_ClickedThroughResultsScreen_Army, Ref_Parent);
		}
	}

	public void ClickedThroughResultsScreen_XP()
	{
		if (!FTUEFlags[11])
		{
			FTUEFlags[11] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0094_ClickedThroughResultsScreen_XP, Ref_Parent);
		}
	}

	public void SwipedToBoatShop()
	{
		if (!FTUEFlags[12])
		{
			FTUEFlags[12] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0100_SwipedToBoatShop, Ref_Parent);
		}
	}

	public void TappedBoatShop()
	{
		if (!FTUEFlags[13])
		{
			FTUEFlags[13] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0110_TappedBoatShop, Ref_Parent);
		}
	}

	public void TappedBuyBoatSeat()
	{
		if (!FTUEFlags[14])
		{
			FTUEFlags[14] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0110_TappedBuyBoatSeat, Ref_Parent);
		}
	}

	public void SwippedAwayFromBoatShop()
	{
		if (!FTUEFlags[15] && FTUEFlags[14])
		{
			FTUEFlags[15] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0120_SwippedAwayFromBoatShop, Ref_Parent);
		}
	}

	public void StartedSecondRaid()
	{
		if (!FTUEFlags[16])
		{
			FTUEFlags[16] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0130_StartedSecondRaid, Ref_Parent);
		}
	}

	public void CompletedSecondRaidOnFirstLevel()
	{
		if (!FTUEFlags[17])
		{
			FTUEFlags[17] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0140_CompletedSecondRaidOnFirstLevel, Ref_Parent);
		}
	}

	public void CompletedSecondRaidOnSecondLevel()
	{
		if (!FTUEFlags[18])
		{
			FTUEFlags[18] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0141_CompletedSecondRaidOnSecondLevel, Ref_Parent);
		}
	}

	public void TappedShortCut(Player player, SHORTCUT shortcut)
	{
		switch (shortcut)
		{
		case SHORTCUT.NewWeapon:
			WPN_Tapweaponicon();
			break;
		case SHORTCUT.NewHero:
			ClickdHeroShortcut();
			break;
		}
	}

	public void WPN_Tapweaponicon()
	{
		if (!FTUEFlags[19])
		{
			FTUEFlags[19] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0150_WPN_Tapweaponicon, Ref_Parent);
		}
	}

	public void WPN_DragWeaponIcon()
	{
		if (!FTUEFlags[20])
		{
			FTUEFlags[20] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0160_WPN_DragWeaponIcon, Ref_Parent);
		}
		Gpgs_Weapons.AssignedAWeapon();
	}

	public void reachedPierAfterWeaponTutorial()
	{
		if (!FTUEFlags[21] && FTUEFlags[20])
		{
			FTUEFlags[21] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0170_WPN_reachedPierAfterWeaponTutorial, Ref_Parent);
		}
	}

	public void StartedRaidAfterWPNEquip()
	{
		if (!FTUEFlags[22])
		{
			FTUEFlags[22] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0180_StartedRaidAfterWPNEquip, Ref_Parent);
		}
	}

	public void StartedGhostShopTutorial()
	{
		if (!FTUEFlags[23])
		{
			FTUEFlags[23] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0200_StartedGhostShopTutorial, Ref_Parent);
		}
	}

	public void ClickedGhostShipShortCut()
	{
		if (!FTUEFlags[24])
		{
			FTUEFlags[24] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0210_ClickedGhostShipShortCut, Ref_Parent);
		}
	}

	public void OpenedPremiumGacha()
	{
		if (!FTUEFlags[25])
		{
			FTUEFlags[25] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0220_OpenedPremiumGacha, Ref_Parent);
		}
	}

	public void ClickedBackButtonFromGachaTutorial()
	{
		if (!FTUEFlags[26])
		{
			FTUEFlags[26] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0230_ClickedBackFromGachaTut, Ref_Parent);
		}
	}

	public void ClickdHeroShortcut()
	{
		if (!FTUEFlags[27])
		{
			FTUEFlags[27] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0240_ClickdHeroShortcut, Ref_Parent);
		}
	}

	public void ClickedUseButtonOnHero()
	{
		if (!FTUEFlags[28])
		{
			FTUEFlags[28] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0250_ClickedUseButtonOnHero, Ref_Parent);
		}
	}

	public void ExitedHeroShopAfterUse()
	{
		if (!FTUEFlags[29])
		{
			FTUEFlags[29] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0260_ExitedHeroShopAfterUse, Ref_Parent);
		}
	}

	public void ClickedOnLandBattleGoToBattleSign()
	{
		if (!FTUEFlags[31])
		{
			FTUEFlags[31] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0310_LBTL_ClickedOnGoToBattleeSign, Ref_Parent);
		}
	}

	public void WonSeaBattle(int Wave, int TownIndex, Player localplayer)
	{
		Gpgs_Battle.WonASeaBattle(localplayer);
		if (Wave < progressflags.Length && !progressflags[Wave].flags[TownIndex].HasBeenSetForSeaBattle)
		{
			progressflags[Wave].flags[TownIndex].HasBeenSetForSeaBattle = true;
			Gpgs_Progression.PlayerFinishedBattleRaidOnPort(Wave, TownIndex, IsSeaBattle: true);
		}
	}

	public void WonLandBattle(int Wave, int TownIndex, Player localplayer)
	{
		Gpgs_Battle.WonALandBattle(localplayer);
		if (Wave < progressflags.Length && !progressflags[Wave].flags[TownIndex].HasBeenSetForLandBattle)
		{
			progressflags[Wave].flags[TownIndex].HasBeenSetForLandBattle = true;
			Gpgs_Progression.PlayerFinishedBattleRaidOnPort(Wave, TownIndex, IsSeaBattle: false);
		}
	}

	public void LBTL_SelectedLandBattle(Player localplayer)
	{
		Gpgs_Battle.StartedALandBattle(localplayer);
		if (!FTUEFlags[30])
		{
			FTUEFlags[30] = true;
			GPGS_FTUF.PerformedFirstTimeUserFunnel(FirstTimeUserFunnel._0300_LBTL_SelectedLandBattle, Ref_Parent);
		}
	}

	public void AssignedNemesis(Player localplayer)
	{
		if (!FTUEFlags[33])
		{
			FTUEFlags[33] = true;
			Gpgs_Battle.HasUsedNemesisFeature(localplayer);
		}
	}

	public void SignedInToFaceBook()
	{
		if (!FTUEFlags[34])
		{
			FTUEFlags[34] = true;
			Gpgs_GeneralMetrics.HasSignedInToFacebook();
		}
	}

	public void SaveAnnalyticsSaveFlags(Writer writer)
	{
		writer.WriteInt("a", FTUEFlags.Length);
		for (int i = 0; i < FTUEFlags.Length; i++)
		{
			writer.WriteBool("a", FTUEFlags[i]);
		}
	}

	public void LoadAnnalyticsSaveFlags(Reader reader)
	{
		FTUEFlags = new bool[35];
		int _out = 0;
		reader.ReadInt("a", ref _out);
		for (int i = 0; i < _out; i++)
		{
			reader.ReadBool("a", ref FTUEFlags[i]);
		}
	}

	public void SaveProgressFlags(Writer writer)
	{
		writer.WriteInt("a", progressflags.Length);
		for (int i = 0; i < progressflags.Length; i++)
		{
			progressflags[i].SaveAnalyticFlagWave(writer);
		}
	}

	public void LoadProgressFlags(Reader reader)
	{
		int _out = 0;
		reader.ReadInt("a", ref _out);
		for (int i = 0; i < _out; i++)
		{
			progressflags[i].LoadAnalyticFlagWave(reader);
		}
	}
}
