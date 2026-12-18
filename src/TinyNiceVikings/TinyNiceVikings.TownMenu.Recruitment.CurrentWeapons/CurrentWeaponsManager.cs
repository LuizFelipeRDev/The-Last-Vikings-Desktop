using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons.EquipedWeapons;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.ActiveWeapons;

namespace TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;

internal class CurrentWeaponsManager
{
	public ActiveWeaponsFrame activeweaponsframe;

	private QuestionMarkButton questionmarkbutton;

	public CurrentWeaponsManager(float ParentScale, Player player)
	{
		activeweaponsframe = new ActiveWeaponsFrame(ParentScale, player);
		questionmarkbutton = new QuestionMarkButton();
		if (HeroTextManager.TopOfTextPosition == 0f)
		{
			HeroTextManager.SetTopPosition();
		}
		questionmarkbutton.vLocation = new Vector2(180f, HeroTextManager.TopOfTextPosition - 108f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier);
	}

	internal void AddKeyboardFocusTargets(Vector2 offset, List<KeyboardFocusTarget> targets)
	{
		questionmarkbutton.AddKeyboardFocusTarget(offset, targets);
	}

	public void UpdateWeaponsRackManager(float DeltaTime, Vector2 Offset, TouchInput touchinput, bool IconIsBeingDragged, out TryToAssignWeaponResult tapweaponresult, Player player, WeaponsRackManager weaponsrackmanager, out bool ActivateHint)
	{
		activeweaponsframe.UpdateActiveWeaponsFrame(DeltaTime, Offset, touchinput, IconIsBeingDragged, out tapweaponresult, player, weaponsrackmanager);
		ActivateHint = questionmarkbutton.UpdateQuestionMarkButton(player, Offset);
	}

	public void PreDrawWeaponsRackManager(SpriteBatch pointspritebatch, Vector2 Offset, bool BlockingDragBecauseIconIsBeingDragged)
	{
		activeweaponsframe.PreDrawActiveWeaponsFrame(pointspritebatch, Offset, BlockingDragBecauseIconIsBeingDragged);
	}

	public void DrawWeaponsRackManager(SpriteBatch pointspritebatch, Vector2 Offset, bool BlockingDragBecauseIconIsBeingDragged)
	{
		activeweaponsframe.DrawActiveWeaponsFrame(pointspritebatch, Offset, BlockingDragBecauseIconIsBeingDragged);
		questionmarkbutton.DrawQuestionMarkButton(pointspritebatch, Offset);
	}
}
