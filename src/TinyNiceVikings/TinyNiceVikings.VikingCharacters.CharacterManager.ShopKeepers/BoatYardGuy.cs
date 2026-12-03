using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.VikingCharacters.CharacterManager.ShopKeepers.BoatYard;
using TinyNiceVikings.VikingCharacters.VillagePeople;

namespace TinyNiceVikings.VikingCharacters.CharacterManager.ShopKeepers;

internal class BoatYardGuy
{
	public Character BoatYardmanz;

	private SpeechDirection speechdirection;

	public BoatYardGuy(bool BoatYardIsOpen, Player player)
	{
		BoatYardmanz = new Character(VillagePeopleData.GetVillagePeopleRectum(VillagePeoplePerson.BoatYardGuy_M), Game1.Rnd, SceneData.PixelScale, 150f, 3f);
		BoatYardmanz.WillWorldOffsetDraw = true;
		string textToSay = BoatYardGuyIntroText.GetMainIntroText(player);
		if (!BoatYardIsOpen)
		{
			textToSay = BoatYardGuyIntroText.GetClosedShopText();
		}
		BoatYardmanz.vLocation = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.BoatYard);
		speechdirection = SpeechDirection.LEFT;
		int num = Game1.Rnd.Next(-100, -50);
		if (MenuPositionHandler.UseSHortCutPositionToSetUpHeroPositions && MenuPositionHandler.LastMenuPosition_WhenShortCutSelected < BoatYardmanz.vLocation.X)
		{
			WorldCharacterManager.previousLocation = MenuState.CampFire;
			MenuPositionHandler.UseSHortCutPositionToSetUpHeroPositions = false;
		}
		if (WorldCharacterManager.previousLocation == MenuState.CampFire)
		{
			speechdirection = SpeechDirection.RIGHT;
			num = Game1.Rnd.Next(51, 100);
			BoatYardmanz.vLocation.X -= 60f;
		}
		else
		{
			BoatYardmanz.vLocation.X -= 40f;
		}
		BoatYardmanz.SayThis(AssetContainer.RevisedPixelFont, speechdirection, AssetContainer.TextBoxTextSize, textToSay, "XXXXXXXXXXXXXXXXXXX");
		BoatYardmanz.personalTextBox.textbox.paragraph.textframe.SetAlpha(AlphaTargetOnly: false, 0f, VillagePeopleData.TextBoxAlpha, VillagePeopleData.TextBoxAlpha);
		BoatYardmanz.personalTextBox.textbox.paragraph.textframe.SetAlpha(AlphaTargetOnly: false, 0f, VillagePeopleData.TextBoxAlpha, VillagePeopleData.TextBoxAlpha);
		BoatYardmanz.vLocation.Y = 0f;
		BoatYardmanz.TargetLocation = BoatYardmanz.vLocation;
		BoatYardmanz.vLocation.X += num;
	}

	public void DoHeroHintnextLine(ref int Index, ref bool ThisWasLastEntry, Player player)
	{
		string text = " ";
		text = BoatYardGuyContextText.GetHintText(ref Index, player, ref ThisWasLastEntry);
		BoatYardmanz.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, text, "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
	}

	public void KillSpeech()
	{
		BoatYardmanz.StopTalkingAndCloseTextBox(instantClose: true);
	}

	public void ExitShop(Player player)
	{
		BoatYardmanz.SayThis(AssetContainer.RevisedPixelFont, speechdirection, AssetContainer.TextBoxTextSize, BoatYardGuyIntroText.GetMainIntroText(player), "XXXXXXXXXXXXXXXXXXX");
	}

	public void ActivateRoomView()
	{
		BoatYardmanz.StopTalkingAndCloseTextBox(instantClose: true);
	}

	public void UpdateBoatYardGuy(float DeltaTime)
	{
		BoatYardmanz.UpdateCharacter(DeltaTime);
	}

	public void DrawBoatYardGuy(SpriteBatch pointspritebatch)
	{
		BoatYardmanz.DrawCharacter(pointspritebatch, AssetContainer.PeopleSheet, Vector2.Zero);
	}
}
