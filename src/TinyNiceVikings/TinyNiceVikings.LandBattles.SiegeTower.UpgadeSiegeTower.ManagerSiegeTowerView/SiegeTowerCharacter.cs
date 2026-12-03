using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.SalesMan;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView;

internal class SiegeTowerCharacter
{
	private Character siegedude;

	private SiegeTowerInteriorFloor interioirfloor;

	internal static float SirgeTowerFloorHeight = 720f;

	private string TextToSay;

	private bool WaitingToSpeak;

	public SiegeTowerCharacter(SiegeTowerPage viewtype, string TextToSayWhenReacingTarget)
	{
		siegedude = GetViking.GetRandomViking(3f, useWorldOffsetDraw: false);
		siegedude.SetTextureToUse(AssetContainer.PeopleSheet);
		siegedude.vLocation = new Vector2(-100f, 720f);
		siegedude.TargetLocation = new Vector2(250f, SirgeTowerFloorHeight);
		siegedude.WalkSpeed = 800f;
		interioirfloor = new SiegeTowerInteriorFloor();
		TextToSay = TextToSayWhenReacingTarget;
		WaitingToSpeak = true;
	}

	public void SetText(string Text)
	{
		siegedude.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, Text, "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
	}

	public void UpdateSiegeTowerCharacter(float DeltaTime)
	{
		siegedude.UpdateCharacter(DeltaTime);
		if (WaitingToSpeak && siegedude.vLocation == siegedude.TargetLocation)
		{
			SetText(TextToSay);
			WaitingToSpeak = false;
		}
	}

	public void DrawSiegeTowerCharacter(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		interioirfloor.DrawSiegeTowerInteriorFloor(pointspritebatch, Offset);
		siegedude.DrawCharacterWithInternalTexturePointer(pointspritebatch, AssetContainer.RevisedPixelFont, Offset);
	}
}
