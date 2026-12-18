using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame.RevisedBYFrame;

internal class QMButton
{
	public QuestionMarkButton questionmarkbutton;

	public QMButton()
	{
		Vector2 vLocation = new Vector2(480f, Sengine.ReferenceScreenRes.Y - SceneData.PixelScale * SceneData.FloorHeight);
		vLocation.Y -= 209f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		questionmarkbutton = new QuestionMarkButton();
		questionmarkbutton.vLocation = vLocation;
		questionmarkbutton.vLocation.Y -= 283f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		questionmarkbutton.vLocation.X += 380f;
		questionmarkbutton.scale = 2.5f;
	}

	public void AddKeyboardFocusTargets(Vector2 Offset, List<KeyboardFocusTarget> targets)
	{
		questionmarkbutton.AddKeyboardFocusTarget(Offset, targets);
	}

	public void UpdateQMButton(float DeltaTime, Player player, Vector2 Offset, out bool TouchedQuestion)
	{
		TouchedQuestion = questionmarkbutton.UpdateQuestionMarkButton(player, Offset);
	}

	public void DrawQMButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		questionmarkbutton.DrawQuestionMarkButton(pointspritebatch, Offset);
	}
}
