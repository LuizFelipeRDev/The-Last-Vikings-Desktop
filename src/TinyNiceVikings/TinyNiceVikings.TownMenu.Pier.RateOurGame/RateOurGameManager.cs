using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;
using TinyNiceVikings.VikingCharacters.VillagePeople.PierGuy;

namespace TinyNiceVikings.TownMenu.Pier.RateOurGame;

internal class RateOurGameManager
{
	private RateOurGamePanel ratepanel;

	private bool PanelActive;

	private int TextIndex;

	private RateOurGamesSpeech speechman;

	private bool IsLastString;

	public RateOurGameManager()
	{
		ratepanel = new RateOurGamePanel();
		PanelActive = false;
		speechman = new RateOurGamesSpeech();
		MenuPositionHandler.BlockMenuDrag = true;
		IsLastString = false;
	}

	public void UpdateRateOurGameManager(float DeltaTime, Player player, PierGuy pierguy)
	{
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			if (!pierguy.PierGuymanz.personalTextBox.textbox.paragraph.ParagraphIsComplete)
			{
				pierguy.PierGuymanz.personalTextBox.textbox.AutoCompleteParagraph();
			}
			else if (IsLastString)
			{
				TownTutorialManager.DeactivateTutorial();
				pierguy.KillSpeech();
			}
			else if (!PanelActive)
			{
				DoText(pierguy);
			}
		}
		if (PanelActive && ratepanel.UpdateRateOurGamePanel(DeltaTime, player))
		{
			DoText(pierguy);
			PanelActive = false;
		}
		player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
	}

	private void DoText(PierGuy pierguy)
	{
		if (!IsLastString)
		{
			bool BringOnPanel;
			string nextString = speechman.GetNextString(ref TextIndex, out BringOnPanel, out IsLastString);
			pierguy.PierGuymanz.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.LEFT, AssetContainer.TextBoxTextSize, nextString);
			if (BringOnPanel)
			{
				PanelActive = true;
			}
		}
	}

	public void DrawRateOurGameManager(SpriteBatch pointspritebatch)
	{
		if (PanelActive)
		{
			ratepanel.DrawRateOurGamePanel(pointspritebatch);
		}
	}
}
