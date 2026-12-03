using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons.EquipedWeapons;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.ActiveWeapons;

internal class ActiveWeaponsFrame : GameObject
{
	private PowerSummary powersummary;

	private LerpHandler_Float lerper;

	private bool ResetIconsNextFrameAfterMerge;

	public ActiveWeaponIconsManager activeweaponmanager;

	public ActiveWeaponsFrame(float ParentScale, Player player)
	{
		lerper = new LerpHandler_Float();
		powersummary = new PowerSummary(ParentScale, player);
		activeweaponmanager = new ActiveWeaponIconsManager(player);
	}

	public void UpdateActiveWeaponsFrame(float DeltaTime, Vector2 Offset, TouchInput touchinput, bool IconIsBeingDragged, out TryToAssignWeaponResult tapweaponresult, Player player, WeaponsRackManager weaponsrackmanager)
	{
		if (Game1.nextgamestate == GameState.MergeResultRevealSetUp)
		{
			player.player.touchinput.EmptyTouchInput();
			ResetIconsNextFrameAfterMerge = true;
		}
		else if (ResetIconsNextFrameAfterMerge)
		{
			activeweaponmanager.ResetIcons(player);
			ActiveWeaponIconsManager.ResetPowerBars = true;
			ResetIconsNextFrameAfterMerge = false;
		}
		if (ActiveWeaponIconsManager.ResetPowerBars)
		{
			powersummary.NewWeaponAssigned(player);
			ActiveWeaponIconsManager.ResetPowerBars = false;
		}
		powersummary.UpdatePowerSummary(DeltaTime);
		bool ResetIconsNow = false;
		activeweaponmanager.UpdateActiveWeaponIconsManager(DeltaTime, Offset, touchinput, IconIsBeingDragged, out tapweaponresult, player, weaponsrackmanager, out ResetIconsNow);
		if (ResetIconsNow)
		{
			activeweaponmanager.ResetIcons(player);
			player.SaveThisPlayer();
		}
	}

	public void PreDrawActiveWeaponsFrame(SpriteBatch pointspritebatch, Vector2 Offset, bool BlockingDragBecauseIconIsBeingDragged)
	{
		powersummary.PreDrawPowerSummary(pointspritebatch, Offset);
		activeweaponmanager.DrawActiveWeaponIconsManager(pointspritebatch, Offset, BlockingDragBecauseIconIsBeingDragged);
	}

	public void DrawActiveWeaponsFrame(SpriteBatch pointspritebatch, Vector2 Offset, bool BlockingDragBecauseIconIsBeingDragged)
	{
		powersummary.DrawPowerSummary(pointspritebatch, Offset);
		activeweaponmanager.DrawActiveWeaponIconsManager(pointspritebatch, Offset, BlockingDragBecauseIconIsBeingDragged);
	}
}
