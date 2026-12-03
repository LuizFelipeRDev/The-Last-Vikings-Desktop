using SEngine;

namespace TinyNiceVikings.TownMenu.NewBoatReveal;

internal class BoatSeatRevealSequencer
{
	private REVEALSTATE revealstate;

	private float StartTimer;

	public BoatSeatRevealSequencer()
	{
		revealstate = REVEALSTATE.WaitingToStart;
	}

	public void UpdateBoatSeatRevealSequencer(float DeltaTime, out bool StartFadeNow, bool AlphaFadeIsComplete, out bool ThrowBoatNow, out bool DoCameraZoomOutNow, out bool StartTalkingNow)
	{
		StartFadeNow = false;
		ThrowBoatNow = false;
		DoCameraZoomOutNow = false;
		StartTalkingNow = false;
		if (revealstate == REVEALSTATE.WaitingToStart)
		{
			StartTimer += DeltaTime;
			if (StartTimer > 1f)
			{
				StartFadeNow = true;
				revealstate = REVEALSTATE.StartedAlphaThingWithIcon;
				StartTimer = 0f;
			}
		}
		else if (revealstate == REVEALSTATE.StartedAlphaThingWithIcon)
		{
			if (AlphaFadeIsComplete)
			{
				StartTimer = 0f;
				ThrowBoatNow = true;
				revealstate = REVEALSTATE.StartedThrow;
			}
		}
		else if (revealstate == REVEALSTATE.StartedThrow)
		{
			StartTimer += DeltaTime;
			if (StartTimer > 0.8f)
			{
				DoCameraZoomOutNow = true;
				revealstate = REVEALSTATE.StartedZoomOut;
				StartTimer = 0f;
			}
		}
		else if (revealstate == REVEALSTATE.StartedZoomOut && Sengine.WorldOriginandScale.Z == Sengine.TargetWorldOriginandScale.Z)
		{
			revealstate = REVEALSTATE.StartedTalking;
			StartTalkingNow = true;
			StartTimer = 0f;
		}
	}
}
