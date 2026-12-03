using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame.Buttons;

internal class BoatYardButtonManager
{
	private BuySeatButton buyseatbutton;

	private BuyBoatButton buyboatbutton;

	private NewWeaponFoundIcon newbuyicon;

	public bool UsingBuyIconForSeat;

	public bool UsingBuyForboat;

	private QuestionMarkButton questionmarkbutton;

	public BoatYardButtonManager(Player player)
	{
		ResetButtons(player);
	}

	private void ResetButtons(Player player)
	{
		buyseatbutton = new BuySeatButton(player);
		buyboatbutton = new BuyBoatButton(player);
		UsingBuyIconForSeat = false;
		UsingBuyForboat = false;
		if (buyseatbutton.buytext.CanAfford)
		{
			newbuyicon = new NewWeaponFoundIcon(ICONTYPE.BuySeat);
			UsingBuyIconForSeat = true;
		}
		else if (buyboatbutton.buytext.CanAfford)
		{
			newbuyicon = new NewWeaponFoundIcon(ICONTYPE.BuyBoat);
			UsingBuyForboat = true;
		}
		questionmarkbutton = new QuestionMarkButton();
		questionmarkbutton.vLocation = new Vector2(800f, 100f);
	}

	public void CheckAllBoatsPurchased(Player player)
	{
		buyboatbutton.CheckAllBoatsPurchased(player);
	}

	public bool UpdateBoatYardButtonManager(TouchInput touchinput, float DeltaTime, Player player, Vector2 Offset, out bool TouchedQuestion)
	{
		bool flag = buyseatbutton.UpdateBuySeatButton(DeltaTime, player, touchinput, Offset);
		if (UsingBuyIconForSeat || UsingBuyForboat)
		{
			newbuyicon.UpdateNewWeaponFoundIcon(DeltaTime);
		}
		if (flag)
		{
			buyseatbutton.CheckMaxSeats(player);
			ResetButtons(player);
		}
		if (buyboatbutton.UpdateBuyBoatButton(DeltaTime, player, touchinput, Offset))
		{
			flag = true;
			ResetButtons(player);
		}
		questionmarkbutton.vLocation = buyseatbutton.ButtonLocation;
		questionmarkbutton.vLocation.Y -= 283f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		questionmarkbutton.vLocation.X += 380f;
		questionmarkbutton.scale = 2.5f;
		TouchedQuestion = questionmarkbutton.UpdateQuestionMarkButton(player, Offset);
		return flag;
	}

	public void DrawBoatYardButtonManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		buyseatbutton.DrawSeatButton(pointspritebatch, Offset);
		if (UsingBuyIconForSeat)
		{
			newbuyicon.DrawNewWeaponFoundIcon(pointspritebatch, Offset + buyseatbutton.ButtonLocation);
		}
		buyboatbutton.DrawBuyBoatButton(pointspritebatch, Offset);
		if (UsingBuyForboat)
		{
			newbuyicon.DrawNewWeaponFoundIcon(pointspritebatch, Offset + buyboatbutton.ButtonLocation);
		}
		questionmarkbutton.DrawQuestionMarkButton(pointspritebatch, Offset);
	}
}
