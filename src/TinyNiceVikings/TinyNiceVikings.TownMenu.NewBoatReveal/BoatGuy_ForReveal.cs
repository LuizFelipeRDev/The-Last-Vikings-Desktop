using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using TinyNiceVikings.VikingCharacters.VillagePeople;

namespace TinyNiceVikings.TownMenu.NewBoatReveal;

internal class BoatGuy_ForReveal
{
	public Character BoatYardmanz;

	private float Timer;

	private bool Talking;

	private string Text;

	public bool SpeechIsComplete;

	public BoatGuy_ForReveal(bool IsNewBoat, bool IsLastSeat, Player player)
	{
		SpeechIsComplete = false;
		BoatYardmanz = new Character(VillagePeopleData.GetVillagePeopleRectum(VillagePeoplePerson.BoatYardGuy_M), Game1.Rnd, SceneData.PixelScale, 150f, 3f);
		BoatYardmanz.WillWorldOffsetDraw = true;
		BoatYardmanz.vLocation.X = 3500f;
		BoatYardmanz.TargetLocation.X = 3920f;
		BoatYardmanz.vLocation.X = BoatYardmanz.TargetLocation.X - 300f;
		BoatYardmanz.WalkSpeed = 400f;
		Text = BoatManText.GetTextForBoatBuilder(IsNewBoat, IsLastSeat, player);
	}

	public bool UpdateBoatGuy_ForReveal(float DeltaTime, Player player, bool StartTalkingNow)
	{
		bool flag = false;
		BoatYardmanz.UpdateCharacter(DeltaTime);
		if (StartTalkingNow && !flag)
		{
			flag = true;
			BoatYardmanz.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, Text, "XXXXXXXXXXXXXXXXXXX");
			Talking = true;
		}
		if (Talking && !SpeechIsComplete)
		{
			if (BoatYardmanz.personalTextBox.textbox.paragraph.ParagraphIsComplete)
			{
				SpeechIsComplete = true;
			}
			else if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || player.inputmap.BackTapped)
			{
				player.inputmap.ConsumBackButton();
				BoatYardmanz.personalTextBox.textbox.paragraph.AutoCompleteParagraph();
				player.player.touchinput.MultiTouchTapArray[0].X = -100000f;
			}
		}
		return flag;
	}

	public void DrawBoatGuy_ForReveal(SpriteBatch pointspritebatch)
	{
		BoatYardmanz.DrawCharacter(pointspritebatch, AssetContainer.PeopleSheet, Vector2.Zero);
	}
}
