using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using Spring.Comms;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.SmashFriendRelic.SmashedOtherPlayer;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.SmashFriendRelic.SmashWorld;

internal class SmashworldManager
{
	private SkullPlinth skkullplinth;

	private JoyPlinth joyplinth;

	private bool LerpingIn;

	private SmashWorldButtonManager smashworldbuttonmanager;

	private LerpHandler_Float lerper;

	public HeroSmashTextDisplay herosmashdisplay;

	private bool UsingButtons;

	private float DoEventTimer;

	private int CurrentSmashIndex;

	private bool IsDoingEvent;

	private bool SetMessage = false;

	private UITextButton OKbtn;

	private LerpHandler_Float OKButtonLerper;

	private bool IsGameOverFromSingingShip;

	public SmashworldManager(bool ShowButtons, Player player, bool _IsGameOverFromSingingShip)
	{
		IsGameOverFromSingingShip = _IsGameOverFromSingingShip;
		CurrentSmashIndex = 0;
		SetUpNew(ShowButtons, player);
	}

	private void SetUpNew(bool ShowButtons, Player player)
	{
		SetMessage = false;
		IsDoingEvent = false;
		float y = 600f;
		skkullplinth = new SkullPlinth(y, player, HasShield: false);
		joyplinth = new JoyPlinth(y);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		LerpingIn = true;
		UsingButtons = ShowButtons;
		if (ShowButtons)
		{
			smashworldbuttonmanager = new SmashWorldButtonManager();
		}
		herosmashdisplay = new HeroSmashTextDisplay(player, CurrentSmashIndex);
		OKbtn = ButtonGetter.GetOKButton();
		OKButtonLerper = new LerpHandler_Float();
		OKButtonLerper.SetLerp(SetStartingSize: true, 512f, 0f, 3f);
	}

	public void SyartExit()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
	}

	public bool UpdateSmashworldManager(float DeltaTime, Player player, bool ParentFileIsExiting)
	{
		bool flag = false;
		skkullplinth.UpdateSkullPlinth(DeltaTime);
		joyplinth.UpdateJoyPlinth(DeltaTime);
		if (!Game1.screenfade.FadeActive || !LerpingIn)
		{
			lerper.UpdateLerpHandler(DeltaTime);
		}
		Vector2 vector = new Vector2(lerper.Value, 0f);
		bool DidSmash = false;
		bool DidShowMercy = false;
		if (UsingButtons)
		{
			smashworldbuttonmanager.UpdateSmashWorldButtonManager(lerper.Value, joyplinth.vLocation, skkullplinth.vLocation, player, out DidSmash, out DidShowMercy, IsDoingEvent, DeltaTime);
		}
		if (!SetMessage && (DidSmash || DidShowMercy))
		{
			SetMessage = true;
			Message_SimpleRelicSmash message_SimpleRelicSmash = new Message_SimpleRelicSmash();
			message_SimpleRelicSmash.UIDOfAttacker = player.socialData.GetThisUID(SocialType.Vikings_UID, out var _);
			message_SimpleRelicSmash.DisplayNameOfAttacker = player.socialData.GetMainDisplayName();
			message_SimpleRelicSmash.WasLostFromRace = 0;
			message_SimpleRelicSmash.CurrentPrimaryHeroIndex = player.herostatusinfo.PrimarySelectedHeroID;
			if (DidShowMercy)
			{
				message_SimpleRelicSmash.DidShowMercy = true;
				joyplinth.DoAction();
				skkullplinth.LerpOff();
				player.stats.MercyShownToFriends++;
				player.achievements.HasDoneRelicResults(player.stats.SmashesToFriends, player.stats.MercyShownToFriends);
				if (RouteSelectionManager.currentlyselectedRoute == Route.SinglePlayerGame)
				{
					Gpgs_Battle.PVPRace_ShowedMercyToOtherPlayer();
				}
			}
			else
			{
				skkullplinth.StartSmashRelic();
				joyplinth.LerpOff();
				player.stats.SmashesToFriends++;
				player.achievements.HasDoneRelicResults(player.stats.SmashesToFriends, player.stats.MercyShownToFriends);
			}
			IsDoingEvent = true;
			DoEventTimer = 1.5f;
			herosmashdisplay.DoEvent(DidSmash);
			CurrentSmashIndex++;
			string userID = player.livestats.LeaderboardFriendsJustBeaten[CurrentSmashIndex - 1].UserID;
			player.playerpvpinfo.AddLocalRelicEvent(userID, herosmashdisplay.SmashedRemoteOpponentDisplayName, DidShowMercy);
			player.playermessagemanager.AddNewMessageToSend(message_SimpleRelicSmash, userID, SocialType.Vikings_UID);
		}
		herosmashdisplay.UpdateHeroSmashTextDisplay(DeltaTime);
		bool flag2 = false;
		if (IsDoingEvent)
		{
			if (DoEventTimer > 0f)
			{
				DoEventTimer -= DeltaTime;
				if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || player.inputmap.BackTapped)
				{
					DoEventTimer = 0f;
				}
			}
			else
			{
				OKButtonLerper.UpdateLerpHandler(DeltaTime);
				if (OKButtonLerper.Value < 2f && !ParentFileIsExiting)
				{
					flag2 = OKbtn.IsClicked(player.player.touchinput, Vector2.Zero);
					if (player.inputmap.BackTapped)
					{
						flag2 = true;
					}
					if (flag2)
					{
						OKButtonLerper.SetLerp(SetStartingSize: false, 0f, 1024f, 3f);
					}
				}
			}
		}
		if (flag2 && !ParentFileIsExiting)
		{
			if (CurrentSmashIndex < player.livestats.LeaderboardFriendsJustBeaten.Count)
			{
				SetUpNew(UsingButtons, player);
			}
			else
			{
				flag = true;
			}
		}
		if (flag)
		{
		}
		player.inputmap.ConsumBackButton();
		return flag;
	}

	public void DrawSmashworldManager(SpriteBatch pointspritebatch)
	{
		Vector2 lerpOffset = new Vector2(lerper.Value, 0f);
		joyplinth.DrawJoyPlinth(pointspritebatch, lerpOffset);
		if (!IsGameOverFromSingingShip)
		{
			skkullplinth.DrawSkullPlinth(pointspritebatch, lerpOffset);
		}
		if (!IsGameOverFromSingingShip)
		{
			herosmashdisplay.DrawHeroSmashTextDisplay(pointspritebatch);
			if (UsingButtons)
			{
				smashworldbuttonmanager.DrawSmashWorldButtonManager(pointspritebatch, lerper.Value, joyplinth.vLocation, skkullplinth.vLocation);
			}
			if (IsDoingEvent)
			{
				OKbtn.DrawButton(pointspritebatch, new Vector2(OKButtonLerper.Value, 0f));
			}
		}
	}
}
