using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI.AlchemistTopUp.AlchemistBuyPanel;

namespace TinyNiceVikings.GenericUI.AlchemistTopUp.AlchemistInfo;

internal class AlchemistInfoManager
{
	private bool Exiting = false;

	private AlchemistGuy alchemistguy;

	private Vector2 Offset;

	private LerpHandler_Float lerper;

	private float Timer;

	private static bool IsWaitingForIAP;

	private bool CanAffordToTopUp;

	private bool IsSHowingIntro;

	private int HCSCost;

	private BuyPanelManager buypanelmanager;

	public AlchemistInfoManager(Player player)
	{
		HCSCost = AlchemistTopUpButton.acdc.GetHCS();
		if (player.inventory.Gipc(VallidateValue: true) >= HCSCost)
		{
			CanAffordToTopUp = true;
		}
		else
		{
			CanAffordToTopUp = false;
		}
		Offset = Vector2.Zero;
		alchemistguy = new AlchemistGuy(CanAffordToTopUp);
		lerper = new LerpHandler_Float();
		buypanelmanager = new BuyPanelManager(CanAffordToTopUp);
	}

	public void AddKeyboardFocusTargets(List<KeyboardFocusTarget> targets)
	{
		if (Exiting)
		{
			return;
		}
		buypanelmanager.AddKeyboardFocusTargets(targets);
	}

	public bool UpdateAlchemistInfoManager(float DeltaTIme, Player player)
	{
		Timer += DeltaTIme;
		bool result = false;
		bool ForceExit;
		bool flag = buypanelmanager.UpdateBuyPanelManager(DeltaTIme, player, CanAffordToTopUp, out ForceExit);
		if (flag)
		{
		}
		alchemistguy.UpdateAlchemistGuy(DeltaTIme, player);
		if ((player.player.touchinput.MultiTouchTapArray[0].X >= 0f && !Exiting) || (player.inputmap.BackTapped && !Exiting) || (flag && !Exiting) || ForceExit)
		{
			player.inputmap.ConsumBackButton();
			Exiting = true;
			alchemistguy.StopTalking();
			result = true;
			lerper.SetLerp(SetStartingSize: true, 0f, -1024f, 3f, ForceResetSpeed: true);
			buypanelmanager.BegindExit();
		}
		lerper.UpdateLerpHandler(DeltaTIme);
		Offset = new Vector2(lerper.Value, 0f);
		return result;
	}

	public void DrawAlchemistInfoManager(SpriteBatch pointspritebatch)
	{
		alchemistguy.DrawAlchmeistGuy(pointspritebatch, Offset);
		buypanelmanager.DrawBuyPanelManager(pointspritebatch);
	}
}
