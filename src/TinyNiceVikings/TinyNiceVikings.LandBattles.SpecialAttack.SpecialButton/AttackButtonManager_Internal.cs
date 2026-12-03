using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Economy;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LandBattles.LandBattleTutorials;
using TinyNiceVikings.TownMenu.TextBoxBuutons;

namespace TinyNiceVikings.LandBattles.SpecialAttack.SpecialButton;

internal class AttackButtonManager_Internal
{
	private BarManager barmananager;

	public Vector2 ButtonCorePosition;

	private LerpHandler_Float lerper;

	public Vector2 ScrollOnOffset;

	private ButtonRenderer buttonrenderer;

	private SpecialButtonFrame specialbuttonframe;

	public List<ButtonRenderer> Buttons;

	private bool IsActive;

	private float ActiveTimer;

	internal static bool ButtonsJustScrolledOn_UsedForBringingOnValkyrie;

	private bool setForTutorial;

	private TapReminder tapreminder;

	public AttackButtonManager_Internal(Player player)
	{
		barmananager = new BarManager();
		ButtonCorePosition = new Vector2(0f, 680f);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 400f, 0f, 1f);
		ScrollOnOffset = new Vector2(0f, lerper.Value);
		Buttons = new List<ButtonRenderer>();
		setForTutorial = false;
		ButtonsJustScrolledOn_UsedForBringingOnValkyrie = false;
		for (int i = 0; i < 4; i++)
		{
			int heroLevel = 0;
			HEROSKILL heroskill = HEROSKILL.None;
			if (player.herostatusinfo.HeroesForLandBattles.Count > i)
			{
				heroskill = HeroData.GetThisHeroesLandBattleHeroSkill((HEROTYPE)player.herostatusinfo.HeroesForLandBattles[i]);
				heroLevel = player.herostatusinfo.herostatuses[player.herostatusinfo.HeroesForLandBattles[i]].GetAsscensionLevel();
			}
			ButtonRenderer item = new ButtonRenderer(i, heroskill, heroLevel);
			Buttons.Add(item);
		}
		specialbuttonframe = new SpecialButtonFrame();
		IsActive = false;
	}

	public void StartGame()
	{
		IsActive = true;
		ActiveTimer = 3f;
	}

	public void AddChain()
	{
		barmananager.AddChain();
	}

	public void Activate(int ActavtedThisIndex)
	{
		barmananager.DoAttack(Buttons[ActavtedThisIndex].CostOfAttack);
	}

	public void TappOnButtonBlocked(int IndexBlocked)
	{
		Buttons[IndexBlocked].buttonrenderericon.SetColours(TargetColoursOnly: false, 0.5f, 0.5f, 0.5f, 1f, Buttons[IndexBlocked].fTargetRed, Buttons[IndexBlocked].fTargetGreen, Buttons[IndexBlocked].fTargetBlue);
	}

	public HEROSKILL UpdateAttackButtonManager(float DeltaTime, Player player, out int IndexTapped, out int HeroLevel)
	{
		IndexTapped = -1;
		HeroLevel = -1;
		HEROSKILL hEROSKILL = HEROSKILL.None;
		if (IsActive && !TutorialForcedItems.SpecialFlagForTutorial_LandBattle_BlockChains)
		{
			if (ActiveTimer > 0f)
			{
				ActiveTimer -= DeltaTime;
			}
			else
			{
				lerper.UpdateLerpHandler(DeltaTime);
				ScrollOnOffset = new Vector2(0f, lerper.Value);
				if (!setForTutorial && lerper.Value == 0f)
				{
					ButtonsJustScrolledOn_UsedForBringingOnValkyrie = true;
					setForTutorial = true;
				}
				for (int i = 0; i < Buttons.Count; i++)
				{
					bool flag = Buttons[i].UpdateButtonRenderer(DeltaTime, player, (int)barmananager.BarFullness, ButtonCorePosition + ScrollOnOffset, lerper.Value == 0f);
					if (landBattkleTutorialManager.BlockSpecialAttackButton)
					{
						flag = false;
					}
					if (flag && !Buttons[i].IsReady)
					{
						barmananager.DoFlash(Buttons[i].CostOfAttack);
					}
					else if (flag && hEROSKILL == HEROSKILL.None)
					{
						hEROSKILL = Buttons[i].heroSkill;
						HeroLevel = Buttons[i].heroLevel;
						IndexTapped = i;
					}
				}
			}
			barmananager.UpdateBarManager(DeltaTime);
		}
		if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ForcedPlayerToTapSpecialAttackButton)
		{
			if (tapreminder == null)
			{
				tapreminder = new TapReminder();
			}
			if (landBattkleTutorialManager.ShowTapIconHintForSpecialAttackButtons)
			{
				tapreminder.UpdateSCreenSpaceTapReminder(DeltaTime, Vector2.Zero);
				if (hEROSKILL != HEROSKILL.None)
				{
					landBattkleTutorialManager.SpecialAttackIconWasJustTapped = true;
					landBattkleTutorialManager.BlockFiringProjectiles_AndDoNotStartBattle = false;
					landBattkleTutorialManager.ShowTapIconHintForSpecialAttackButtons = false;
				}
			}
		}
		return hEROSKILL;
	}

	public void DrawAttackButtonManager(SpriteBatch pointspritebatch)
	{
		if (IsActive && ActiveTimer <= 0f)
		{
			for (int i = 0; i < Buttons.Count; i++)
			{
				if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ForcedPlayerToTapSpecialAttackButton && landBattkleTutorialManager.ShowTapIconHintForSpecialAttackButtons && i == 0 && tapreminder != null)
				{
					tapreminder.Position = Buttons[i].vLocation + ScrollOnOffset + ButtonCorePosition + new Vector2(0f, SpecialAttackManager.SpecialAttackLerperForAllUI * 400f - 70f);
					tapreminder.DrawTapReminder(pointspritebatch);
				}
				Buttons[i].DrawButtonRenderer(pointspritebatch, ScrollOnOffset + ButtonCorePosition + new Vector2(0f, SpecialAttackManager.SpecialAttackLerperForAllUI * 400f));
			}
		}
		barmananager.DrawBarManager(pointspritebatch, ButtonCorePosition + ScrollOnOffset + new Vector2(0f, SpecialAttackManager.SpecialAttackLerperForAllUI * 400f));
	}
}
