using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;

internal class SwapButton : GameObject
{
	internal static float YHeightForRecruitment = -1f;

	private LerpHandler_Float lerper;

	private static int SizeForCollisionBooster = 12;

	private RecruitButtonType buttontype;

	public SwapButton(float ParentScale, bool IsForWeaponShortcut = false, bool IsForHeroes = false)
	{
		buttontype = RecruitButtonType.Recruit;
		if (IsForWeaponShortcut)
		{
			buttontype = RecruitButtonType.Weapons;
		}
		if (IsForHeroes)
		{
			buttontype = RecruitButtonType.Hero;
		}
		scale = 1f;
		lerper = new LerpHandler_Float();
		DrawRect = new Rectangle(400, 60, 70, 59);
		vLocation = new Vector2(318f, 82f) * ParentScale;
		vLocation.Y = Sengine.ReferenceScreenRes.Y - 19f * ParentScale;
		vLocation.Y -= 170f * ParentScale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		if (buttontype == RecruitButtonType.Recruit)
		{
			DrawRect.Y = 0;
			vLocation.Y += (float)DrawRect.Height * scale * Sengine.ScreenRatioUpwardsMultiplier.Y + 15f;
			YHeightForRecruitment = vLocation.Y;
		}
		else if (buttontype == RecruitButtonType.Hero)
		{
			DrawRect.X = 323;
			DrawRect.Y = 32;
			vLocation.Y += (float)DrawRect.Height * scale * 2f * Sengine.ScreenRatioUpwardsMultiplier.Y + 30f;
		}
	}

	public void initializeonNewScreen()
	{
		lerper.SetLerp(SetStartingSize: true, 256f, 0f, 3f);
	}

	public void LerpOffFinalExit()
	{
		lerper.SetLerp(SetStartingSize: true, 0f, 256f, 3f);
	}

	internal bool IsFullyShown => lerper.Value == 0f;

	internal void AddKeyboardFocusTargets(System.Collections.Generic.List<KeyboardFocusTarget> targets)
	{
		if (!IsFullyShown)
		{
			return;
		}
		Vector2 topLeft = vLocation - new Vector2(10f, 0f);
		Vector2 size = new Vector2((float)DrawRect.Width + 13f, (float)DrawRect.Height * Sengine.ScreenRatioUpwardsMultiplier.Y) * scale;
		Vector2 center = topLeft + size * 0.5f;
		targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.MakeScreenRect(center, size), center, useReleaseTap: true, useMultiTouchTap: false));
	}

	public bool UpdateSwapButton(Vector2 Offset, Player player, float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		bool result = false;
		if (Offset.X == 0f && player.player.touchinput.ReleaseTapArray[0].X >= 0f)
		{
			result = MathStuff.CheckPointCollision(CollisionFromCentre: false, vLocation - new Vector2(10f, 0f), scale, DrawRect.Width + 13, (float)DrawRect.Height * Sengine.ScreenRatioUpwardsMultiplier.Y, player.player.touchinput.ReleaseTapArray[0]);
		}
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipWeapon || TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle)
		{
			result = false;
		}
		return result;
	}

	public void DrawSwapButton(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.UISheetTwo, new Vector2(lerper.Value, 0f));
	}
}
