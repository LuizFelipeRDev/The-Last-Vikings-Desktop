using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

namespace TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen.BoatAssignmentDisplay.AvaliableHerosGrid;

internal class AvailableHeroesManager
{
	private HeroIconManager heroiconmanager;

	private AvailableHeroesBackFrame frameBG;

	private Vector2 Origin;

	private FrameFront framefront;

	private Vector2 DragOffset;

	private float MaxDrag;

	public bool IsDraggigVerticlaly;

	public AvailableHeroesManager(Player player, bool IsForBoat, ref HSData hsdata, bool IsForLandBattleSiegeTower)
	{
		IsDraggigVerticlaly = false;
		frameBG = new AvailableHeroesBackFrame();
		Origin = new Vector2(183f, 10f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		heroiconmanager = new HeroIconManager(player, 3f, _IsForReveal: false, ref hsdata, out var _, out var _, _IsForHeroPartyPVPAssignment: true, IsForLandBattleSiegeTower);
		framefront = new FrameFront();
		MaxDrag = Math.Max(0f, heroiconmanager.FullheightOfAllIcons - 500f * Sengine.ScreenRationReductionMultiplier.Y);
	}

	public void ResetIcons(Player player)
	{
		heroiconmanager.ResetHeroIcons(player, ResetForPVPArmyAssignment: true);
	}

	public HEROTYPE UpdateAvailableHeroesManager(Player player, float DeltaTime, bool CanDragHorizontally, bool IsDraggingHorizontally, HSData hsdata)
	{
		bool touchIsInFrame = true;
		if (player.player.touchinput.ReleaseTapArray[0].Y > 600f)
		{
			touchIsInFrame = false;
		}
		if (!CanDragHorizontally)
		{
			IsDraggigVerticlaly = true;
		}
		else if (!IsDraggigVerticlaly && !IsDraggingHorizontally && player.player.touchinput.DragActive && player.player.touchinput.TouchStartLocation.Y < 600f && Math.Abs(player.player.touchinput.DragVector.Y) > 5f)
		{
			IsDraggigVerticlaly = true;
		}
		if (IsDraggigVerticlaly)
		{
			DragOffset.Y += SpringDrag.UpdateSpringyDrag(player.player.touchinput.DragActive, player.player.touchinput.DragVectorThisFrame.Y, 100f, 0f - MaxDrag, 0f, DragOffset.Y);
		}
		if (!player.player.touchinput.DragActive)
		{
			IsDraggigVerticlaly = false;
		}
		heroiconmanager.UpdateHeroIconManager(player.player.touchinput, Origin + DragOffset, DeltaTime, touchIsInFrame, hsdata, out var PressedThisHeroType, player);
		return PressedThisHeroType;
	}

	public void DrawAvailableHeroesManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		frameBG.DrawAvailableHeroesBackFrame(pointspritebatch, Offset);
		heroiconmanager.DrawHeroIconManager(pointspritebatch, Origin + DragOffset + Offset);
		framefront.DrawFrameFront(pointspritebatch, Offset);
	}
}
