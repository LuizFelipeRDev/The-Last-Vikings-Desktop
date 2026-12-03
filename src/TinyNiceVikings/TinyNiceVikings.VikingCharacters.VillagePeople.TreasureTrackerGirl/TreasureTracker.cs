using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using SEngine;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.TreasureTrackerGirl;

internal class TreasureTracker : GameObject
{
	private bool Talking;

	public TextBoxWithAnchor textbox;

	public TreasureTracker()
	{
		DrawRect = new Rectangle(177, 0, 61, 59);
		scale = 3f;
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		DrawOrigin.Y -= 1f;
		vLocation.X = 200f;
	}

	public void SayThis(string TextToSay, bool ShorterString = false)
	{
		Talking = true;
		string stringLength = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXX";
		if (ShorterString)
		{
			stringLength = "XXXXXXXXXXXXXXXXXXXXX";
		}
		textbox = new TextBoxWithAnchor(AssetContainer.RevisedPixelFont, Vector2.Zero, TextToSay, isSpeechBubble: true, stringLength, _AtTop: false, 3f, flashingCursor: false);
		textbox.SetSpeechBubbleDefaultParams(SpeechDirection.LEFT, isSpeechBubble: true, 4f);
		textbox.UseSpeechAnchorAsVLocation();
	}

	public void StopTalking()
	{
		Talking = false;
	}

	public void UpdateTreasureTracker(float DeltaTime)
	{
		if (Talking)
		{
			textbox.UpdateTextBoxWithAnchor(DeltaTime);
		}
	}

	public void DrawTreassureTracker(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.PeopleSheet);
	}

	public void DrawTreassureTrackerTextBox(SpriteBatch pointspritebatch)
	{
		if (Talking)
		{
			Vector2 vector = RenderMath.TranslateWorldSpaceToScreenSpace(vLocation);
			textbox.DrawTextBoxWithAnchor(AssetContainer.RevisedPixelFont, AssetContainer.SpriteSheet2, pointspritebatch, vector + new Vector2(-70f, -70f));
		}
	}
}
