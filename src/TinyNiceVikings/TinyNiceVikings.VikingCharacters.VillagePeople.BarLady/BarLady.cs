using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.BarLady;

internal class BarLady
{
	private Character barladyz;

	private SpeechDirection speechdirection;

	public BarLady(bool StoreIsOpen)
	{
		barladyz = new Character(VillagePeopleData.GetVillagePeopleRectum(VillagePeoplePerson.BartenderLady), Game1.Rnd, SceneData.PixelScale, 150f, 3f);
		barladyz.WillWorldOffsetDraw = true;
		barladyz.vLocation = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.TownHub);
		string textToSay = BarLadyIntroText.GetTextForBarLadyIntro();
		if (!StoreIsOpen)
		{
			textToSay = BarLadyIntroText.GetClosedShopText();
		}
		speechdirection = SpeechDirection.RIGHT;
		barladyz.vLocation.X += 190f;
		int num = Game1.Rnd.Next(51, 200);
		if (!FlagSettings.HideTavernLadyText)
		{
			barladyz.SayThis(AssetContainer.RevisedPixelFont, speechdirection, AssetContainer.TextBoxTextSize, textToSay, "XXXXXXXXXXXXXXXXXXX");
			barladyz.personalTextBox.textbox.paragraph.textframe.SetAlpha(AlphaTargetOnly: false, 0f, VillagePeopleData.TextBoxAlpha, VillagePeopleData.TextBoxAlpha);
		}
		barladyz.vLocation.Y = 0f;
		barladyz.TargetLocation = barladyz.vLocation;
		barladyz.vLocation.X += num;
	}

	public void KillSpeech()
	{
		barladyz.StopTalkingAndCloseTextBox(instantClose: true);
	}

	public void ExitShop(Player player)
	{
		if (!FlagSettings.HideTavernLadyText)
		{
			bool flag = player.petinventory.IsShopOpen(player);
			string textForBarLadyIntro = BarLadyIntroText.GetTextForBarLadyIntro();
			if (flag)
			{
				BarLadyIntroText.GetClosedShopText();
			}
			barladyz.SayThis(AssetContainer.RevisedPixelFont, speechdirection, AssetContainer.TextBoxTextSize, textForBarLadyIntro, "XXXXXXXXXXXXXXXXXXX");
		}
	}

	public void EnterShop()
	{
		barladyz.StopTalkingAndCloseTextBox(instantClose: true);
	}

	public void UpdateBarLady(float DeltaTime)
	{
		barladyz.UpdateCharacter(DeltaTime);
	}

	public void DrawBarLady(SpriteBatch pointspritebatch)
	{
		if (!FlagSettings.HideTavernLadyText)
		{
			barladyz.DrawCharacter(pointspritebatch, AssetContainer.PeopleSheet, Vector2.Zero);
		}
	}
}
