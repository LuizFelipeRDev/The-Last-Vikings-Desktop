using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.HeroInfo.HeroSpecials;
using TinyNiceVikings.TownMenu.MapViewer.Icons;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

internal class HeroIcon
{
	public Vector2 vLocation;

	private HeroPortrait heroportrait;

	public HeroIconFrame iconframe;

	private HeroIconStarContainer herostarcontainer;

	public HEROTYPE herotype;

	public bool Selected;

	private bool IsForBeachBattle;

	private bool HeroHasBeenUnlocked;

	private bool IsCurrentlyAGhost;

	private NewRelicReveal newrelicreveal;

	private bool ShowingIsNew;

	private bool ShowingNewHeroFoundReveal;

	private bool IsRevealView;

	public bool ShowingLevelUp;

	private NewWeaponFoundIcon CanLevelUpIcon;

	public bool IsNewHero;

	private NewWeaponFoundIcon IsNewHeroIcon;

	public bool SHowingSelectedStatus;

	public HeroSelectedStatus selectedstatusicon;

	private bool isAtFullLevel_CanNotLevelEverAgain;

	private bool DrawXPLevel;

	private int CurrentXPSubLevel;

	public bool CanBeEvolved;

	private bool IsForPVPArmy_andIsUnnasigned;

	public bool UseMaxBoatSeatForTextDraw;

	private LandBattleSkillIcon skillicon;

	private bool IsDrawingSkillIcon;

	private bool IsLocked;

	private bool IsSiegeTowerView;

	public HeroIcon(HEROTYPE _herotype, Player player, bool _IsForBeachBattle = false, bool _IsRevealView = false, bool IsReadyToLevelUp = false, EVOLUTIONTYPE evotype = EVOLUTIONTYPE.None, bool ScaleDownForUltraWide = false)
	{
		IsRevealView = _IsRevealView;
		UseMaxBoatSeatForTextDraw = false;
		IsForBeachBattle = _IsForBeachBattle;
		Selected = false;
		herotype = _herotype;
		heroportrait = new HeroPortrait(herotype, evotype);
		CanBeEvolved = false;
		IsLocked = player.herostatusinfo.herostatuses[(int)_herotype].Getherocollectedstatus() == HeroCollectedState.NeverBeenFound;
		iconframe = new HeroIconFrame(evotype, ScaleDownForUltraWide);
		SetUp(_herotype, player, _IsForBeachBattle, _IsRevealView, IsReadyToLevelUp);
		IsDrawingSkillIcon = false;
	}

	public void SetUpForSiegeTowerSkill(bool IsSkillSlot)
	{
		if (!IsSkillSlot)
		{
			iconframe.SetAlpha(0.5f);
			iconframe.SetAllColours(iconframe.fTargetRed * 0.5f, iconframe.fTargetGreen * 0.5f, iconframe.fTargetBlue * 0.5f);
			if (IsDrawingSkillIcon)
			{
				skillicon.SetAllColours(0.5f, 0.5f, 0.5f);
			}
		}
		else
		{
			iconframe.SetUpForPower();
		}
	}

	public void SetUpForSiegeTowerView()
	{
		IsSiegeTowerView = true;
		ShowingIsNew = false;
		SHowingSelectedStatus = false;
		if (IsLocked)
		{
			return;
		}
		HeroInfoPack heroInfo = HeroData.GetHeroInfo(herotype);
		for (int i = 0; i < heroInfo.heroskills.Count; i++)
		{
			if (HeroSpecialsLandBattle.IsThisHeroSkillALandBattleSkill(heroInfo.heroskills[i].heroskill) && !IsDrawingSkillIcon && heroInfo.heroskills[i].heroskill != HEROSKILL.LightningSpecialAttack_LB && heroInfo.heroskills[i].heroskill != HEROSKILL.VikingRespawn__VIKINGPARTICLES_LB && heroInfo.heroskills[i].heroskill != HEROSKILL.GodOfWealthbetterGoldLootDrop && heroInfo.heroskills[i].heroskill != HEROSKILL.GodOfArmies_AddPercentageToRecruits_LB && heroInfo.heroskills[i].heroskill != HEROSKILL.EarnPercentMoreResources_LB && !HeroSpecialsLandBattle.IsThisHeroSkillPassiveLandBattle(heroInfo.heroskills[i].heroskill))
			{
				skillicon = new LandBattleSkillIcon(heroInfo.heroskills[i].heroskill);
				IsDrawingSkillIcon = true;
			}
		}
	}

	public HeroIcon(bool _IsForPVPArmy_andIsUnnasigned, bool ScaleDownForUltraWide = false)
	{
		iconframe = new HeroIconFrame(EVOLUTIONTYPE.None, ScaleDownForUltraWide);
		IsForPVPArmy_andIsUnnasigned = _IsForPVPArmy_andIsUnnasigned;
	}

	public void SetAboveMaxSeats()
	{
		UseMaxBoatSeatForTextDraw = true;
		if (heroportrait != null)
		{
			heroportrait.fAlpha = 0.3f;
		}
	}

	public void DeactivateFloatingOverlays()
	{
		ShowingNewHeroFoundReveal = false;
		ShowingLevelUp = false;
		ShowingIsNew = false;
	}

	public void SetUp(HEROTYPE _herotype, Player player, bool _IsForBeachBattle = false, bool _IsRevealView = false, bool IsReadyToLevelUp = false)
	{
		ShowingNewHeroFoundReveal = false;
		ShowingLevelUp = false;
		ShowingIsNew = false;
		DrawXPLevel = false;
		isAtFullLevel_CanNotLevelEverAgain = false;
		if (player.herostatusinfo.herostatuses[(int)_herotype].Getherocollectedstatus() != HeroCollectedState.NeverBeenFound && player.herostatusinfo.herostatuses[(int)_herotype].Getherocollectedstatus() != HeroCollectedState.FoundWaitingForTransfer)
		{
			HeroHasBeenUnlocked = true;
			DrawXPLevel = true;
			CurrentXPSubLevel = player.herostatusinfo.herostatuses[(int)_herotype].SubAssencion_XPLevel + 1;
			if (player.herostatusinfo.herostatuses[(int)_herotype].GetAsscensionLevel() >= HeroData.MaximumHeroLevel_StartsAtZero)
			{
				isAtFullLevel_CanNotLevelEverAgain = true;
			}
		}
		if (player.herostatusinfo.herostatuses[(int)_herotype].Getherocollectedstatus() == HeroCollectedState.FoundAndDead || player.herostatusinfo.herostatuses[(int)_herotype].Getherocollectedstatus() == HeroCollectedState.WaitingForReincarnationAfterRefinding)
		{
			IsCurrentlyAGhost = true;
		}
		if (player.herostatusinfo.herostatuses[(int)_herotype].Getherocollectedstatus() == HeroCollectedState.FoundWaitingForTransfer && IsRevealView)
		{
			HeroHasBeenUnlocked = false;
			ShowingNewHeroFoundReveal = true;
		}
		if (!HeroHasBeenUnlocked && !IsForBeachBattle)
		{
			heroportrait.SetLocked();
		}
		else if (IsCurrentlyAGhost)
		{
			heroportrait.SetToGhost();
		}
		herostarcontainer = new HeroIconStarContainer(player, herotype, HeroHasBeenUnlocked);
		if (ShowingNewHeroFoundReveal)
		{
			newrelicreveal = new NewRelicReveal(heroportrait);
		}
		if (IsReadyToLevelUp)
		{
			ShowingLevelUp = true;
			CanLevelUpIcon = new NewWeaponFoundIcon(ICONTYPE.HeroIsReadyToLevelUp);
		}
		if (player.herostatusinfo.herostatuses[(int)_herotype].IsNew)
		{
			ShowingIsNew = true;
			IsNewHeroIcon = new NewWeaponFoundIcon(ICONTYPE.NewHero);
		}
		if (IsSiegeTowerView)
		{
			return;
		}
		SHowingSelectedStatus = false;
		if (_herotype == (HEROTYPE)player.herostatusinfo.PrimarySelectedHeroID)
		{
			SetAsSelectedPrimaryHero();
		}
		for (int i = 0; i < player.herostatusinfo.HeroesForPVP.Count; i++)
		{
			if (player.herostatusinfo.HeroesForPVP[i] > -1 && _herotype == (HEROTYPE)player.herostatusinfo.HeroesForPVP[i])
			{
				if (selectedstatusicon == null)
				{
					selectedstatusicon = new HeroSelectedStatus();
				}
				SHowingSelectedStatus = true;
				selectedstatusicon.SetForPVPPlayerSelected();
			}
		}
	}

	public void AdditionSetUpForPVPArmyAssignmentScreen()
	{
		if (SHowingSelectedStatus)
		{
			heroportrait.SetAlpha(0.25f);
		}
		else
		{
			heroportrait.SetAlpha(1f);
		}
		ShowingIsNew = false;
		ShowingLevelUp = false;
	}

	public void SetAsSelectedPrimaryHero(bool IsSelect = true)
	{
		if (IsSelect)
		{
			SHowingSelectedStatus = true;
			selectedstatusicon = new HeroSelectedStatus();
			selectedstatusicon.SetForSinglePlayerSelected();
		}
		else if (selectedstatusicon != null)
		{
			if (selectedstatusicon.ShowingMultiPlayer)
			{
				selectedstatusicon.ShowingSinglePlayer = false;
			}
			else
			{
				SHowingSelectedStatus = false;
			}
		}
		else
		{
			SHowingSelectedStatus = false;
		}
	}

	public bool UpdateHeroIcon(Vector2 Offset, TouchInput touchinput, float DeltaTime, bool TouchIsInFrame)
	{
		if (!IsForPVPArmy_andIsUnnasigned)
		{
			herostarcontainer.UpdateHeroStars();
			heroportrait.UpdateHeroPortrait(DeltaTime);
		}
		bool flag = false;
		if (TouchIsInFrame && touchinput.ReleaseTapArray[0].X >= 0f)
		{
			flag = MathStuff.CheckPointCollision(CollisionFromCentre: true, Offset + vLocation, iconframe.scale, iconframe.DrawRect.Width, iconframe.DrawRect.Height, touchinput.ReleaseTapArray[0]);
		}
		if (flag)
		{
			SelectNow();
		}
		iconframe.UpdateHeroIconFrame(DeltaTime);
		if (ShowingLevelUp)
		{
			CanLevelUpIcon.UpdateNewWeaponFoundIcon(DeltaTime);
		}
		if (ShowingIsNew)
		{
			IsNewHeroIcon.UpdateNewWeaponFoundIcon(DeltaTime);
		}
		if (UseMaxBoatSeatForTextDraw && heroportrait != null)
		{
			heroportrait.fAlpha = 0.7f;
		}
		return flag;
	}

	public void CheckEvolutionStatus(EVOLUTIONTYPE evoutiontype)
	{
		iconframe.SetEvolution(evoutiontype);
		heroportrait.CheckEvolutionStatusOfResetIcons(evoutiontype);
	}

	public void SelectNow()
	{
		iconframe.Select();
		Selected = true;
	}

	public void CancelIsNew()
	{
		ShowingIsNew = false;
	}

	public void UpdateForReveal(float DeltaTime)
	{
		if (ShowingIsNew)
		{
			IsNewHeroIcon.UpdateNewWeaponFoundIcon(DeltaTime);
		}
		else if (ShowingLevelUp)
		{
			CanLevelUpIcon.UpdateNewWeaponFoundIcon(DeltaTime);
		}
		if (ShowingNewHeroFoundReveal)
		{
			newrelicreveal.UpdateNewRelicReveal(DeltaTime);
		}
	}

	public void Deselect()
	{
		if (Selected)
		{
			Selected = false;
			iconframe.Deselect();
		}
	}

	public void DrawHeroIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset += vLocation;
		iconframe.DrawHeroIconFrame(pointspritebatch, Offset);
		if (IsForPVPArmy_andIsUnnasigned)
		{
			return;
		}
		heroportrait.DrawHeroPortrait(pointspritebatch, Offset);
		herostarcontainer.DrawHeroStars(pointspritebatch, Offset);
		if (ShowingIsNew)
		{
			IsNewHeroIcon.DrawNewWeaponFoundIcon(pointspritebatch, Offset);
		}
		else if (IsDrawingSkillIcon)
		{
			skillicon.DrawSkillIcon(Offset, pointspritebatch);
		}
		else if (ShowingLevelUp && !isAtFullLevel_CanNotLevelEverAgain)
		{
			CanLevelUpIcon.DrawNewWeaponFoundIcon(pointspritebatch, Offset);
		}
		if (SHowingSelectedStatus)
		{
			selectedstatusicon.DrawHeroSelectedStatus(pointspritebatch, Offset);
		}
		if (DrawXPLevel)
		{
			string stringToDraw = "Lv " + CurrentXPSubLevel;
			if (UseMaxBoatSeatForTextDraw)
			{
				stringToDraw = "Buy Seat";
			}
			if (isAtFullLevel_CanNotLevelEverAgain)
			{
				stringToDraw = "max";
			}
			TextFunctions.DrawTextWithDropShadow(stringToDraw, 2f, new Vector2(-43f, -43f * Sengine.ScreenRatioUpwardsMultiplier.Y) + Offset, Color.White, 0.6f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
	}

	public void PostDrawHeroIconForReveal(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset += vLocation;
		if (ShowingNewHeroFoundReveal)
		{
			newrelicreveal.DrawNewRelicReveal(pointspritebatch, Offset, AssetContainer.PeopleSheet, IsGreen: false);
		}
	}
}
