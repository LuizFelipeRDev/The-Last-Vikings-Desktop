using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Camera;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GachaRevealScreen;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.TextBoxBuutons;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.DiceRoller;

internal class DiceRollManager
{
	private RollingDice rollingdice;

	private TapReminder tapreminder;

	private LerpHandler_Float lerper;

	public Vector2 Offset;

	private GachaRevealManager gacharevealmanager;

	public bool IsSHowingReval;

	private float StopTimer;

	private bool WaitingToShowReveal;

	public DiceRollManager()
	{
		IsSHowingReval = false;
		TravellingMerchantGuy.StartedRoll = true;
		tapreminder = new TapReminder();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
		rollingdice = new RollingDice();
		CameraManager.SetCameraPositionWithLerp(new Vector3(200f, Sengine.TargetWorldOriginandScale.Y, Sengine.TargetWorldOriginandScale.Z), 2f);
		WaitingToShowReveal = false;
	}

	public int UpdateDiceRollManager(float DeltaTime, float SidewaysLerperForSubScreenValue, Player player, out bool ResetViewAndLerpNow, out bool GachaFullyComplete, TravellingSalesmanScheduler travellingSalesmanScheduler, out bool RollStopped, HSData hsdata)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		ResetViewAndLerpNow = false;
		GachaFullyComplete = false;
		RollStopped = false;
		bool PlayerStoppedRoll = false;
		int num = rollingdice.UpdateRollingDice(DeltaTime, out PlayerStoppedRoll, player, SidewaysLerperForSubScreenValue + 1024f == 0f);
		if (PlayerStoppedRoll && !WaitingToShowReveal)
		{
			TravellingMerchantGuy.FinishedRoll = true;
			num = player.checkInSystem.GetNextDrop(ReturnValue_DoNotConsume: true);
			rollingdice.SetRoll(num);
			WaitingToShowReveal = true;
			StopTimer = 1f;
			player.player.touchinput.EmptyTouchInput();
			RollStopped = true;
		}
		if (WaitingToShowReveal && !IsSHowingReval)
		{
			StopTimer -= DeltaTime;
			if (StopTimer <= 0f || player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
			{
				int nextDrop = player.checkInSystem.GetNextDrop(ReturnValue_DoNotConsume: false);
				GachaPair gachaPair = new GachaPair();
				gachaPair.CountOrIndex = travellingSalesmanScheduler.mbox.mbps[nextDrop].Index;
				gachaPair.Weapon_Or_Hero_Or_Pet_Level = travellingSalesmanScheduler.mbox.mbps[nextDrop].Level;
				if (travellingSalesmanScheduler.mbox.mbps[nextDrop].Index < player.herostatusinfo.herostatuses.Length && player.herostatusinfo.herostatuses[travellingSalesmanScheduler.mbox.mbps[nextDrop].Index].Getherocollectedstatus() != HeroCollectedState.NeverBeenFound)
				{
					bool flag = false;
					int num2 = 0;
					if (player.herostatusinfo.herostatuses[travellingSalesmanScheduler.mbox.mbps[nextDrop].Index].GetAsscensionLevel() < travellingSalesmanScheduler.mbox.mbps[nextDrop].Level)
					{
						while (!flag)
						{
							num2++;
							player.herostatusinfo.herostatuses[travellingSalesmanScheduler.mbox.mbps[nextDrop].Index].LevelUpThisHero(travellingSalesmanScheduler.mbox.mbps[nextDrop].Index, player, Force: true);
							if (player.herostatusinfo.herostatuses[travellingSalesmanScheduler.mbox.mbps[nextDrop].Index].GetAsscensionLevel() >= travellingSalesmanScheduler.mbox.mbps[nextDrop].Level)
							{
								flag = true;
							}
							if (num2 > 10)
							{
								flag = true;
							}
						}
					}
				}
				gachaPair.SetHeroType(player, hsdata, DropLocation.HyperPremium);
				gachaPair.SetGachaType(GACHATYPE.Hero);
				gachaPair.rarity_droptype = hsdata.GetHeroRarity((HEROTYPE)gachaPair.CountOrIndex);
				gacharevealmanager = new GachaRevealManager(gachaPair, player);
				IsSHowingReval = true;
				WaitingToShowReveal = false;
			}
		}
		if (IsSHowingReval)
		{
			GachaFullyComplete = gacharevealmanager.UpdateGachaRevealManager(DeltaTime, player);
			if (gacharevealmanager.StartedExitThisFrame)
			{
				ResetViewAndLerpNow = true;
			}
		}
		return num;
	}

	public void DrawDiceRollManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		rollingdice.DrawRollingDice(pointspritebatch, Offset);
	}

	public void PostDraw(SpriteBatch pointspritebatch)
	{
		if (IsSHowingReval)
		{
			gacharevealmanager.DrawGachaRevealManager(pointspritebatch);
		}
	}
}
