using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.RewardsScreen.RewardVerify;

internal class TimeOutManager
{
	private UITextButton backtn;

	private float TimeOutTimer;

	private LerpHandler_Float lerper;

	private bool HasTimedOut;

	public TimeOutManager()
	{
		backtn = ButtonGetter.GetBackButton();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 300f, 0f, 3f);
		HasTimedOut = false;
	}

	public void SetCompletedRewards()
	{
		HasTimedOut = true;
	}

	public bool UpdateTimeOutManager(float DeltaTime, out bool TimeOut, Player player)
	{
		bool flag = false;
		TimeOut = false;
		TimeOutTimer += DeltaTime;
		if (TimeOutTimer > 9f && !HasTimedOut)
		{
			TimeOut = true;
			HasTimedOut = true;
		}
		if (HasTimedOut)
		{
			lerper.UpdateLerpHandler(DeltaTime);
		}
		if (lerper.Value == 0f && HasTimedOut)
		{
			flag = backtn.IsClicked(player.player.touchinput, Vector2.Zero, 10f, 10f);
			if (flag)
			{
				lerper.SetLerp(SetStartingSize: false, 0f, 300f, 3f);
			}
		}
		return flag;
	}

	public void DrawTimeOutManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (HasTimedOut)
		{
			backtn.DrawButton(pointspritebatch, new Vector2(0f, lerper.Value) + Offset);
		}
	}
}
