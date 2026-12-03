using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.MessageDisplaySystem;

internal class messageDisplayCharacter
{
	private Character character;

	private List<string> Text;

	private bool Speaking;

	public int TextCounter;

	public bool IsComplete;

	public messageDisplayCharacter(List<string> TextToSay)
	{
		Text = TextToSay;
		character = GetViking.GetRandomViking(3f, useWorldOffsetDraw: true);
		character.vLocation.X = -700f;
		character.TargetLocation.X = -400f;
		character.WalkSpeed = 250f;
		character.SetTextureToUse(AssetContainer.PeopleSheet);
		TextCounter = 0;
		IsComplete = false;
	}

	public void UpdatemessageDisplayCharacter(float DeltaTime, Player player)
	{
		character.UpdateCharacter(DeltaTime);
		if (!Speaking && character.vLocation.X == character.TargetLocation.X)
		{
			Speaking = true;
			DoSpeech();
		}
		if (!Speaking || IsComplete)
		{
			return;
		}
		if (character.personalTextBox.textbox.paragraph.ParagraphIsComplete && TextCounter >= Text.Count)
		{
			IsComplete = true;
		}
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			if (character.personalTextBox.textbox.paragraph.ParagraphIsComplete)
			{
				DoSpeech();
			}
			else
			{
				character.personalTextBox.textbox.paragraph.AutoCompleteParagraph();
			}
		}
	}

	private void DoSpeech()
	{
		if (TextCounter < Text.Count)
		{
			if (!string.IsNullOrWhiteSpace(Text[TextCounter]))
			{
				character.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextScaleFour, Text[TextCounter], "XXXXXXXXXXXXXXXXXXXXXXXX");
			}
			TextCounter++;
		}
		else
		{
			IsComplete = true;
		}
	}

	public void DrawmessageDisplayCharacter(SpriteBatch pointspritebatch)
	{
		character.DrawCharacterWithInternalTexturePointer(pointspritebatch, AssetContainer.PixelFont, Vector2.Zero);
	}
}
