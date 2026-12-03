using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.SmashFriendRelic.SmashWorld;
using TinyNiceVikings.TownMenu.MessageDisplay.LeaderboardRelicSmashed;
using TinyNiceVikings.Vallhalla.VallhalaCharcters;

namespace TinyNiceVikings.TownMenu.MessageDisplay;

internal class RelicSmashed
{
	private SmashedRelicEvent relicsmashevent;

	private SmashMessageHeading smashheadingName;

	private SmashMessageHeading smashheading;

	private SmashMessageHeading SubHeading;

	private SmashMessageHeading SubHeadingTwo;

	private SkullPlinthRelicSmash relictosmash;

	private RelicExploder relicexploder;

	public bool IsDone;

	private float Timer;

	private float ExplosionTimer;

	public RelicSmashed(Player player, Message_SimpleRelicSmash message_simpleRelicSmash)
	{
		float num = 0f;
		float num2 = 0.3f;
		relicsmashevent = new SmashedRelicEvent(player, message_simpleRelicSmash);
		smashheadingName = new SmashMessageHeading(WasSmash: true, message_simpleRelicSmash.DisplayNameOfAttacker, 0, num, player, IsSubHeading: false, 0, RetakeMessage: false, relicsmashevent.TrophyIndexToSmash);
		num += num2;
		smashheading = new SmashMessageHeading(WasSmash: true, message_simpleRelicSmash.DisplayNameOfAttacker, 1, num, player, IsSubHeading: false, 0, RetakeMessage: false, relicsmashevent.TrophyIndexToSmash);
		num += num2;
		relictosmash = new SkullPlinthRelicSmash(relicsmashevent.PlayerHadRelicsLeftToSmash, relicsmashevent.TrophyIndexToSmash, num);
		if (relicsmashevent.TrophyIndexToSmash > -1)
		{
			ExplosionTimer = 2f;
			relicexploder = new RelicExploder(relictosmash.vLocation, _UseWorldSpace: false, Sengine.ReferenceScreenRes.Y);
		}
		num += num2;
		SubHeading = new SmashMessageHeading(WasSmash: true, message_simpleRelicSmash.DisplayNameOfAttacker, 2, num, player, IsSubHeading: true, relicsmashevent.Wave, RetakeMessage: false, relicsmashevent.TrophyIndexToSmash);
		num += num2;
		SubHeadingTwo = new SmashMessageHeading(WasSmash: true, message_simpleRelicSmash.DisplayNameOfAttacker, 3, num, player, IsSubHeading: true, relicsmashevent.Wave, RetakeMessage: true, relicsmashevent.TrophyIndexToSmash);
	}

	public void UpdateRelicSmashed(float DeltaTime, Player player)
	{
		smashheadingName.UpdateSmashMessageHeading(DeltaTime);
		smashheading.UpdateSmashMessageHeading(DeltaTime);
		relictosmash.UpdateSkullPlinthRelicSmash(DeltaTime);
		if (relicexploder != null)
		{
			if (ExplosionTimer > 0f)
			{
				ExplosionTimer -= DeltaTime;
				if (ExplosionTimer <= 0f)
				{
					relictosmash.DoSmash();
				}
			}
			else
			{
				relicexploder.UpdateRelicExploder(DeltaTime);
			}
		}
		Timer += DeltaTime;
		if (Timer > 1f || (Timer > 0.1f && (player.player.touchinput.MultiTouchTapArray[0].X > 0f || player.inputmap.BackTapped)))
		{
			player.inputmap.ConsumBackButton();
			IsDone = true;
		}
		SubHeading.UpdateSmashMessageHeading(DeltaTime);
		SubHeadingTwo.UpdateSmashMessageHeading(DeltaTime);
	}

	public void DrawRelicSmashed(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		smashheadingName.DrawSmashMessageHeading(Offset, pointspritebatch);
		smashheading.DrawSmashMessageHeading(Offset, pointspritebatch);
		relictosmash.DrawSkullPlinthRelicSmash(pointspritebatch, Offset);
		if (relicexploder != null && ExplosionTimer <= 0f)
		{
			relicexploder.DrawRelicExploder(pointspritebatch);
		}
		SubHeading.DrawSmashMessageHeading(Offset, pointspritebatch);
		SubHeadingTwo.DrawSmashMessageHeading(Offset, pointspritebatch);
	}
}
