using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using SEngine;

namespace TinyNiceVikings.SmashFriendRelic.SmashWorld;

internal class SimpleOdin
{
	public Character Odincharacter;

	private GameObject GlowyBit;

	private float GlowyAlphaCycleSpeed;

	public SimpleOdin()
	{
		Odincharacter = new Character(new Rectangle(336, 675, 43, 29), Game1.Rnd, 3f, 500f, 2f, _WorldOffsetDraw: true);
		Odincharacter.SetTextureToUse(AssetContainer.PeopleSheet);
		Odincharacter.IsAnimating = true;
		GlowyBit = new GameObject();
		GlowyBit.DrawRect = new Rectangle(335, 616, 43, 29);
		GlowyAlphaCycleSpeed = (float)Game1.Rnd.Next(10, 20) * 0.1f;
		GlowyBit.SetAlpha(0f);
	}

	public void SpeakOdin(string saythis)
	{
		Odincharacter.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, saythis);
	}

	public void NoLongerSpeakMightOdin_ICOMMANDYOUTOSTOP()
	{
		Odincharacter.StopTalkingAndCloseTextBox(instantClose: true);
	}

	public void UpdateSimpleOdin(float DeltaTime)
	{
		Odincharacter.UpdateText(DeltaTime);
		Odincharacter.UpdateAnimation(DeltaTime);
		if (GlowyBit.fRed == GlowyBit.fTargetRed && GlowyBit.fBlue == GlowyBit.fTargetBlue && GlowyBit.fGreen == GlowyBit.fTargetGreen)
		{
			GetRandomColour.GetRandomBrightColour(ref GlowyBit.fTargetRed, ref GlowyBit.fTargetBlue, ref GlowyBit.fTargetGreen, Game1.Rnd);
			GlowyBit.fColourTransitionTime = Game1.Rnd.Next(10, 200);
			GlowyBit.fColourTransitionTime *= 0.01f;
			GlowyAlphaCycleSpeed = (float)Game1.Rnd.Next(50, 100) * 0.01f;
		}
		GlowyBit.AlphaCycle(GlowyAlphaCycleSpeed, 0.5f, 0.8f);
		GlowyBit.UpdateColours(DeltaTime);
	}

	public void DrawSimpleOdin(SpriteBatch pointspritebatch)
	{
		Odincharacter.DrawCharacterWithInternalTexturePointer(pointspritebatch, AssetContainer.PixelFont, Vector2.Zero);
		GlowyBit.vLocation = Odincharacter.vLocation;
		GlowyBit.DrawOrigin.X = (float)GlowyBit.DrawRect.Width * 0.5f;
		GlowyBit.WorldOffsetDraw(pointspritebatch, AssetContainer.PeopleSheet);
	}
}
