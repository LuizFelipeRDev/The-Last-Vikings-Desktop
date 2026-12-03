using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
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
