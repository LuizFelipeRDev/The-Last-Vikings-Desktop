using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Camera;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Iap;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.MercenaryGacha.BarrysStuff;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.VomitBalls;

internal class VomitBallManager
{
	private List<VomitBall> vomitballs;

	private bool Active;

	private bool SomethingHasBeenPressed;

	private bool IsExiting;

	public int SelectedGacha;

	public bool GettingReadyToBuy;

	private float GettingReadyToBuyTimer;

	private bool HoldOffVomitForTutorial;

	private LootType? PendingResourceChoice;

	public VomitBallManager()
	{
		Active = false;
	}

	public void StartVomit(Vector2 BoatFaceLocationInWorldSpace, BlackHandGacha blackhandgacha, Player player, int TalkIndexForTutorial)
	{
		HoldOffVomitForTutorial = false;
		SelectedGacha = -1;
		SomethingHasBeenPressed = false;
		Active = true;
		CameraManager.SetCameraPositionWithLerp(new Vector3(8300f, Sengine.WorldOriginandScale.Y, Sengine.WorldOriginandScale.Z), 1f);
		vomitballs = new List<VomitBall>();
		GettingReadyToBuy = false;
		GettingReadyToBuyTimer = 0f;
		int count = blackhandgacha.gachapairs.Count;
		for (int i = 0; i < count; i++)
		{
			VomitBall vomitBall = new VomitBall(count, i, BoatFaceLocationInWorldSpace, player.checkInSystem.GetAndSetGacha(i), player);
			if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowBarry)
			{
				if (TalkIndexForTutorial >= 2)
				{
					HoldOffVomitForTutorial = true;
					vomitBall.SetForTutorial();
				}
				else
				{
					vomitBall.SetForTutorial(i < 2);
				}
			}
			vomitballs.Add(vomitBall);
		}
	}

	/// <summary>
	/// The resource ball picker finished: store the picked resource so the
	/// purchase runs on the next update instead of on the tap itself.
	/// </summary>
	public void SetResourceChoice(LootType loottype)
	{
		PendingResourceChoice = loottype;
	}

	/// <summary>
	/// Opening the picker keeps the tap consumed so the other balls ignore the
	/// same release; a picker closed without a choice must let the player tap
	/// the resource ball again.
	/// </summary>
	public void RearmTaps()
	{
		SomethingHasBeenPressed = false;
	}

	public bool updateVomitBallManager(float DeltaTime, Player player, int TalkIndexForTutorial, ref bool VomitIsActive, ref BarrysSTuffManager barrysstuffmanager)
	{
		bool result = false;
		bool flag = false;
		SpendResourceChoice(player);
		if (Active)
		{
			for (int i = 0; i < vomitballs.Count; i++)
			{
				bool PressedINfo;
				bool flag2 = vomitballs[i].UpdateVomitBall(DeltaTime, player, ref SomethingHasBeenPressed, out PressedINfo);
				if (vomitballs[i].vomitballlerper.IsActive)
				{
					flag = true;
				}
				if (PressedINfo && !IsExiting && !GettingReadyToBuy && barrysstuffmanager == null)
				{
					barrysstuffmanager = new BarrysSTuffManager(i, player);
				}
				if (!flag2 || IsExiting || GettingReadyToBuy || barrysstuffmanager != null)
				{
					continue;
				}
				if (i == 0 && player.inventory.Gipc() >= vomitballs[i].gacha.HackSilverCost)
				{
					// The resource ball opens a picker first: the player picks
					// wood, nails, rope or cloth before any hack silver moves.
					// The tap stays consumed while the picker is open and is
					// re-armed when it closes without a choice.
					barrysstuffmanager = new BarrysSTuffManager(i, player, ChooseResource: true);
					continue;
				}
				TryPurchaseBall(i, player);
			}
			if (GettingReadyToBuy)
			{
				float num = 0.3f;
				if (GettingReadyToBuyTimer < num)
				{
					GettingReadyToBuyTimer += DeltaTime;
					if (GettingReadyToBuyTimer >= num)
					{
						result = true;
					}
				}
			}
			if (!flag)
			{
				VomitIsActive = false;
			}
		}
		if (HoldOffVomitForTutorial && TalkIndexForTutorial > 4)
		{
			HoldOffVomitForTutorial = false;
			for (int k = 0; k < vomitballs.Count; k++)
			{
				vomitballs[k].SetForTutorial(DeactivateRatherThanAddTapHint: false, DeactivateTutorial: true);
			}
		}
		return result;
	}

	/// <summary>
	/// Applies the resource picked on the ghost ship chooser and pays for the
	/// resource ball. The cost check runs again, but the chooser only opens
	/// when the player can afford it.
	/// </summary>
	private void SpendResourceChoice(Player player)
	{
		if (!PendingResourceChoice.HasValue || !Active || GettingReadyToBuy || IsExiting || vomitballs == null || vomitballs.Count == 0)
		{
			return;
		}
		LootType chosen = PendingResourceChoice.Value;
		PendingResourceChoice = null;
		vomitballs[0].gacha.loottype = chosen;
		TryPurchaseBall(0, player);
	}

	private void TryPurchaseBall(int i, Player player)
	{
		if (player.inventory.Gipc() < vomitballs[i].gacha.HackSilverCost)
		{
			if (Game1.iapmanager == null)
			{
				Game1.iapmanager = new IAPManager();
			}
			if (Game1.iapmanager.GetCanPurchase())
			{
				PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.IAPOnly);
				return;
			}
			LOCALMESSAGE_PurchaseCannotBeTried messageToAdd = new LOCALMESSAGE_PurchaseCannotBeTried();
			PendingMessages.AddNewmessage(messageToAdd, player);
			return;
		}
		if (player.inventory.Spc(vomitballs[i].GetHackSIlverCost(), (PcLoc)i))
		{
			if (i == 0)
			{
				player.checkInSystem.bpred_Res.RemoveAt(0);
			}
			if (i == 1)
			{
				player.checkInSystem.bpred_Gold.RemoveAt(0);
			}
			if (i == 2)
			{
				player.checkInSystem.bpred_Hero.RemoveAt(0);
			}
			GettingReadyToBuy = true;
			player.stats.OpenPremiumGacha(i);
			player.annalyicsSaveFlags.OpenedPremiumGacha();
			for (int j = 0; j < vomitballs.Count; j++)
			{
				if (j != i)
				{
					vomitballs[j].CancelThisEntry();
					continue;
				}
				vomitballs[i].CancelThisEntry(Instant: false);
				SelectedGacha = i;
			}
			return;
		}
		player.stats.CheatIndex = CheatType.ClickedUseHackSilver_WhenTheyDidntHaveEnough;
		PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.IAPOnly);
	}

	public void PreDrawVomitBallManager(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			for (int i = 0; i < vomitballs.Count; i++)
			{
				vomitballs[i].PreDrawVomitBall(pointspritebatch);
			}
		}
	}

	public void DrawVomitBallManager(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			for (int i = 0; i < vomitballs.Count; i++)
			{
				vomitballs[i].DrawVomitBall(pointspritebatch);
			}
		}
	}
}
