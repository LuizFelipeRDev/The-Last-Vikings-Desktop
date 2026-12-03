using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.IntroCutScene;

internal class SkipButton
{
	private UITextButton btn;

	private Vector2 LerpOffset;

	private LerpHandler_Float lerper;

	private bool IsActive;

	private bool Exiting;

	public SkipButton(Player player)
	{
		IsActive = false;
		IsActive = true;
		btn = new UITextButton("SKIP", 0.666666f);
		btn.vLocation = new Vector2(1024f - 100f * Sengine.ScreenRationReductionMultiplier.Y, 80f * Sengine.ScreenRationReductionMultiplier.Y);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -200f, 0f, 4f);
		LerpOffset = new Vector2(0f, lerper.Value);
		Exiting = false;
	}

	public bool UpdateSkipButton(float DeltaTime, Player player)
	{
		bool flag = false;
		if (IsActive)
		{
			lerper.UpdateLerpHandler(DeltaTime);
		}
		else if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			IsActive = true;
		}
		LerpOffset = new Vector2(0f, lerper.Value);
		if (lerper.Value == 0f && !Exiting && (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || player.inputmap.BackTapped))
		{
			flag = MathStuff.CheckPointCollision(CollisionFromCentre: true, new Vector2(950f, 80f), 1f, 148f, 160f, player.player.touchinput.MultiTouchTapArray[0]);
			if (flag || player.inputmap.BackTapped)
			{
				flag = true;
				Exiting = true;
			}
			player.inputmap.ConsumBackButton();
		}
		return flag;
	}

	public void DrawSkipButton(SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawTextWithDropShadow(Localization.GetText(732), AssetContainer.TextScaleFour, new Vector2(1000f, 20f + lerper.Value), Color.White, 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: true);
	}
}
