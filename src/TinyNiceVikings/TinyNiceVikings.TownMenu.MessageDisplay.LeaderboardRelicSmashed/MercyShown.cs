using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Network.Messages.MessageTypes;

namespace TinyNiceVikings.TownMenu.MessageDisplay.LeaderboardRelicSmashed;

internal class MercyShown
{
	public bool IsDone;

	private SmashMessageHeading smashheadingName;

	private SmashMessageHeading smashheading;

	private float Timer;

	private SmashMessageHeading SubHeading;

	private SmashMessageHeading SubHeadingTwo;

	public MercyShown(Player player, Message_SimpleRelicSmash message_simpleRelicSmash)
	{
		float num = 0f;
		float num2 = 0.3f;
		smashheadingName = new SmashMessageHeading(WasSmash: false, message_simpleRelicSmash.DisplayNameOfAttacker, 0, num, player);
		num += num2;
		smashheading = new SmashMessageHeading(WasSmash: false, message_simpleRelicSmash.DisplayNameOfAttacker, 1, num, player);
		num += num2;
		SubHeading = new SmashMessageHeading(WasSmash: false, message_simpleRelicSmash.DisplayNameOfAttacker, 2, num, player);
		num += num2;
		SubHeadingTwo = new SmashMessageHeading(WasSmash: false, message_simpleRelicSmash.DisplayNameOfAttacker, 3, num, player);
	}

	public void UpdateMercyShown(float DeltaTime, Player player)
	{
		smashheadingName.UpdateSmashMessageHeading(DeltaTime);
		smashheading.UpdateSmashMessageHeading(DeltaTime);
		SubHeading.UpdateSmashMessageHeading(DeltaTime);
		SubHeadingTwo.UpdateSmashMessageHeading(DeltaTime);
		Timer += DeltaTime;
		if (Timer > 1f || (Timer > 0.1f && (player.player.touchinput.MultiTouchTapArray[0].X > 0f || player.inputmap.BackTapped)))
		{
			player.inputmap.ConsumBackButton();
			IsDone = true;
		}
	}

	public void DrawMercyShown(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		smashheadingName.DrawSmashMessageHeading(Offset, pointspritebatch);
		smashheading.DrawSmashMessageHeading(Offset, pointspritebatch);
		SubHeading.DrawSmashMessageHeading(Offset, pointspritebatch);
		SubHeadingTwo.DrawSmashMessageHeading(Offset, pointspritebatch);
	}
}
