using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using TinyNiceVikings.Adverts_Custom.AdData;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Adverts_Custom;

internal class peopleManager
{
	private Character character;

	private Texture2D texture;

	private int SpeechIndex;

	public bool AllTextOut;

	private Texture2D texturetodrawherowith;

	public peopleManager(AdInfo adinfo)
	{
		SpeechIndex = -1;
		character = new Character(HeroData.GetHeroPortraitRectangle(adinfo.Text[0].GuyToSpeak, ref texturetodrawherowith), Game1.Rnd, Advert_CustomManager.AdverScale, 180f);
		character.vLocation = new Vector2(-100f, Advert_CustomManager.FloorHeightForAdvertWorld);
		character.TargetLocation = new Vector2(240f, Advert_CustomManager.FloorHeightForAdvertWorld);
		AllTextOut = false;
	}

	public bool UpdatepeopleManager(float DeltaTime, Player player, AdInfo adinfo)
	{
		character.UpdateCharacter(DeltaTime);
		bool flag = false;
		if (character.vLocation == character.TargetLocation)
		{
			if (SpeechIndex == -1)
			{
				flag = true;
			}
			else if (player.inputmap.BackTapped || (player.player.touchinput.MultiTouchTapArray[0].X > 0f && SpeechIndex < adinfo.Text.Count))
			{
				if (!character.personalTextBox.textbox.paragraph.ParagraphIsComplete)
				{
					character.personalTextBox.textbox.AutoCompleteParagraph();
				}
				else
				{
					flag = true;
				}
				player.inputmap.BackTapped = false;
				player.player.touchinput.MultiTouchTapArray[0].X = -10000f;
			}
		}
		bool result = false;
		if (flag)
		{
			SpeechIndex++;
			if (SpeechIndex < adinfo.Text.Count)
			{
				character.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, adinfo.Text[SpeechIndex].Text, "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
				if (SpeechIndex == adinfo.Text.Count - 1)
				{
					AllTextOut = true;
					result = true;
				}
			}
		}
		return result;
	}

	public void DrawpeopleManager(SpriteBatch pointspritebatch)
	{
		character.DrawCharacter(pointspritebatch, AssetContainer.PeopleSheet, texturetodrawherowith, Vector2.Zero);
	}
}
