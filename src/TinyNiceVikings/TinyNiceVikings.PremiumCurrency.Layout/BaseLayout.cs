using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class BaseLayout
{
	protected const float LERP_SPEED = 4f;

	protected LerpHandler_Float yLerper;

	public UITiledFramebox frameBox;

	protected float initialYValue;

	public float lerpDelay = 0f;

	public bool lerpComplete = true;

	protected bool toShow = false;

	protected List<UIButton> buttons = null;

	public BaseLayout()
	{
		yLerper = new LerpHandler_Float();
		initialYValue = -0.5f * Sengine.ReferenceScreenRes.Y;
	}

	public virtual void LerpIn()
	{
		toShow = true;
		lerpComplete = false;
		float y = Sengine.ReferenceScreenRes.Y;
		yLerper.SetLerp(SetStartingSize: true, initialYValue, y * 0.5f, 4f);
	}

	public virtual void LerpOut()
	{
		toShow = false;
		lerpComplete = false;
		float y = Sengine.ReferenceScreenRes.Y;
		yLerper.SetLerp(SetStartingSize: false, y * 0.5f, initialYValue, 4f);
	}

	public bool IsShowing()
	{
		return toShow || !lerpComplete;
	}

	public bool IsLerpedIn()
	{
		return toShow && lerpComplete;
	}

	public virtual BUTTON_RESULT UpdateButtons(float DeltaTime, Player player)
	{
		return BUTTON_RESULT.NONE;
	}

	public virtual void AddKeyboardFocusTargets(List<KeyboardFocusTarget> targets)
	{
		if (!IsLerpedIn() || buttons == null)
		{
			return;
		}
		for (int i = 0; i < buttons.Count; i++)
		{
			UIButton button = buttons[i];
			if (button == null || !button.bActive || button.scale <= 0f)
			{
				continue;
			}
			targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.GetButtonScreenRect(button, Vector2.Zero), button.vLocation, useReleaseTap: true, useMultiTouchTap: false));
		}
	}

	public virtual void Update(float DeltaTime, Player player)
	{
		lerpDelay -= DeltaTime;
		if (!(lerpDelay > 0f))
		{
			lerpDelay = 0f;
			lerpComplete = yLerper.UpdateLerpHandler(DeltaTime);
			frameBox.vLocation.Y = yLerper.Value;
		}
	}

	protected bool ShouldNotDraw()
	{
		return !toShow && lerpComplete;
	}

	public virtual void Draw(SpriteBatch pointspritebatch)
	{
	}
}
