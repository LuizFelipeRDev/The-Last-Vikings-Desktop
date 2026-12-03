using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Lerp;
using TinyNiceVikings.Game.RowBar.Balancing;

namespace TinyNiceVikings.Game.Tutorial.TeachReloading;

internal class TeachReloadingManager
{
	private ValkyrieWithTextBox valkyriewithtextbox;

	private GameObject IconForArrow;

	private LerpHandler_Float lerper;

	private PopLerper poplerp;

	private bool Exiting;

	private int TextCounter;

	public TeachReloadingManager()
	{
		TextCounter = 0;
		DoText();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 0f, -1024f, 3f);
		poplerp = new PopLerper();
		IconForArrow = new GameObject();
		IconForArrow.DrawRect = RowBarData.GetTargetZoneIconRect(TargetZone.Arrows);
		IconForArrow.vLocation = new Vector2(512f, 400f);
		Exiting = false;
	}

	private void DoText()
	{
		if (TextCounter == 0)
		{
			valkyriewithtextbox = new ValkyrieWithTextBox(TutorialText.GetReloadText(TextCounter), new Vector2(1200f, -100f), new Vector2(700f, 300f), SpeechDirection.LEFT, Vector2.Zero);
		}
		else
		{
			valkyriewithtextbox.SetNewText(TutorialText.GetReloadText(TextCounter), SpeechDirection.LEFT);
		}
		TextCounter++;
	}

	public void UpdateTeachReloadingManager(ref float DeltaTime, Player player)
	{
		bool flag = valkyriewithtextbox.UpdateValkyrieWithTextBox(DeltaTime);
		poplerp.OnUpdate(DeltaTime);
		IconForArrow.scale = poplerp.CurrentValue * 6f;
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f && TextCounter == 1)
		{
			DoText();
		}
		if (Exiting)
		{
			lerper.UpdateLerpHandler(DeltaTime);
		}
		if (flag)
		{
			GameTutorialChecker.DeactivateTutorial(player);
			GameTutorialChecker.GameTutorialState = GameTutorialState.None;
		}
		if (TextCounter <= 1)
		{
			DeltaTime = 0f;
			player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
		}
	}

	public void SpecialUpdate(ref float DeltaTime, Player player, ref TargetZone targetzonebarlandedon)
	{
		if (targetzonebarlandedon == TargetZone.Arrows && !Exiting)
		{
			Exiting = true;
			valkyriewithtextbox.FlyOff();
		}
		else
		{
			targetzonebarlandedon = TargetZone.None;
		}
		DeltaTime = 0f;
		player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
	}

	public void DrawTeachReloadingManager(SpriteBatch pointspritebatch)
	{
		valkyriewithtextbox.DrawValkyrieWithTextBox(pointspritebatch);
		IconForArrow.Draw(pointspritebatch, AssetContainer.UISheet);
	}
}
