using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.RowBar;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.Game.RowBar.DrawableBar;
using TinyNiceVikings.TownMenu.TextBoxBuutons;

namespace TinyNiceVikings.Game.Tutorial;

internal class HoldTheButtonTutorial
{
	private TapReminder tapreminder;

	private bool IsACtive;

	private static bool HasAllowedFirstBarToSpawn;

	private ValkyrieWithTextBox valkyriewithtextbox;

	private float Timer;

	private static bool PlayerHasReachedObjective1;

	public HoldTheButtonTutorial()
	{
		Timer = 0f;
		tapreminder = new TapReminder(_IsHold: true);
		HasAllowedFirstBarToSpawn = false;
		IsACtive = false;
		valkyriewithtextbox = new ValkyrieWithTextBox(TutorialText.GetTutorialText_HoldTheButton(), new Vector2(1200f, -100f), new Vector2(700f, 300f), SpeechDirection.LEFT, Vector2.Zero);
		valkyriewithtextbox.BlockUpdate = true;
		PlayerHasReachedObjective1 = false;
	}

	public void UpdateHoldTheButtonTutorial(ref float DeltaTime, RowBarManager rowbuttonmanager, ingame_BoatManager ingameboatmanager, Player player)
	{
		if (Timer < 0.6f)
		{
			Timer += DeltaTime;
			if (Timer >= 0.6f)
			{
				valkyriewithtextbox.BlockUpdate = false;
			}
		}
		IsACtive = false;
		if (valkyriewithtextbox.UpdateValkyrieWithTextBox(DeltaTime))
		{
			GameTutorialChecker.DeactivateTutorial(player);
		}
		if (rowbuttonmanager.barbackground.CanFillBar && rowbuttonmanager.rowbaroffsetcontreoller.OffsetForBar.Y == 0f)
		{
			tapreminder.UpdateSCreenSpaceTapReminder(DeltaTime, rowbuttonmanager.rowbutton.vLocation + new Vector2(0f, -100f));
			if (rowbuttonmanager.rowbutton.ButtonIsHeld)
			{
				IsACtive = false;
			}
			else
			{
				IsACtive = true;
				DeltaTime = 0f;
			}
		}
		if (PlayerHasReachedObjective1)
		{
			valkyriewithtextbox.FlyOff();
			return;
		}
		if (Sengine.WorldOriginandScale.X > 2500f)
		{
			ingameboatmanager.ingameboatpositioncontroller.velocity *= 0.99f;
		}
		if (Sengine.WorldOriginandScale.X > 3000f)
		{
			ingameboatmanager.ingameboatpositioncontroller.velocity = 0f;
		}
	}

	internal static bool CheckPlayerCanStartNewBar()
	{
		bool result = true;
		if (GameTutorialChecker.TutorialIsActive)
		{
			if (GameTutorialChecker.GameTutorialState == GameTutorialState.TeachRowing)
			{
				if (HasAllowedFirstBarToSpawn)
				{
					result = false;
				}
				else
				{
					HasAllowedFirstBarToSpawn = true;
				}
			}
			result = true;
		}
		return result;
	}

	internal static void CheckCanReleaseButton(ref bool ButtonUntouched, BarBackground barbackground, float SweepBarXOffset, Player player)
	{
		if (barbackground.CompleteRow(SweepBarXOffset, out var _, player) != TargetZone.Miss)
		{
			PlayerHasReachedObjective1 = true;
		}
		else
		{
			ButtonUntouched = false;
		}
	}

	public void DrawHoldTheButtonTutorial(SpriteBatch pointspritebatch)
	{
		if (IsACtive)
		{
			tapreminder.DrawTapReminder(pointspritebatch);
		}
		valkyriewithtextbox.DrawValkyrieWithTextBox(pointspritebatch);
	}
}
