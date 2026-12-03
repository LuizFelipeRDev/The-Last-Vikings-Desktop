using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.TutorialSystem.TownMenuTutorial;

internal class TutorialGuyManager
{
	public Character character;

	private int State;

	private string SayThisNext;

	public bool IsWaitingToSpeak;

	public TutorialGuyManager()
	{
		character = GetViking.GetRandomViking(SceneData.PixelScale, useWorldOffsetDraw: true);
		character.vLocation = new Vector2(600f, 0f);
		character.WalkSpeed = 240f;
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.Introduction)
		{
			character.TargetLocation.X = 200f;
		}
	}

	public void UpdateTutorialGuyManager(float DeltaTime)
	{
		character.UpdateCharacter(DeltaTime);
		if (IsWaitingToSpeak && character.vLocation.X == character.TargetLocation.X)
		{
			IsWaitingToSpeak = false;
			character.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.LEFT, AssetContainer.TextBoxTextSize, SayThisNext, "XXXXXXXXXXXXXXXXXXXXXXX");
		}
	}

	public void SetSpeech(TutorialCue cue)
	{
		SayThisNext = cue.Text;
		IsWaitingToSpeak = true;
	}

	public void DrawTutorialGuyManager(SpriteBatch pointspritebatch)
	{
		character.DrawCharacter(pointspritebatch, AssetContainer.PeopleSheet, Vector2.Zero);
	}
}
