using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine.Localization;
using TinyNiceVikings.Game.AttackButton;
using TinyNiceVikings.TownMenu.TextBoxBuutons;

namespace TinyNiceVikings.Game.Tutorial.TeachShooting;

internal class TeachShootingManager
{
	private bool Active;

	internal static bool TargetIsOnScreen;

	internal static bool FireNow;

	private ValkyrieWithTextBox flyingvalaktrie;

	private float Timer;

	private bool TutorialIsComplete;

	internal static bool AllowFiring;

	private TapReminder tapreminder;

	private bool DrawHint;

	public TeachShootingManager()
	{
		DrawHint = false;
		TutorialIsComplete = false;
		FireNow = false;
		AllowFiring = false;
		Active = false;
		TargetIsOnScreen = false;
		flyingvalaktrie = new ValkyrieWithTextBox(Localization.GetText(307), new Vector2(-200f, -100f), new Vector2(100f, 300f), SpeechDirection.RIGHT, new Vector2(100f, 10f));
		tapreminder = new TapReminder();
	}

	public void UpdateTeachShootingManager(ref float DeltaTime, AttackButtonManager attackbuttonmanager, Player player)
	{
		if (Active)
		{
			bool flag = flyingvalaktrie.UpdateValkyrieWithTextBox(DeltaTime);
			if (TutorialIsComplete && flag)
			{
				GameTutorialChecker.DeactivateTutorial(player);
			}
		}
		if (TargetIsOnScreen && !TutorialIsComplete)
		{
			AllowFiring = true;
			if (FireNow && !TutorialIsComplete)
			{
				TutorialIsComplete = true;
				flyingvalaktrie.FlyOff();
				FireNow = false;
			}
			if (Timer < 0.3f)
			{
				Timer += DeltaTime;
				return;
			}
			DrawHint = true;
			tapreminder.UpdateSCreenSpaceTapReminder(DeltaTime, attackbuttonmanager.attackbutton.vLocation + new Vector2(0f, -55f));
			Active = true;
			DeltaTime = 0f;
		}
		else
		{
			AllowFiring = false;
			FireNow = false;
		}
	}

	public void DrawTeachShootingManager(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			flyingvalaktrie.DrawValkyrieWithTextBox(pointspritebatch);
			if (DrawHint)
			{
				tapreminder.DrawTapReminder(pointspritebatch);
			}
		}
	}
}
