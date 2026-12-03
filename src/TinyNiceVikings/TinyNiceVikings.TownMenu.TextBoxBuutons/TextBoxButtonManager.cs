using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using SEngine.Input;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.VikingCharacters.VillagePeople;

namespace TinyNiceVikings.TownMenu.TextBoxBuutons;

internal class TextBoxButtonManager
{
	public ButtonType CurrentlyActivebuttontype;

	public bool IsWaitingForInput;

	private SpeechDirection speechdirection;

	private TapReminder tapreminder;

	public bool TapperActive;

	private SpeechDirection directionfortext;

	public bool WaitingToActivateText;

	private string TextToSay;

	public void SetUpNewButton(Character character, ButtonType buttontype, bool OnLeft = false, bool AddTapReminder = false, bool ResetDirection = true)
	{
		TapperActive = false;
		if (AddTapReminder)
		{
			TapperActive = true;
			tapreminder = new TapReminder();
		}
		CurrentlyActivebuttontype = buttontype;
		if (buttontype == ButtonType.None)
		{
			character.StopTalkingAndCloseTextBox(instantClose: true);
			IsWaitingForInput = false;
			return;
		}
		SpeechDirection speechDirection = speechdirection;
		if (buttontype != ButtonType.Done && ResetDirection)
		{
			speechdirection = SpeechDirection.RIGHT;
			if (OnLeft && menuStateManager.menustate != MenuState.Pier)
			{
				speechdirection = SpeechDirection.LEFT;
			}
			speechDirection = speechdirection;
		}
		WaitingToActivateText = true;
		TextToSay = ButtonNames.GetButtonText(buttontype);
		directionfortext = speechDirection;
		if (menuStateManager.menustate == MenuState.TownHub || menuStateManager.menustate == MenuState.TownHubSetUp)
		{
			if (ShortCutmanager.TappedPetSHop)
			{
				directionfortext = SpeechDirection.RIGHT;
			}
			else
			{
				directionfortext = SpeechDirection.LEFT;
			}
		}
	}

	public void SetAsNonButton(Character character)
	{
		IsWaitingForInput = false;
		CurrentlyActivebuttontype = ButtonType.None;
		if (character.personalTextBox != null)
		{
			character.personalTextBox.textbox.paragraph.textframe.SetAllColours(1f, 1f, 1f);
		}
		if (TapperActive)
		{
			tapreminder.bActive = false;
		}
	}

	public ButtonType UpdateButton(TouchInput touchinput, Character character, float DeltaTime)
	{
		if (WaitingToActivateText && character.vLocation.X == character.TargetLocation.X)
		{
			WaitingToActivateText = false;
			character.SayThis(AssetContainer.RevisedPixelFont, directionfortext, AssetContainer.TextBoxTextSize, TextToSay, "XXXXXXXXXXXXXXXXXXXXX");
			character.personalTextBox.textbox.paragraph.textframe.SetAlpha(AlphaTargetOnly: false, 0f, VillagePeopleData.TextBoxAlpha, VillagePeopleData.TextBoxAlpha);
			IsWaitingForInput = true;
			character.SetSpeechBubbleColour(new Color(0.2f, 0.7f, 0.2f));
		}
		ButtonType result = ButtonType.None;
		if (IsWaitingForInput)
		{
			if (tapreminder != null)
			{
				tapreminder.UpdateTapReminder(DeltaTime, character);
			}
			character.personalTextBox.textbox.paragraph.textframe.ColourCycle(0.5f, 1f, 1f, 1f, 0.5f, 1f, 0.2f);
			if (character.WasSpeechBubbleTapped(touchinput, 100f, 100f))
			{
				result = CurrentlyActivebuttontype;
			}
		}
		return result;
	}

	public void DrawButtonEtras(SpriteBatch pointspritebatch)
	{
		if (TapperActive)
		{
			tapreminder.DrawTapReminder(pointspritebatch);
		}
	}
}
