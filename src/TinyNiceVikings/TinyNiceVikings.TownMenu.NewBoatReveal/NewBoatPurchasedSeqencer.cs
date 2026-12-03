using SEngine;

namespace TinyNiceVikings.TownMenu.NewBoatReveal;

internal class NewBoatPurchasedSeqencer
{
	private NEWBOATREVEALSTATE revealstate;

	private float StartTimer;

	public NewBoatPurchasedSeqencer()
	{
		revealstate = NEWBOATREVEALSTATE.WaitingToStart;
	}

	public void UpdateNewBoatPurchasedSeqencer(float DeltaTime, out bool StartArmyRunningNow, bool ArmyisOnBoat, out bool StartFishermenSailingNow, out bool ThrowNewBoatNow, out bool DoCameraZoomOutNow, out bool StartTalkingNow)
	{
		StartArmyRunningNow = false;
		StartFishermenSailingNow = false;
		ThrowNewBoatNow = false;
		DoCameraZoomOutNow = false;
		StartTalkingNow = false;
		if (revealstate == NEWBOATREVEALSTATE.WaitingToStart)
		{
			StartTimer += DeltaTime;
			if (StartTimer > 1f)
			{
				StartArmyRunningNow = true;
				StartTimer = 0f;
				revealstate = NEWBOATREVEALSTATE.StartRunningInFishermen;
			}
		}
		else if (revealstate == NEWBOATREVEALSTATE.StartRunningInFishermen)
		{
			if (ArmyisOnBoat)
			{
				revealstate = NEWBOATREVEALSTATE.SailOutOldBoat;
				StartFishermenSailingNow = true;
			}
		}
		else if (revealstate == NEWBOATREVEALSTATE.SailOutOldBoat)
		{
			StartTimer += DeltaTime;
			if (StartTimer > 1f)
			{
				revealstate = NEWBOATREVEALSTATE.StartedThrow;
				ThrowNewBoatNow = true;
				StartTimer = 0f;
			}
		}
		else if (revealstate == NEWBOATREVEALSTATE.StartedThrow)
		{
			StartTimer += DeltaTime;
			if (StartTimer > 1f)
			{
				DoCameraZoomOutNow = true;
				revealstate = NEWBOATREVEALSTATE.StartedZoomOut;
			}
		}
		else if (revealstate == NEWBOATREVEALSTATE.StartedZoomOut && Sengine.WorldOriginandScale.Z == Sengine.TargetWorldOriginandScale.Z)
		{
			revealstate = NEWBOATREVEALSTATE.StartedTalking;
			StartTalkingNow = true;
			StartTimer = 0f;
		}
	}
}
