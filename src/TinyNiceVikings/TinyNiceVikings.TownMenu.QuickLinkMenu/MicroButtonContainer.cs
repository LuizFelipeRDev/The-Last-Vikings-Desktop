using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.QuickLinkMenu;

internal class MicroButtonContainer
{
	private float DelayTime;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	public ButtonTypeForSubMeny buttontype;

	private QuickButton quickbutton;

	private bool Exiting;

	private static float OffscreenLoc = 300f;

	private static float LerpPaueTime = 0.02f;

	/// <summary>True once the button has finished sliding in and can be picked.</summary>
	internal bool IsReadyForSelection => !Exiting && DelayTime <= 0f && lerper.Value == 0f;

	internal void SetFocused(bool focused)
	{
		quickbutton.SetFocused(focused);
	}

	public MicroButtonContainer(int Index, ButtonTypeForSubMeny _buttontype)
	{
		buttontype = _buttontype;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, OffscreenLoc, 0f, 3f);
		Offset = new Vector2(lerper.Value, 0f);
		DelayTime = Index;
		DelayTime *= LerpPaueTime;
		quickbutton = new QuickButton(200f, SubMenuBtns.GetButtonTypeForSubMenyToName(_buttontype));
		quickbutton.vLocation = new Vector2(900f, 50f + (float)(Index * 60) * Sengine.ScreenRatioUpwardsMultiplier.Y);
	}

	public void StartExit(int ExitIndex)
	{
		Exiting = true;
		lerper.SetLerp(SetStartingSize: false, 0f, OffscreenLoc, 3f);
		DelayTime = ExitIndex;
		DelayTime *= LerpPaueTime;
	}

	public bool UpdateMicroButtonContainer(float DeltaTime, Player player)
	{
		bool result = false;
		if (DelayTime > 0f)
		{
			DelayTime -= DeltaTime;
		}
		else
		{
			lerper.UpdateLerpHandler(DeltaTime);
			Offset = new Vector2(lerper.Value, 0f);
			result = quickbutton.UpdateQuickButton(player, Offset);
		}
		return result;
	}

	public void DrawMicroButtonContainer(SpriteBatch pointspritebatch)
	{
		quickbutton.DrawQuickButton(pointspritebatch, Offset);
	}
}
