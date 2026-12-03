using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.Army;
using TinyNiceVikings.TownMenu.Recruitment.Recruitment.RecruitDetailView;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;

namespace TinyNiceVikings.TownMenu.Recruitment.Recruitment;

internal class RecruitmentManager
{
	private RecruitmentPanel recruitmentpanel;

	private SwapButton swapToWeaponsbutton;

	private SwapButton swapToHeroesbutton;

	private LerpHandler_Float lerper;

	private Vector2 CurrentOffset;

	public bool IsExiting;

	private RecDetailViewManager recruitmentdetailviewmanager;

	public RecruitmentManager(float ParentScale, Player player, bool IsFirstRun)
	{
		recruitmentpanel = new RecruitmentPanel(ParentScale, player);
		swapToWeaponsbutton = new SwapButton(ParentScale, IsForWeaponShortcut: true);
		swapToHeroesbutton = new SwapButton(ParentScale, IsForWeaponShortcut: false, IsForHeroes: true);
		lerper = new LerpHandler_Float();
		float num = (float)recruitmentpanel.DrawRect.Width * recruitmentpanel.scale;
		num *= 0.5f;
		num += Sengine.ReferenceScreenRes.X * 0.5f;
		num -= Sengine.ReferenceScreenRes.X - recruitmentpanel.vLocation.X;
		lerper.SetLerp(SetStartingSize: true, 0f, 0f - num, 3f);
		IsExiting = false;
		if (IsFirstRun)
		{
			SetUpForFirstScreenAccess();
		}
		recruitmentdetailviewmanager = new RecDetailViewManager(player);
	}

	public void SetUpForFirstScreenAccess()
	{
		swapToWeaponsbutton.initializeonNewScreen();
		swapToHeroesbutton.initializeonNewScreen();
	}

	public bool UpdateRecruitmentManager(float DeltaTime, Player player, Vector2 MasterOffset, TownArmyManager townarmymanager, PopOutVikingManager popoutvikingmanager)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		CurrentOffset = new Vector2(Math.Min(lerper.Value, 0f), 0f);
		recruitmentpanel.UpdateRecruitmentPanel(DeltaTime, player, MasterOffset + CurrentOffset, townarmymanager, popoutvikingmanager);
		bool flag = swapToWeaponsbutton.UpdateSwapButton(Vector2.Zero, player, DeltaTime);
		bool flag2 = swapToHeroesbutton.UpdateSwapButton(Vector2.Zero, player, DeltaTime);
		recruitmentdetailviewmanager.UpdateRecDetailViewManager(DeltaTime);
		if ((flag || flag2) && !IsExiting)
		{
			if (flag)
			{
				RecruitmentOverlayManager.nextrecruitscreentype = RecruitButtonType.Weapons;
			}
			else
			{
				RecruitmentOverlayManager.nextrecruitscreentype = RecruitButtonType.Hero;
			}
			recruitmentdetailviewmanager.Exit();
			IsExiting = true;
			lerper.SetLerp(SetStartingSize: false, 0f, 1024f, 3f, ForceResetSpeed: true);
		}
		if (IsExiting && lerper.Value >= 0f)
		{
			result = true;
		}
		return result;
	}

	public void PlayerIniatedExitBackToTown()
	{
		swapToWeaponsbutton.LerpOffFinalExit();
		swapToHeroesbutton.LerpOffFinalExit();
	}

	public void PreDrawRecruitmentManager(SpriteBatch pointspritebatch, Vector2 MasterOffset)
	{
	}

	public void DrawRecruitmentManager(SpriteBatch pointspritebatch, Vector2 MasterOffset, Player player)
	{
		recruitmentpanel.DrawRecruitmentPanel(pointspritebatch, MasterOffset + CurrentOffset + new Vector2(30f, 0f), player);
		recruitmentdetailviewmanager.DrawRecDetailViewManager(pointspritebatch, MasterOffset);
		swapToWeaponsbutton.DrawSwapButton(pointspritebatch);
		swapToHeroesbutton.DrawSwapButton(pointspritebatch);
	}
}
