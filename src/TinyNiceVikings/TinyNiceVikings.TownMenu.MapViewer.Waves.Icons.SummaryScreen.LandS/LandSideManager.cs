using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.NotFoundS;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.LandS;

internal class LandSideManager
{
	private S_Heading heading;

	private DescriptionLB description;

	private Vector2 CentrePoint;

	private BattleButton battlebutton;

	private RareFindsFrame rarefinds;

	private bool UseParagraph;

	private TimeRemainingDisp timeremainingdeiplayer;

	private bool UsingCountDown;

	private bool SkipDrawRareFinds;

	private bool IsReadyToBeBeatedForTheFirstTime;

	private FlagOrSword flagprsword;

	public bool UsingFlagorSword;

	public LandSideManager(float WidthOfFrameWithoutHeading, Player player, TOWNSTATUS townstatus, RelicStatus rlicstatusclass, bool IsSeaCheckPoint, bool ChainIsBroken, int TownID, int Wave, int StaminaCost, ref HSData hsdata)
	{
		SkipDrawRareFinds = false;
		CentrePoint = new Vector2(WidthOfFrameWithoutHeading * 0.25f, 0f);
		bool flag = rlicstatusclass.Thisrelicstatus == RELICSTATUS.HELDBYPLAYER && !ChainIsBroken;
		bool flag2 = rlicstatusclass.IsLandBattleAvailable();
		UsingCountDown = false;
		if (flag && !flag2)
		{
			flag = false;
			if (rlicstatusclass.BarricadeHealthRemaining == 0)
			{
				timeremainingdeiplayer = new TimeRemainingDisp(rlicstatusclass);
				UsingCountDown = true;
			}
		}
		if (rlicstatusclass.BarricadeHealthRemaining > 0)
		{
			flag = false;
		}
		heading = new S_Heading(LandBattle: true, WidthOfFrameWithoutHeading, ForceCentreJustify: false, flag);
		string landBattleText = LandTextGetter.GetLandBattleText(rlicstatusclass, out UseParagraph, ChainIsBroken, flag2);
		if (UseParagraph)
		{
			description = new DescriptionLB(landBattleText);
		}
		battlebutton = new BattleButton(IsForSeaBattle: false, player, rlicstatusclass, IsSeaCheckPoint, ChainIsBroken, StaminaCost, flag, TownTutorialManager.activetowntutorial == ActiveTownTutorial.GoToFirstLandBattle);
		rarefinds = new RareFindsFrame(TownID, Wave, player, IsLandBattle: true, flag, ref hsdata);
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.GoToFirstLandBattle)
		{
			SkipDrawRareFinds = true;
		}
		IsReadyToBeBeatedForTheFirstTime = false;
		if (flag && townstatus == TOWNSTATUS.NeverTaken)
		{
			IsReadyToBeBeatedForTheFirstTime = true;
		}
		if (rlicstatusclass.Thisrelicstatus != RELICSTATUS.NOTHELD)
		{
			if (!flag)
			{
				UsingFlagorSword = true;
				flagprsword = new FlagOrSword(IsFlag: false, IsBarricade: true, isSword: false, LandBattleIsAvailable_FromTimeCheck_FlagIsNotDim: false);
			}
			else
			{
				switch (townstatus)
				{
				case TOWNSTATUS.NeverTaken:
					UsingFlagorSword = true;
					flagprsword = new FlagOrSword(IsFlag: false, IsBarricade: false, isSword: true, LandBattleIsAvailable_FromTimeCheck_FlagIsNotDim: false);
					break;
				case TOWNSTATUS.Held:
					UsingFlagorSword = true;
					flagprsword = new FlagOrSword(IsFlag: true, IsBarricade: false, isSword: false, flag2);
					break;
				case TOWNSTATUS.DestroyedBySinkingShip:
					UsingFlagorSword = true;
					flagprsword = new FlagOrSword(IsFlag: true, IsBarricade: false, isSword: false, flag2);
					break;
				}
			}
		}
		if (rlicstatusclass.Thisrelicstatus != RELICSTATUS.HELDBYPLAYER)
		{
			UsingFlagorSword = false;
		}
		battlebutton.SetFlashing(IsReadyToBeBeatedForTheFirstTime);
		if (IsReadyToBeBeatedForTheFirstTime)
		{
			heading.SetBGToGreen();
		}
	}

	public bool UpdateLandSideManager(float DeltaTime, Vector2 Offset, Player player, out bool PressedPlayLandBattle, ref bool IsForAds, ref bool IsForHackSilverStamins)
	{
		bool flag = false;
		Offset += CentrePoint;
		if (UseParagraph)
		{
			description.UpdateDescription(DeltaTime);
		}
		PressedPlayLandBattle = battlebutton.UpdateBattleButton(player, Offset, DeltaTime);
		if (PressedPlayLandBattle && battlebutton.IsForAds)
		{
			IsForAds = true;
			IsForHackSilverStamins = true;
		}
		if (UsingCountDown)
		{
			flag = timeremainingdeiplayer.UpdateTimeRemainingDisp();
			if (flag)
			{
				flagprsword.SetAllColours(1f, 1f, 1f);
				flagprsword.SetAlpha(1f);
			}
		}
		rarefinds.UpdateRareFindsFrame(DeltaTime);
		return flag;
	}

	public void DrawLandSideManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		heading.DrawS_Heading(pointspritebatch, Offset);
		Offset += CentrePoint;
		if (UseParagraph)
		{
			description.DrawDescription(pointspritebatch, Offset);
		}
		if (!SkipDrawRareFinds)
		{
			rarefinds.DrawRareFindsFrame(pointspritebatch, Offset);
		}
		if (UsingCountDown && !battlebutton.IsForAds)
		{
			timeremainingdeiplayer.DrawTimeRemainingDisp(pointspritebatch, Offset);
			return;
		}
		battlebutton.DrawBattleButton(pointspritebatch, Offset);
		if (flagprsword != null && !battlebutton.IsForAds && UsingFlagorSword)
		{
			flagprsword.DrawFlagOrSword(pointspritebatch, Offset + battlebutton.button.vLocation + new Vector2(-100f, 0f));
		}
	}
}
