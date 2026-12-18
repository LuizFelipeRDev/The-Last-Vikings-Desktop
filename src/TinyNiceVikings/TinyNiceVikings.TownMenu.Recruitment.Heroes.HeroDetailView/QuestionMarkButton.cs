using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;

internal class QuestionMarkButton : GameObject
{
	public QuestionMarkButton()
	{
		bActive = true;
		scale = 2f;
		DrawRect = new Rectangle(105, 104, 9, 9);
		SetDrawOriginToCentre();
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipWeapon || TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle)
		{
			bActive = false;
		}
	}

	internal void AddKeyboardFocusTarget(Vector2 Offset, List<KeyboardFocusTarget> targets)
	{
		if (!bActive || Offset.X != 0f)
		{
			return;
		}
		Vector2 center = Offset + vLocation;
		Vector2 size = new Vector2((DrawRect.Width + 7) * 3f, (DrawRect.Height + 7) * 3f);
		targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.MakeScreenRect(center, size), center, useReleaseTap: false, useMultiTouchTap: true));
	}

	public bool UpdateQuestionMarkButton(Player player, Vector2 Offset)
	{
		bool result = false;
		if (Offset.X == 0f && bActive && player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			result = MathStuff.CheckPointCollision(CollisionFromCentre: true, Offset + vLocation, 3f, DrawRect.Width + 7, DrawRect.Height + 7, player.player.touchinput.MultiTouchTapArray[0]);
		}
		return result;
	}

	public void DrawQuestionMarkButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (bActive)
		{
			Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		}
	}
}
