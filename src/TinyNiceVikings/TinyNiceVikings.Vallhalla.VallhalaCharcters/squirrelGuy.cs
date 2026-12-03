using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using SpringAdvert;
using TinyNiceVikings.Vallhalla.VallhalaCharcters.VideoCheat;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters;

internal class squirrelGuy
{
	private float PauseDelay;

	private Character Ratatoskr;

	private bool HasStartedTalking;

	public squirrelGuy()
	{
		PauseDelay = 1f;
		Ratatoskr = new Character(new Rectangle(477, 884, 22, 20), Game1.Rnd, 3f, 300f, 2f, _WorldOffsetDraw: true);
		Ratatoskr.vLocation = new Vector2(-700f, 0f);
		Ratatoskr.TargetLocation = new Vector2(-450f, 0f);
		Ratatoskr.SetTextureToUse(AssetContainer.PeopleSheet);
		Ratatoskr.IsAnimating = true;
		HasStartedTalking = false;
	}

	public void VideoIsComplete()
	{
		Ratatoskr.StopTalkingAndCloseTextBox();
		Ratatoskr.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, SquirrelGuyText.GetTextForSquirrelGuyVideoComplete());
	}

	public void UpdatesquirrelGuy(float DeltaTime, out bool TextIsDone, Player player)
	{
		TextIsDone = false;
		PauseDelay -= DeltaTime;
		Ratatoskr.UpdateCharacter(DeltaTime);
		if (Ratatoskr.vLocation == Ratatoskr.TargetLocation && !HasStartedTalking)
		{
			HasStartedTalking = true;
			Ratatoskr.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, SquirrelGuyText.GetTextForSquirrelGuyIntro(AdvertManager.ThereAreVideoAdsToShow()));
		}
		if (HasStartedTalking)
		{
			if (Ratatoskr.personalTextBox.textbox.paragraph.ParagraphIsComplete)
			{
				TextIsDone = true;
			}
			else if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
			{
				Ratatoskr.personalTextBox.textbox.paragraph.AutoCompleteParagraph();
				TextIsDone = true;
				player.player.touchinput.MultiTouchTapArray[0].X = -100000f;
			}
		}
	}

	public void DrawsquirrelGuy(SpriteBatch pointspritebatch)
	{
		Ratatoskr.DrawCharacterWithInternalTexturePointer(pointspritebatch, AssetContainer.PixelFont, Vector2.Zero);
	}
}
