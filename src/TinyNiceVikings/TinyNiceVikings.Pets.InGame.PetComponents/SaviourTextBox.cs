using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using SEngine.Localization;
using TinyNiceVikings.Game.TownAttackIcon;

namespace TinyNiceVikings.Pets.InGame.PetComponents;

internal class SaviourTextBox
{
	private Character TalkingPerson;

	private bool Speaking;

	public SaviourTextBox()
	{
		Speaking = false;
		TalkingPerson = new Character(new Rectangle(1023, 0, 1, 1), Game1.Rnd, 0f);
		TalkingPerson.WillWorldOffsetDraw = true;
	}

	public void UpdateSaviourTextBox(float DeltaTime)
	{
		if (InGamePetManager.SaviourIsActive && TownAttackIconManager.SaviourForceTownSelectNow)
		{
			if (!Speaking)
			{
				Speaking = true;
				TalkingPerson.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, GetPhoenixText());
			}
			TalkingPerson.UpdateText(DeltaTime);
		}
	}

	public void DrawSaviourTextBox(SpriteBatch pointspritebatch, Vector2 PositionOfBird)
	{
		if (Speaking)
		{
			TalkingPerson.vLocation = PositionOfBird + new Vector2(70f, -20f);
			TalkingPerson.DrawCharacter(pointspritebatch, AssetContainer.SpriteSheet, AssetContainer.SpriteSheet, Vector2.Zero);
		}
	}

	private string GetPhoenixText()
	{
		return Localization.GetText(1314);
	}
}
