using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Economy;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu.MapViewer.Icons;

internal class IconLayoutManager
{
	private Icon[] icons;

	private int WaveIndex;

	public IconLayoutManager(TrophyCollection trophycollectionforthisWave, ref Vector2 Origin, ref bool ChainIsBroken, ref float WaveVerticalOrigin, float TitleHeight, int _WaveIndex, Player player, MapViewMode mapviewmode)
	{
		SummaryScreenManager.RevisedSummaryIsActive = false;
		WaveIndex = _WaveIndex;
		int iconIndexForGuardian = -1;
		bool SetLastToQuestionMark;
		int NumberBeforePointlessOnes;
		int iconCount = GetIconCount(player, trophycollectionforthisWave, ref iconIndexForGuardian, out SetLastToQuestionMark, _WaveIndex, out NumberBeforePointlessOnes);
		icons = new Icon[iconCount];
		bool HackyChainBrken = ChainIsBroken;
		for (int i = 0; i < iconCount; i++)
		{
			if (i < NumberBeforePointlessOnes)
			{
				icons[i] = new Icon(i, trophycollectionforthisWave.relicstatuses[i], WaveIndex, IsPreviousIconUnlocked(i, WaveIndex, player), ref HackyChainBrken, player, WaveVerticalOrigin, mapviewmode, iconCount);
			}
			else
			{
				icons[i] = new Icon(i, null, WaveIndex, PreviousIsIUnlocked: false, ref HackyChainBrken, player, WaveVerticalOrigin, mapviewmode, iconCount, CreateStandardIcon: false);
			}
		}
		PositionSetUp.SetUpPositionsForIcons(icons, ref Origin, ref ChainIsBroken, ref WaveVerticalOrigin, TitleHeight);
		bool flag = false;
		for (int num = icons.Length - 1; num > -1; num--)
		{
			if (!flag && icons[num].UseThisIconForYLocation)
			{
				MapViewManager.NewIconYPosition += icons[num].vLocation.Y;
				flag = true;
			}
		}
		SetUpForTutorials(player, ref WaveVerticalOrigin);
		if (iconIndexForGuardian != -1)
		{
			icons[iconIndexForGuardian].SetGuardian();
		}
		if (SetLastToQuestionMark)
		{
			icons[icons.Length - 1].SetQuestionMark();
		}
	}

	private void SetUpForTutorials(Player player, ref float WaveVerticalOrigin)
	{
		if (player.stats.TotalRaidsAttempted < 2)
		{
			if (menuStateManager.menustate == MenuState.ReturnFromRaid || menuStateManager.menustate == MenuState.ReturnFromRaidSetUp)
			{
				if (player.stats.TotalRaidsAttempted == 1)
				{
					SetUpSpawnDelays(1);
				}
			}
			else
			{
				float num = 100f;
				icons[0].AddTapReminder();
				for (int i = 0; i < icons.Length; i++)
				{
					icons[i].vLocation.Y += num;
				}
				WaveVerticalOrigin += num;
			}
		}
		if (TownTutorialManager.activetowntutorial != ActiveTownTutorial.GoToFirstLandBattle)
		{
			return;
		}
		int num2 = -1;
		for (int j = 0; j < player.trophy_andworldprogress.trophiesandprogress_FullWave[0].relicstatuses.Length; j++)
		{
			if (player.trophy_andworldprogress.trophiesandprogress_FullWave[0].relicstatuses[j].BarricadeHealthRemaining <= 0 && num2 < 0)
			{
				num2 = j;
			}
		}
		float num3 = 100f;
		for (int k = 0; k < icons.Length; k++)
		{
			if (k != num2)
			{
				icons[k].SetDarkness(Disable: true);
				icons[k].iconframe.SetLocked();
				icons[k].HasIconGlow = false;
			}
			icons[k].vLocation.Y += num3;
			icons[k].Selected = false;
		}
		WaveVerticalOrigin += num3;
		icons[num2].AddTapReminder();
		icons[num2].Selected = false;
	}

	private int GetIconCount(Player player, TrophyCollection trophycollectionforthisWave, ref int iconIndexForGuardian, out bool SetLastToQuestionMark, int _WaveIndex, out int NumberBeforePointlessOnes)
	{
		SetLastToQuestionMark = false;
		int result = (NumberBeforePointlessOnes = trophycollectionforthisWave.relicstatuses.Length);
		if (player.stats.TotalRaidsAttempted == 0)
		{
			result = (NumberBeforePointlessOnes = 1);
		}
		else
		{
			int TownID = 0;
			TargetRewards.GetRewardToLevel(player.trophy_andworldprogress.GuardiansDefeated_TargetREwardIsArray_XisWave_YIsStage.Count, out TownID, out var Wave);
			if (Wave == _WaveIndex)
			{
				result = TownID + 3;
				iconIndexForGuardian = TownID + 1;
				SetLastToQuestionMark = true;
			}
		}
		if ((menuStateManager.menustate != MenuState.ReturnFromRaid && menuStateManager.menustate != MenuState.ReturnFromRaidSetUp) || player.stats.TotalRaidsAttempted == 1)
		{
		}
		return result;
	}

	private void SetUpSpawnDelays(int StartingIndex, int EndingIndex = -1)
	{
		if (EndingIndex == -1)
		{
			EndingIndex = icons.Length;
		}
		float num = 0.06f;
		int num2 = (int)(1f / num);
		for (int i = StartingIndex; i < EndingIndex; i++)
		{
			num2++;
			icons[i].SetUpSpawnDelay(num2, num);
		}
	}

	public void AutoSelectFirstValid()
	{
		bool flag = false;
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		int num4 = -1;
		int num5 = -1;
		int num6 = -1;
		for (int i = 0; i < icons.Length; i++)
		{
			if (icons[i].IsLocked)
			{
				flag = true;
			}
			if (icons[i].IsGuardian && num == -1)
			{
				num = i;
			}
			if (num6 == -1 && !icons[i].LandBattleIsBeaten)
			{
				num6 = i;
			}
			if (icons[i].HasOpenedUnBeatenLandbattle && num2 == -1)
			{
				num2 = i;
			}
			if (icons[i].IsLocked)
			{
			}
			if (!flag && CheckPoints.IsThisAcheckPoint(i, WaveIndex))
			{
				num4 = i;
			}
			if (icons[i].UsingBarrierStatus && num5 == -1)
			{
				num5 = num4;
			}
			if (num3 == -1 && icons[i].RelicNotTaken)
			{
				num3 = i;
			}
		}
		int num7 = -1;
		if (num3 >= num)
		{
			if (num2 <= -1)
			{
				num7 = ((num5 > -1 && num5 < num4) ? num5 : ((num5 >= num - 1 || num5 <= -1 || num3 < num - 1) ? num4 : num5));
			}
			else if (num2 <= num)
			{
				num7 = ((num <= 0) ? num4 : num2);
			}
		}
		else
		{
			num7 = num4;
		}
		if (num7 < 0)
		{
			num7 = 0;
		}
		RouteSelectionManager.BlockFirstTownSoGuardianIsHit = false;
		if ((num3 == -1 || num3 >= num) && (num6 == -1 || num6 >= num) && RouteSelectionManager.currentlyselectedRoute == Route.SinglePlayerGame && num > 0)
		{
			icons[num].SetGuardianAsOpen();
			num7 = num;
		}
		icons[num7].Selected = true;
		WaveWrapManager.SetWave(WaveIndex);
		if (RouteSelectionManager.GetIndexForTown() < num7)
		{
			RouteSelectionManager.SetIndexForTown(num7);
		}
		if (num7 != 0)
		{
			RouteSelectionManager.SkipThisIconFromSpawning = true;
		}
		RouteSelectionManager.CurrentWave = WaveIndex;
	}

	private bool IsPreviousIconUnlocked(int TownIndex, int Wave, Player player)
	{
		bool result = false;
		if (TownIndex == 0)
		{
			if (Wave == 0)
			{
				result = true;
			}
			else if (player.trophy_andworldprogress.trophiesandprogress_FullWave[Wave - 1].relicstatuses[player.trophy_andworldprogress.trophiesandprogress_FullWave[Wave - 1].relicstatuses.Length - 1].Thisrelicstatus == RELICSTATUS.HELDBYPLAYER)
			{
				result = true;
			}
		}
		else if (player.trophy_andworldprogress.trophiesandprogress_FullWave[Wave].relicstatuses[TownIndex - 1].Thisrelicstatus == RELICSTATUS.HELDBYPLAYER)
		{
			result = true;
		}
		return result;
	}

	public void CancelAllSelections()
	{
		for (int i = 0; i < icons.Length; i++)
		{
			icons[i].Selected = false;
		}
	}

	public bool UpdateIconLayoutManager(float DeltaTime, Player player, Vector2 Offset, ref HSData hsdata)
	{
		bool result = false;
		for (int i = 0; i < icons.Length; i++)
		{
			bool selected = icons[i].Selected;
			bool flag = icons[i].UpdateIcon(DeltaTime, player, Offset);
			if ((menuStateManager.menustate == MenuState.ReturnFromRaid || menuStateManager.menustate == MenuState.ReturnFromRaidSetUp || MapViewManager.iconpopupmamanger.IconPopUpIsActive || SummaryScreenManager.RevisedSummaryIsActive) && flag)
			{
				if (!selected)
				{
					icons[i].Selected = false;
				}
				flag = false;
			}
			if (!flag)
			{
				continue;
			}
			for (int j = 0; j < icons.Length; j++)
			{
				if (i != j)
				{
					icons[j].Selected = false;
				}
			}
			result = true;
			RouteSelectionManager.SelectedIconIsGuardian = icons[i].IsGuardian;
			RouteSelectionManager.SetIndexForTown(i);
			WaveWrapManager.SetWave(WaveIndex);
			RouteSelectionManager.CurrentWave = WaveIndex;
			if (i != 0)
			{
				RouteSelectionManager.SkipThisIconFromSpawning = true;
				if (icons[i].reicstatus == RELICSTATUS.HELDBYPLAYER && CheckPoints.IsThisAcheckPoint(i, WaveIndex) && !icons[i].ChainIsBroken)
				{
					RouteSelectionManager.BlockStartingSeaBattle = false;
				}
				else
				{
					RouteSelectionManager.BlockStartingSeaBattle = true;
				}
			}
			else
			{
				RouteSelectionManager.SkipThisIconFromSpawning = false;
				RouteSelectionManager.BlockStartingSeaBattle = false;
			}
			if (icons[i].reicstatus == RELICSTATUS.HELDBYPLAYER)
			{
				RouteSelectionManager.BlockStartingLandBattle = false;
			}
			else
			{
				RouteSelectionManager.BlockStartingLandBattle = true;
			}
			RouteSelectionManager.SelectedWaveFromMapScreen = WaveIndex;
			if (FlagSettings.UseNewMapScreenOverlaySummary)
			{
				SummaryScreenManager.ActivateSummary(player, ref hsdata);
			}
			else if (player.trophy_andworldprogress.trophiesandprogress_FullWave[WaveIndex].relicstatuses[i].Thisrelicstatus != RELICSTATUS.HELDBYPLAYER || icons[i].ChainIsBroken)
			{
				MapViewManager.iconpopupmamanger.ActivateIconPopUpManager(i, player.trophy_andworldprogress.trophiesandprogress_FullWave[WaveIndex].relicstatuses[i], WaveIndex);
			}
		}
		return result;
	}

	public void DrawIconLayoutManager(SpriteBatch pointspritebatch, Vector2 Offset, MapViewMode mapviewmode)
	{
		for (int i = 0; i < icons.Length; i++)
		{
			icons[i].DrawIcon(pointspritebatch, Offset);
		}
		if (mapviewmode == MapViewMode.ReturningFromRaidView)
		{
			for (int j = 0; j < icons.Length; j++)
			{
				icons[j].PostDrawIcon(pointspritebatch, Offset);
			}
		}
	}
}
