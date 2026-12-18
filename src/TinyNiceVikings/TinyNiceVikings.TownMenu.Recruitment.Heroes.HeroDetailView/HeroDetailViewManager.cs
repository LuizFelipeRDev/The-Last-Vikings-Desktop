using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroButtons;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;

internal class HeroDetailViewManager
{
	public HeroDetailViewFrame detailviewframe;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	private QuestionMarkButton questionmarkbutton;

	public HeroDetailViewManager(float ParentScale, Player player)
	{
		HeroTextManager.SetTopPosition();
		detailviewframe = new HeroDetailViewFrame(ParentScale, player);
		lerper = new LerpHandler_Float();
		LerpOn();
		questionmarkbutton = new QuestionMarkButton();
		questionmarkbutton.vLocation = new Vector2(180f, HeroTextManager.TopOfTextPosition - 108f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier);
	}

	internal float DetailViewDrag => detailviewframe.herotextmangr.herotextdragcontroller.CurrentOffset.Y;

	internal void AddKeyboardFocusTargets(System.Collections.Generic.List<KeyboardFocusTarget> targets)
	{
		questionmarkbutton.AddKeyboardFocusTarget(Offset, targets);
	}

	public void LerpOn(bool LerpOff = false)
	{
		if (LerpOff)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, -512f, 3f, ForceResetSpeed: true);
		}
		else
		{
			lerper.SetLerp(SetStartingSize: true, -512f, 0f, 3f, ForceResetSpeed: true);
		}
		Offset = new Vector2(lerper.Value, 0f);
	}

	public bool UpdateDetailViewManager(float DeltaTime, HEROTYPE herotypetapped, Player player, Vector2 MainOffset, float ExtraFromButtonsForDetailView)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(lerper.Value, 0f);
		detailviewframe.UpdateDetailViewFrame(DeltaTime, player, MainOffset + Offset);
		if (herotypetapped != HEROTYPE.None)
		{
			detailviewframe.SelectNewHero(herotypetapped, player, ExtraFromButtonsForDetailView);
		}
		if (player.player.touchinput.ReleaseTapArray[0].X < 200f)
		{
			player.player.touchinput.ReleaseTapArray[0] = new Vector2(-1000f, -1000f);
		}
		return questionmarkbutton.UpdateQuestionMarkButton(player, Offset);
	}

	public void PreDrawDetailViewManager(SpriteBatch pointspritebatch, Vector2 MainOffset, HeroSelectButtonManager herobuttons)
	{
		detailviewframe.PreDrawDetailViewFrame(pointspritebatch, MainOffset + Offset, herobuttons);
	}

	public void DrawDetailViewManager(SpriteBatch pointspritebatch, Vector2 MainOffset)
	{
		detailviewframe.DrawDetailViewFrame(pointspritebatch, MainOffset + Offset);
		questionmarkbutton.DrawQuestionMarkButton(pointspritebatch, MainOffset + Offset);
	}
}
