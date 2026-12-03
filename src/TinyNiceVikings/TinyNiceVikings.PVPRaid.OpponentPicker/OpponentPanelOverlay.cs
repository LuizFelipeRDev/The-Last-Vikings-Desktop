using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.MessageDisplay;

namespace TinyNiceVikings.PVPRaid.OpponentPicker;

internal class OpponentPanelOverlay
{
	public bool IsRandomOpponentPanel;

	private PanelButton RandomOpponentpanelbuttons;

	private List<PanelButton> NemesisButtons;

	private PanelButton facebookpanelbuttons;

	private LerpHandler_Float lerper;

	public Vector2 Offset;

	private OpponentPickerButtonManager backbtnmanager;

	private MessageFrame messageframe;

	private MessageButtonManager messagebuttonmanager;

	public bool IsOffScreen;

	public bool IsExiting;

	public bool PickedRandomOpponent;

	public bool PickedNemesis;

	public int NemesisIndexSelected;

	public bool PickedBattleFriend;

	public bool PickedBack;

	public NoPlayerBattlesLeft noplayerturnsleft;

	public OpponentPanelOverlay(Player player)
	{
		backbtnmanager = new OpponentPickerButtonManager();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		RandomOpponentpanelbuttons = new PanelButton(IsRandomOpponent: true, IsNemesisButton: false, 0, 0, player);
		facebookpanelbuttons = new PanelButton(IsRandomOpponent: false, IsNemesisButton: false, 0, 0, player);
		NemesisButtons = new List<PanelButton>();
		for (int i = 0; i < 1; i++)
		{
			PanelButton item = new PanelButton(IsRandomOpponent: false, IsNemesisButton: true, 1, i, player);
			NemesisButtons.Add(item);
		}
		string heading = "PICK BATTLE OPPONENT";
		messageframe = new MessageFrame(heading);
		Offset = new Vector2(0f, lerper.Value);
		bool VallidationSucceeded = false;
		int num = player.playerpvpinfo.PvpStamVsFriendsRemain.GetvallidateValue(ref VallidationSucceeded);
		if (!(num > 0 && VallidationSucceeded))
		{
			noplayerturnsleft = new NoPlayerBattlesLeft();
			facebookpanelbuttons.SetAllColours(0.4f, 0.4f, 0.4f);
			facebookpanelbuttons.SetAlpha(0.4f);
			facebookpanelbuttons.BlockText = true;
		}
	}

	public void LerpBackOn(Player player)
	{
		lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		IsExiting = false;
		backbtnmanager.LerpBackOn();
		for (int i = 0; i < NemesisButtons.Count; i++)
		{
			NemesisButtons[i].ResetNemesisButton(player, i);
		}
	}

	public bool UpdateOpponentPanelOverlay(Player player, float DeltaTime, bool socialhinttextIsActive, bool WaitingToPickFriend, bool WaitingToPickNemeses, bool WaitingForAnotherPLayersArmy)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(0f, lerper.Value);
		bool flag = backbtnmanager.UpdateOpponentPickerButtonManager(player, DeltaTime);
		if (!socialhinttextIsActive && !WaitingToPickFriend && !WaitingToPickNemeses && !WaitingForAnotherPLayersArmy && player.inputmap.BackTapped)
		{
			flag = true;
			player.inputmap.ConsumBackButton();
		}
		bool flag2 = RandomOpponentpanelbuttons.UpdatePanelButton(player, Offset);
		bool flag3 = facebookpanelbuttons.UpdatePanelButton(player, Offset);
		if (flag3)
		{
			bool VallidationSucceeded = false;
			int num = player.playerpvpinfo.PvpStamVsFriendsRemain.GetvallidateValue(ref VallidationSucceeded);
			if (!VallidationSucceeded || num <= 0)
			{
				flag3 = false;
			}
		}
		bool flag4 = false;
		for (int i = 0; i < NemesisButtons.Count; i++)
		{
			if (NemesisButtons[i].UpdatePanelButton(player, Offset))
			{
				flag4 = true;
				NemesisIndexSelected = i;
			}
		}
		if ((flag4 || flag3 || flag2 || flag) && !IsExiting)
		{
			backbtnmanager.Exit();
			IsExiting = true;
			PickedRandomOpponent = false;
			PickedNemesis = false;
			PickedBattleFriend = false;
			if (flag2)
			{
				PickedRandomOpponent = true;
			}
			else if (flag3)
			{
				PickedBattleFriend = true;
			}
			else if (flag4)
			{
				PickedNemesis = true;
			}
			else if (flag)
			{
				PickedBack = true;
			}
			lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
		}
		if (IsExiting && lerper.Value < -1000f)
		{
			IsOffScreen = true;
			result = true;
		}
		return result;
	}

	public void DrawOpponentPanelOverlay(SpriteBatch pointspritebatch)
	{
		messageframe.DrawFrame(pointspritebatch, Offset);
		RandomOpponentpanelbuttons.DrawPanelButton(pointspritebatch, Offset);
		facebookpanelbuttons.DrawPanelButton(pointspritebatch, Offset);
		if (noplayerturnsleft != null)
		{
			noplayerturnsleft.DrawNoPlayerTunrms(facebookpanelbuttons.vLocation + Offset, pointspritebatch);
		}
		for (int i = 0; i < NemesisButtons.Count; i++)
		{
			NemesisButtons[i].DrawPanelButton(pointspritebatch, Offset);
		}
		backbtnmanager.DrawOpponentPickerButtonManager(pointspritebatch);
	}
}
