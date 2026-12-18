using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Boats;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.GenericUI.AlchemistTopUp;
using TinyNiceVikings.TownMenu.BoatYard.BYardFrame.AllBoats;
using TinyNiceVikings.TownMenu.BoatYard.BYardFrame.BoatNotUnlocked;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame.RevisedBYFrame;

internal class RevisedBYframemanager
{
	private MainFrame mainframe;

	private QMButton qmbtn;

	private CostLayout costlayout;

	private bool WaitingToResetView;

	internal static bool HasBeenToRevealManager;

	private BoatNotUnlockedManager boatnotunlockedmanager;

	private bool UsingAllBoats;

	private AllBoatsUpgradedAndPurchaseManager allboatsunlockedmanager;

	private readonly List<KeyboardFocusTarget> focusTargets = new List<KeyboardFocusTarget>();

	public RevisedBYframemanager(Player player)
	{
		MakeNew(player);
	}

	private void MakeNew(Player player)
	{
		mainframe = new MainFrame();
		qmbtn = new QMButton();
		costlayout = new CostLayout(player, qmbtn.questionmarkbutton.vLocation);
		HasBeenToRevealManager = false;
		UsingAllBoats = false;
		if (!costlayout.seatorboatcost.NextBoatHasBeenUnlcokedThroughtGuardian && costlayout.seatorboatcost.CurrentBoatAtMaxSeats)
		{
			if (player.boatdatamanager.GetMostRecentlySelectedBoatData().ThisBoatType < BoatType.FourteenthBoat_Griffin)
			{
				boatnotunlockedmanager = new BoatNotUnlockedManager(player, costlayout.seatorboatcost.nextboattype, qmbtn.questionmarkbutton.vLocation.Y);
				return;
			}
			UsingAllBoats = true;
			allboatsunlockedmanager = new AllBoatsUpgradedAndPurchaseManager(player, qmbtn.questionmarkbutton.vLocation.Y);
		}
	}

	public void UpdateRevisedBYframemanager(float DeltaTime, Vector2 Offset, Player player, out bool TouchedQuestion)
	{
		if (AlchemistTopUpButton.ForceResetViewNow)
		{
			AlchemistTopUpButton.ForceResetViewNow = false;
			MakeNew(player);
		}
		if (WaitingToResetView && HasBeenToRevealManager)
		{
			MakeNew(player);
		}
		RegisterKeyboardFocus(player, Offset);
		qmbtn.UpdateQMButton(DeltaTime, player, Offset, out TouchedQuestion);
		if (TouchedQuestion)
		{
			player.player.touchinput.MultiTouchTapArray[0] = new Vector2(-1000f, -1000f);
		}
		if (UsingAllBoats)
		{
			allboatsunlockedmanager.UpdateAllBoatsUpgradedAndPurchaseManager(DeltaTime);
		}
		else if (boatnotunlockedmanager != null)
		{
			boatnotunlockedmanager.UpdateBoatNotUnlockedManager(DeltaTime);
		}
		else if (costlayout.UpdateCostLayout(Offset, DeltaTime, player))
		{
			player.player.touchinput.MultiTouchTapArray[0] = new Vector2(-1000f, -1000f);
			WaitingToResetView = true;
		}
	}

	private void RegisterKeyboardFocus(Player player, Vector2 Offset)
	{
		focusTargets.Clear();
		if (Offset.X == 0f)
		{
			qmbtn.AddKeyboardFocusTargets(Offset, focusTargets);
			if (!UsingAllBoats && boatnotunlockedmanager == null)
			{
				costlayout.AddKeyboardFocusTargets(Offset, focusTargets);
			}
		}
		KeyboardFocusManager.UpdatePanel("BoatYard", player, focusTargets);
	}

	public void DrawRevisedBYframemanager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		mainframe.DrawMainFrame(pointspritebatch, Offset);
		qmbtn.DrawQMButton(pointspritebatch, Offset);
		if (UsingAllBoats)
		{
			allboatsunlockedmanager.DrawAllBoatsUpgradedAndPurchaseManager(pointspritebatch, Offset);
		}
		else if (boatnotunlockedmanager != null)
		{
			boatnotunlockedmanager.DrawBoatNotUnlockedManager(pointspritebatch, Offset);
		}
		else
		{
			costlayout.DrawCostLayout(pointspritebatch, Offset);
		}
	}
}
