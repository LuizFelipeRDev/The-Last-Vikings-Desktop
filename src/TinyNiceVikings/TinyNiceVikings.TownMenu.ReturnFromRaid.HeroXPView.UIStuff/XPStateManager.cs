using Microsoft.Xna.Framework;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff;

internal class XPStateManager
{
	public bool State_BarAndCounterAreUpdating;

	public bool LerpOnIsComplete;

	private float UsefulTimer;

	public bool SetAutoCompleteBar;

	public bool BarIsComplete;

	public bool EntireSequenceIsComplete;

	public XPStateManager()
	{
		State_BarAndCounterAreUpdating = false;
		LerpOnIsComplete = false;
		SetAutoCompleteBar = false;
		BarIsComplete = false;
	}

	public void UpdateXPStateManager(Player player, Vector2 Offset, float DeltaTime)
	{
		UsefulTimer += DeltaTime;
		if (Offset.Y == 0f && !LerpOnIsComplete)
		{
			LerpOnIsComplete = false;
		}
		if (!State_BarAndCounterAreUpdating && (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || UsefulTimer > 0f))
		{
			State_BarAndCounterAreUpdating = true;
			UsefulTimer = 5f;
		}
		if (State_BarAndCounterAreUpdating && !BarIsComplete && player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			SetAutoCompleteBar = true;
			BarIsComplete = true;
		}
	}
}
