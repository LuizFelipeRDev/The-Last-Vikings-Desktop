using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.SmashFriendRelic.SmashWorld;

internal class SmashWorldButtonManager
{
	private UITextButton DoSmashButton;

	private UITextButton DoMercyButton;

	private LerpHandler_Float lerperLeft;

	private LerpHandler_Float LerperRight;

	private float LeftTimer;

	private float RightTimer;

	public SmashWorldButtonManager()
	{
		DoSmashButton = new UITextButton("SMASH RELIC!");
		DoSmashButton.vLocation.Y = 50f;
		DoMercyButton = new UITextButton("SHOW MERCY!");
		DoMercyButton.vLocation.Y = 50f;
		lerperLeft = new LerpHandler_Float();
		LerperRight = new LerpHandler_Float();
		lerperLeft.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		LerperRight.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
	}

	public void UpdateSmashWorldButtonManager(float LerperValue, Vector2 JPlinthLoc, Vector2 SPlinthLoc, Player player, out bool DidSmash, out bool DidShowMercy, bool ShowingEvent, float DeltaTime)
	{
		DidShowMercy = DoMercyButton.IsClicked(player.player.touchinput, new Vector2(JPlinthLoc.X + LerperValue + lerperLeft.Value, JPlinthLoc.Y));
		DidSmash = DoSmashButton.IsClicked(player.player.touchinput, new Vector2(SPlinthLoc.X - LerperValue + LerperRight.Value, SPlinthLoc.Y));
		if (RightTimer <= 0f)
		{
			LerperRight.UpdateLerpHandler(DeltaTime);
		}
		else
		{
			RightTimer -= DeltaTime;
		}
		if (LeftTimer <= 0f)
		{
			lerperLeft.UpdateLerpHandler(DeltaTime);
		}
		else
		{
			LeftTimer -= DeltaTime;
		}
		if (!ShowingEvent)
		{
			if (DidSmash)
			{
				lerperLeft.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
				RightTimer = 1f;
				LeftTimer = 0f;
				LerperRight.SetLerp(SetStartingSize: false, 0f, 1024f, 3f);
			}
			else if (DidShowMercy)
			{
				lerperLeft.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
				RightTimer = 0f;
				LeftTimer = 1f;
				LerperRight.SetLerp(SetStartingSize: false, 0f, 1024f, 3f);
			}
		}
		else
		{
			DidSmash = false;
			DidShowMercy = false;
		}
	}

	public void DrawSmashWorldButtonManager(SpriteBatch pointbatch, float LerperValue, Vector2 JPlinthLoc, Vector2 SPlinthLoc)
	{
		DoMercyButton.DrawButton(pointbatch, new Vector2(LerperValue + JPlinthLoc.X + lerperLeft.Value, JPlinthLoc.Y));
		DoSmashButton.DrawButton(pointbatch, new Vector2(SPlinthLoc.X - LerperValue + LerperRight.Value, SPlinthLoc.Y));
	}
}
