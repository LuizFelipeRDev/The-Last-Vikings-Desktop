using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.PremiumCurrency.Layout.SubLayout;

internal class BaseSubLayout
{
	private const float FRAME_TOP_OFFSET = 60f;

	protected GameObject greyBg;

	protected float greyBgHeight = 0f;

	protected UITiledFramebox framebox;

	protected Vector2 vLocation;

	public BaseSubLayout(BaseLayout layout, float height)
	{
		framebox = layout.frameBox;
		greyBgHeight = height * Sengine.ScreenRatioUpwardsMultiplier.Y;
		greyBg = new GameObject();
		greyBg.DrawRect = Game1.WHitePixelRect;
		greyBg.DrawOrigin.X = (float)greyBg.DrawRect.Width / 2f;
		greyBg.DrawOrigin.Y = 0f;
		greyBg.SetAllColours(10f / 51f, 0.1764706f, 12f / 85f);
	}

	protected void DrawGreyBackground(SpriteBatch pointspritebatch)
	{
		Vector2 topScreenPos = framebox.GetTopScreenPos();
		float x = framebox.GetTotalWidth() - 98f;
		greyBg.Draw(pointspritebatch, AssetContainer.SpriteSheet, vLocation, new Vector2(x, greyBgHeight));
	}

	public virtual void Update(Player player)
	{
	}

	public virtual void AddKeyboardFocusTargets(List<KeyboardFocusTarget> targets)
	{
	}

	public virtual BUTTON_RESULT UpdateButtons(Player player)
	{
		return BUTTON_RESULT.NONE;
	}

	public virtual void Draw(SpriteBatch pointspritebatch)
	{
		vLocation = framebox.GetTopScreenPos();
		vLocation.Y += 60f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}
}
