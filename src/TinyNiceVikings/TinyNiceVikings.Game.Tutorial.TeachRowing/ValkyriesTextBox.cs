using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;

namespace TinyNiceVikings.Game.Tutorial.TeachRowing;

internal class ValkyriesTextBox
{
	public TextBoxWithAnchor speechBubble;

	private Vector2 ExtraOffset;

	public bool Active;

	public ValkyriesTextBox(string Text, SpeechDirection direction, Vector2 _ExtraOffset, bool LongerText)
	{
		Active = false;
		ExtraOffset = _ExtraOffset;
		string stringLength = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXX";
		if (LongerText)
		{
			stringLength = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX";
		}
		speechBubble = new TextBoxWithAnchor(AssetContainer.RevisedPixelFont, Vector2.Zero, Text, isSpeechBubble: true, stringLength, _AtTop: false, 3f, flashingCursor: false);
		speechBubble.SetSpeechBubbleDefaultParams(direction, isSpeechBubble: true, AssetContainer.TextScaleFour);
		speechBubble.UseSpeechAnchorAsVLocation();
	}

	public void UpdateValkyriesTextBox(float DeltaTime)
	{
		if (Active)
		{
			speechBubble.UpdateTextBoxWithAnchor(DeltaTime);
		}
	}

	public void Activate()
	{
		Active = true;
	}

	public void Deactivate()
	{
		Active = false;
		speechBubble.textbox.DeactivateBox();
	}

	public void DrawValkyriesTextBox(Vector2 DrawPosition, SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			speechBubble.DrawTextBoxWithAnchor(AssetContainer.RevisedPixelFont, AssetContainer.SpriteSheet2, pointspritebatch, DrawPosition + ExtraOffset);
		}
	}
}
