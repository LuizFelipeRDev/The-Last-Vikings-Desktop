using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Game.World.Relics;
using TinyNiceVikings.TownMenu.MapViewer.Waves;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.TargetIcon;
using TinyNiceVikings.TownMenu.TextBoxBuutons;

namespace TinyNiceVikings.TownMenu.MapViewer.Icons;

internal class Icon : GameObject
{
	public bool UseThisIconForYLocation;

	public IconFrame iconframe;

	private IconBridge icondridge;

	private IconGlow iconglow;

	public bool HasIconGlow;

	public RELICSTATUS reicstatus;

	private GoldReplenishmentManager goldreplenisher;

	private StageNumber stagenumber;

	private VikingsInBaseCampDisplay VikingsIconDisplayManager;

	private NewRelicReveal newrelicreveal;

	private bool ShowingNewRevel;

	private bool NewRevealIsForBubbleShield;

	public bool IsLocked;

	public bool Selected;

	public bool ChainIsBroken;

	private LostIconManager losticonmanager;

	private BrokenChainDisplay brokenchaindisplay;

	private TreassureHunterHint treassuretrackerhint;

	private ItemBubbleShield itembubbleshield;

	private List<QuestionMarkClouds> questionmarkclouds;

	private bool DrawLineToNext;

	private TargetIcon targeticon;

	private bool UsingTap;

	private static TapReminder tapreminder;

	private bool UseSpawnTimer_BlockDrawAll;

	private bool SpawnTimer_BlockDrawLinkBar;

	private float SpawnDelay;

	private float SpawnDelayExtraIncrement;

	public bool IsGuardian;

	public bool IsQuestionMark;

	private BarrierStatus barrierstatus;

	public bool UsingBarrierStatus;

	private bool IsBlockedForClicked;

	public bool HasOpenedUnBeatenLandbattle;

	public bool RelicNotTaken;

	private bool GuardianIsOPen;

	public bool LandBattleIsBeaten;

	public Icon(int TownIndex, RelicStatus relisstatus, int WaveIndex, bool PreviousIsIUnlocked, ref bool HackyChainBrken, Player player, float HeightOfAllPreviousWaveFrames, MapViewMode mapviewmode, int TotalIconsToMake, bool CreateStandardIcon = true)
	{
		GuardianIsOPen = false;
		HasOpenedUnBeatenLandbattle = false;
		UseThisIconForYLocation = false;
		RelicNotTaken = false;
		if (CreateStandardIcon)
		{
			if (player.trophy_andworldprogress.trophiesandprogress_FullWave[WaveIndex].relicstatuses[TownIndex].Thisrelicstatus == RELICSTATUS.NOTHELD && TargetRewards.DoesThisLevelHaveASpecialTargetReward(WaveIndex, TownIndex) > -1 && menuStateManager.menustate != MenuState.ReturnFromRaidSetUp && menuStateManager.menustate != MenuState.ReturnFromRaid)
			{
				targeticon = new TargetIcon(WaveIndex, TownIndex);
			}
			if (player.trophy_andworldprogress.trophiesandprogress_FullWave[WaveIndex].relicstatuses[TownIndex].BarricadeHealthRemaining <= 0 && player.trophy_andworldprogress.trophiesandprogress_FullWave[WaveIndex].relicstatuses[TownIndex].ThisTownStatus == TOWNSTATUS.NeverTaken)
			{
				HasOpenedUnBeatenLandbattle = true;
			}
			if (player.trophy_andworldprogress.trophiesandprogress_FullWave[WaveIndex].relicstatuses[TownIndex].Thisrelicstatus == RELICSTATUS.NOTHELD)
			{
				RelicNotTaken = true;
			}
			if (player.trophy_andworldprogress.trophiesandprogress_FullWave[WaveIndex].relicstatuses[TownIndex].ThisTownStatus == TOWNSTATUS.NeverTaken)
			{
				LandBattleIsBeaten = false;
			}
			else
			{
				LandBattleIsBeaten = true;
			}
		}
		bool flag = false;
		if (WaveIndex == 0 && TownIndex == 0)
		{
			flag = true;
		}
		if (CreateStandardIcon)
		{
			VikingsIconDisplayManager = new VikingsInBaseCampDisplay(TownIndex, relisstatus, WaveIndex, player);
			reicstatus = relisstatus.Thisrelicstatus;
		}
		else
		{
			reicstatus = RELICSTATUS.NOTHELD;
		}
		stagenumber = new StageNumber(TownIndex, WaveIndex);
		Selected = false;
		DrawRect = RelicData.GetRelicRectangle((TownName)TownIndex);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		if (!player.checkInSystem.TreasureTrackerHasBeenClaimedToday && CreateStandardIcon && player.checkInSystem.WaveOfTresureTracks == WaveIndex && player.checkInSystem.LocationOfTreasureTracker == TownIndex)
		{
			treassuretrackerhint = new TreassureHunterHint();
		}
		itembubbleshield = new ItemBubbleShield(relisstatus);
		if (reicstatus != RELICSTATUS.HELDBYPLAYER)
		{
			SetAllColours(0f, 0f, 0f);
			if (reicstatus != RELICSTATUS.RELIC_JUST_TAKEN_IN_LAST_RAID_HOLDINGTOSHOWINREWARDSSCREEN && !HackyChainBrken)
			{
				HackyChainBrken = true;
				if (reicstatus != RELICSTATUS.NOTHELD)
				{
					if (TownIndex < player.trophy_andworldprogress.trophiesandprogress_FullWave[WaveIndex].relicstatuses.Length - 1)
					{
						if (player.trophy_andworldprogress.trophiesandprogress_FullWave[WaveIndex].relicstatuses[TownIndex + 1].Thisrelicstatus != RELICSTATUS.NOTHELD)
						{
							brokenchaindisplay = new BrokenChainDisplay();
						}
					}
					else if (WaveIndex < player.trophy_andworldprogress.trophiesandprogress_FullWave.Count - 1 && player.trophy_andworldprogress.trophiesandprogress_FullWave[WaveIndex + 1].relicstatuses[0].Thisrelicstatus != RELICSTATUS.NOTHELD)
					{
						brokenchaindisplay = new BrokenChainDisplay();
					}
				}
			}
		}
		IsLocked = true;
		HasIconGlow = false;
		if (CreateStandardIcon)
		{
			if (relisstatus.Thisrelicstatus == RELICSTATUS.HELDBYPLAYER || relisstatus.Thisrelicstatus == RELICSTATUS.RELIC_JUST_TAKEN_IN_LAST_RAID_HOLDINGTOSHOWINREWARDSSCREEN)
			{
				IsLocked = false;
			}
			bool flag2 = CheckPoints.IsThisAcheckPoint(TownIndex, WaveIndex);
			if (flag)
			{
				iconframe = new IconFrame(locked: false, ChainIsBroken: false, flag2);
			}
			else
			{
				iconframe = new IconFrame(IsLocked, HackyChainBrken, flag2);
			}
			if ((flag2 || flag) && ((PreviousIsIUnlocked && !HackyChainBrken && !IsLocked) || flag))
			{
				HasIconGlow = true;
				iconglow = new IconGlow();
				if (!HackyChainBrken && !ChainIsBroken)
				{
					UseThisIconForYLocation = true;
					MapViewManager.NewIconYPosition = vLocation.Y + HeightOfAllPreviousWaveFrames;
				}
			}
			goldreplenisher = new GoldReplenishmentManager();
			if (reicstatus == RELICSTATUS.RELIC_JUST_TAKEN_IN_LAST_RAID_HOLDINGTOSHOWINREWARDSSCREEN && mapviewmode == MapViewMode.ReturningFromRaidView)
			{
				ShowingNewRevel = true;
				NewRevealIsForBubbleShield = false;
				newrelicreveal = new NewRelicReveal(this);
				MapViewManager.NewIconYPosition = vLocation.Y + HeightOfAllPreviousWaveFrames;
				UseThisIconForYLocation = true;
			}
			else if (relisstatus.ThisTownStatus == TOWNSTATUS.JustTaken_WaitingToShowInRewardsScreen && mapviewmode == MapViewMode.ReturningFromRaidView)
			{
				ShowingNewRevel = true;
				NewRevealIsForBubbleShield = true;
				newrelicreveal = new NewRelicReveal(this, IsForLandBattleBubbleShield: true);
				MapViewManager.NewIconYPosition = vLocation.Y + HeightOfAllPreviousWaveFrames;
				relisstatus.ThisTownStatus = TOWNSTATUS.Held;
				UseThisIconForYLocation = true;
			}
			if (reicstatus == RELICSTATUS.DESTROYEDBYPLAYERSINKINGSHIP || reicstatus == RELICSTATUS.DESTROYEDBYOTHERPLAYERBYROWINGFURTHER || reicstatus == RELICSTATUS.DESTROYEDBYOHERPLAYERINRAID)
			{
				SetAllColours(0.7f, 0.1f, 0.1f);
				losticonmanager = new LostIconManager(relisstatus);
			}
			if (HackyChainBrken && reicstatus == RELICSTATUS.HELDBYPLAYER)
			{
				SetDarkness();
			}
			if (relisstatus.Thisrelicstatus != RELICSTATUS.NOTHELD || relisstatus.ThisTownStatus == TOWNSTATUS.Held)
			{
				if (relisstatus.BarricadeHealthRemaining > 0)
				{
					UsingBarrierStatus = true;
					barrierstatus = new BarrierStatus(_IsForBarricade: true, BattleIsAvailable: false);
				}
				else if (relisstatus.ThisTownStatus == TOWNSTATUS.NeverTaken)
				{
					UsingBarrierStatus = true;
					barrierstatus = new BarrierStatus(_IsForBarricade: false, BattleIsAvailable: false);
				}
				else if (relisstatus.ThisTownStatus == TOWNSTATUS.Held)
				{
					if (relisstatus.IsLandBattleAvailable())
					{
						UsingBarrierStatus = true;
						barrierstatus = new BarrierStatus(_IsForBarricade: false, BattleIsAvailable: true);
					}
				}
				else if (relisstatus.ThisTownStatus == TOWNSTATUS.DestroyedBySinkingShip && relisstatus.IsLandBattleAvailable())
				{
					UsingBarrierStatus = true;
					barrierstatus = new BarrierStatus(_IsForBarricade: false, BattleIsAvailable: true);
				}
			}
			if (relisstatus.Thisrelicstatus != RELICSTATUS.HELDBYPLAYER)
			{
				UsingBarrierStatus = false;
			}
		}
		else
		{
			iconframe = new IconFrame(locked: true, ChainIsBroken: true, IsACheckPint: false);
		}
		ChainIsBroken = HackyChainBrken;
		DrawLineToNext = true;
		if (TotalIconsToMake < 25 && TotalIconsToMake == TownIndex + 1)
		{
			DrawLineToNext = false;
		}
	}

	public void SetGuardianAsOpen()
	{
		if (IsGuardian)
		{
			GuardianIsOPen = true;
			iconframe.SetAllColours(1f, 0.3f, 0.3f);
		}
	}

	public void SetDarkness(bool Disable = false)
	{
		SetAllColours(0.5f, 0.5f, 0.5f);
		if (Disable)
		{
			IsBlockedForClicked = true;
		}
	}

	public void SetQuestionMark()
	{
		UsingBarrierStatus = false;
		DrawRect = new Rectangle(836, 0, 8, 12);
		SetAllColours(1f, 1f, 1f);
		SetDrawOriginToCentre();
		IsQuestionMark = true;
		SpawnTimer_BlockDrawLinkBar = true;
		HasIconGlow = false;
		iconframe.DrawRect = new Rectangle(511, 477, 29, 29);
		iconframe.SetDrawOriginToCentre();
		iconframe.SetAlpha(0.5f);
		SetAlpha(0.5f);
		questionmarkclouds = new List<QuestionMarkClouds>();
		for (int i = 0; i < 3; i++)
		{
			QuestionMarkClouds item = new QuestionMarkClouds(i);
			questionmarkclouds.Add(item);
		}
	}

	public void SetGuardian()
	{
		UsingBarrierStatus = false;
		IsGuardian = true;
		iconframe.DrawRect = new Rectangle(540, 343, 30, 30);
		iconframe.SetDrawOriginToCentre();
		HasIconGlow = false;
	}

	public void SetUpSpawnDelay(int Index, float _SpawnDelay = 0.2f)
	{
		UseSpawnTimer_BlockDrawAll = true;
		SpawnDelay = (float)Index * _SpawnDelay;
		SpawnTimer_BlockDrawLinkBar = true;
		SpawnDelayExtraIncrement = _SpawnDelay * 0.5f;
	}

	public void SetUpicondridge(IconBridgeType iconbridgetype, float WidthBetweenIcons, bool ChainIsBroken)
	{
		icondridge = new IconBridge(iconbridgetype, this, WidthBetweenIcons, ChainIsBroken);
	}

	public void AddTapReminder()
	{
		UsingTap = true;
		tapreminder = new TapReminder();
	}

	public bool UpdateIcon(float DeltaTime, Player player, Vector2 Offset)
	{
		bool result = false;
		if (HasIconGlow)
		{
			iconglow.UpdateUpdatIconGlow(DeltaTime);
		}
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f && !IsQuestionMark && !IsBlockedForClicked && MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation + Offset, iconframe.scale, iconframe.DrawRect.Width, iconframe.DrawRect.Height, player.player.touchinput.MultiTouchTapArray[0]))
		{
			player.player.touchinput.MultiTouchTapArray[0] = new Vector2(-1000f, -10000f);
			result = true;
			Selected = true;
		}
		if (ShowingNewRevel)
		{
			newrelicreveal.UpdateNewRelicReveal(DeltaTime);
		}
		if (brokenchaindisplay != null)
		{
			brokenchaindisplay.UpdateBrokenChainDisplay(DeltaTime);
		}
		if (treassuretrackerhint != null)
		{
			treassuretrackerhint.UpdateTreassureHunterHint(DeltaTime);
		}
		itembubbleshield.UpdateItemBubbleShield();
		if (targeticon != null)
		{
			targeticon.UpdateTargetIcon(DeltaTime);
		}
		if (questionmarkclouds != null && IsQuestionMark)
		{
			for (int i = 0; i < questionmarkclouds.Count; i++)
			{
				questionmarkclouds[i].UpdateQuestionMarkClouds(DeltaTime);
			}
		}
		if (UsingTap)
		{
			tapreminder.UpdateSCreenSpaceTapReminder(DeltaTime, vLocation + Offset + new Vector2(0f, -50f));
		}
		if (UseSpawnTimer_BlockDrawAll || SpawnTimer_BlockDrawLinkBar)
		{
			SpawnDelay -= DeltaTime;
			if (SpawnDelay < 0f)
			{
				UseSpawnTimer_BlockDrawAll = false;
			}
			if (SpawnDelay < 0f - SpawnDelayExtraIncrement)
			{
				SpawnTimer_BlockDrawLinkBar = false;
			}
		}
		if (IsGuardian && GuardianIsOPen)
		{
			iconframe.AlphaCycle(0.3f, 1f, 0.7f);
			iconframe.UpdateColours(DeltaTime);
		}
		return result;
	}

	public void DrawIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (UseSpawnTimer_BlockDrawAll)
		{
			return;
		}
		if (DrawLineToNext && !SpawnTimer_BlockDrawLinkBar && !IsQuestionMark)
		{
			icondridge.DrawIconBridge(pointspritebatch, vLocation + Offset);
		}
		if (Selected)
		{
			WaveManager.selectedicon.DrawSelectedIcon(pointspritebatch, Offset + vLocation);
		}
		if (GuardianIsOPen)
		{
			iconframe.SpecialDrawIconFrameForGuardianReveal(pointspritebatch, vLocation + Offset);
		}
		iconframe.DrawIconFrame(pointspritebatch, vLocation + Offset);
		if (questionmarkclouds != null && IsQuestionMark)
		{
			for (int i = 0; i < questionmarkclouds.Count; i++)
			{
				questionmarkclouds[i].DrawQuestionMarkClouds(pointspritebatch, Offset + vLocation);
			}
		}
		if (HasIconGlow)
		{
			iconglow.DrawIconGlow(pointspritebatch, Offset + vLocation);
		}
		if (!IsGuardian)
		{
			Draw(pointspritebatch, AssetContainer.SpriteSheet2, Offset);
		}
		if (FlagSettings.ShowCoinsOnRelicMap)
		{
			goldreplenisher.DrawGoldReplenishmentManager(pointspritebatch, Offset + vLocation);
		}
		stagenumber.DrawStageNumber(pointspritebatch, Offset + vLocation);
		if (VikingsIconDisplayManager != null)
		{
			VikingsIconDisplayManager.DrawVikingsInBaseCampDisplay(pointspritebatch, Offset + vLocation);
		}
		if (losticonmanager != null)
		{
			losticonmanager.DrawLostIconManager(pointspritebatch, Offset + vLocation);
		}
		itembubbleshield.DrawItemBubbleShield(pointspritebatch, Offset + vLocation);
		if (brokenchaindisplay != null)
		{
			brokenchaindisplay.DRawBrokenChainDisplay(pointspritebatch, Offset + vLocation);
		}
		if (treassuretrackerhint != null)
		{
			treassuretrackerhint.DrawTreassureHunterHint(pointspritebatch, Offset + vLocation);
		}
		if (UsingBarrierStatus)
		{
			barrierstatus.DrawBarrierStatus(pointspritebatch, Offset + vLocation);
		}
		if (targeticon != null)
		{
			targeticon.DrawTargetIcon(pointspritebatch, Offset + vLocation);
		}
		if (UsingTap)
		{
			tapreminder.DrawTapReminder(pointspritebatch);
		}
	}

	public void PostDrawIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (ShowingNewRevel)
		{
			if (NewRevealIsForBubbleShield)
			{
				newrelicreveal.DrawNewRelicReveal(pointspritebatch, Offset + vLocation, AssetContainer.UISheet, IsGreen: false);
			}
			else
			{
				newrelicreveal.DrawNewRelicReveal(pointspritebatch, Offset + vLocation, AssetContainer.SpriteSheet2, IsGreen: false);
			}
		}
	}
}
