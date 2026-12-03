using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;

namespace TinyNiceVikings.GenericUI.AlchemistTopUp.AlchemistInfo;

internal class AlchemistGuy
{
	private Character alchemistguy;

	private bool isspeaking;

	private bool CanAffordToTopUp;

	public AlchemistGuy(bool _CanAffordToTopUp)
	{
		CanAffordToTopUp = _CanAffordToTopUp;
		alchemistguy = new Character(new Rectangle(731, 73, 31, 31), Game1.Rnd, 3f, 300f, 2f);
		alchemistguy.SetTextureToUse(AssetContainer.PeopleSheet);
		alchemistguy.vLocation = new Vector2(-100f, 700f);
		alchemistguy.TargetLocation = new Vector2(60f, 700f);
		alchemistguy.WalkSpeed = 500f;
	}

	public void UpdateAlchemistGuy(float DeltaTime, Player player)
	{
		alchemistguy.UpdateCharacter(DeltaTime);
		if (alchemistguy.vLocation == alchemistguy.TargetLocation && !isspeaking)
		{
			DoSpeech();
		}
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f && alchemistguy.vLocation != alchemistguy.TargetLocation && !isspeaking)
		{
			alchemistguy.vLocation = alchemistguy.TargetLocation;
			DoSpeech();
		}
		if (isspeaking && player.player.touchinput.MultiTouchTapArray[0].X >= 0f && !alchemistguy.personalTextBox.textbox.paragraph.ParagraphIsComplete)
		{
			player.player.touchinput.MultiTouchTapArray[0] = new Vector2(-1000f, -1000f);
			alchemistguy.personalTextBox.textbox.AutoCompleteParagraph();
		}
	}

	private void DoSpeech()
	{
		isspeaking = true;
		alchemistguy.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, AlchemistGuyTextGetter.GetAlchemistSTringForInfo(CanAffordToTopUp), "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
	}

	public void StopTalking()
	{
		alchemistguy.StopTalkingAndCloseTextBox(instantClose: true);
	}

	public void DrawAlchmeistGuy(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		alchemistguy.DrawCharacterWithInternalTexturePointer(pointspritebatch, AssetContainer.RevisedPixelFont, Offset);
	}
}
