using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.TownMenu.LootVault.LootLayout;

internal class LootItemGhostComponent
{
	private GameObject drawable;

	private GameObject oscillateEffect;

	private GameObject whiteFlashEffect;

	private Vector2 oscillateEffectOffset;

	private PopLerper whiteFlashAlphaLerper;

	private POPLERPER_STATUS lastKnownLerperStatus;

	private bool instantTransition;

	private float xOscillationTime;

	private float yOscillationTime;

	private float xOscillationMagnitude;

	private float yOscillationMagnitude;

	public bool isDrawingOscillateEffect = true;

	public LootItemGhostComponent(Rectangle _whiteFlashDrawRect, Rectangle _ghostDrawRect, Vector2 _drawOrigin, float _scale, float _zDepth, float _delay, bool _instant)
	{
		drawable = new GameObject();
		drawable.DrawRect = _ghostDrawRect;
		drawable.scale = _scale;
		drawable.DrawOrigin = _drawOrigin;
		drawable.fTargetRed = (drawable.fRed = 0.4f);
		drawable.fTargetGreen = (drawable.fGreen = 1f);
		drawable.fTargetBlue = (drawable.fBlue = 0.6f);
		drawable.fAlpha = UtilityFunction.GetRandomFloatRange(0.5f, 1f);
		drawable.SetZDepth(_zDepth);
		oscillateEffect = new GameObject();
		oscillateEffect.DrawRect = _ghostDrawRect;
		oscillateEffect.scale = _scale;
		oscillateEffect.DrawOrigin = _drawOrigin;
		oscillateEffect.fTargetRed = (oscillateEffect.fRed = 0.4f);
		oscillateEffect.fTargetGreen = (oscillateEffect.fGreen = 0.6f);
		oscillateEffect.fTargetBlue = (oscillateEffect.fBlue = 1f);
		oscillateEffect.fAlpha = (float)Game1.Rnd.NextDouble();
		oscillateEffect.SetZDepth(_zDepth);
		xOscillationTime = 0f;
		yOscillationTime = 0f;
		oscillateEffectOffset = new Vector2(0f, 0f);
		float randomFloatRange = UtilityFunction.GetRandomFloatRange(3f, 6f);
		xOscillationMagnitude = ((Game1.Rnd.Next() % 2 == 0) ? randomFloatRange : (0f - randomFloatRange));
		yOscillationMagnitude = ((Game1.Rnd.Next() % 2 == 0) ? (xOscillationMagnitude * 0.5f) : (0f - xOscillationMagnitude * 0.5f));
		whiteFlashEffect = new GameObject();
		whiteFlashEffect.DrawRect = _whiteFlashDrawRect;
		whiteFlashEffect.scale = _scale;
		whiteFlashEffect.DrawOrigin = _drawOrigin;
		whiteFlashEffect.fTargetRed = (whiteFlashEffect.fTargetRed = 1f);
		whiteFlashEffect.fTargetGreen = (whiteFlashEffect.fGreen = 1f);
		whiteFlashEffect.fTargetBlue = (whiteFlashEffect.fBlue = 1f);
		whiteFlashEffect.fTargetAlpha = (whiteFlashEffect.fAlpha = 0f);
		whiteFlashEffect.SetZDepth(_zDepth);
		instantTransition = _instant;
		whiteFlashAlphaLerper = new PopLerper(0f, 0.7f, 0f, 0.4f, 0.2f, instantTransition ? 0f : _delay);
	}

	public void FadeOut(bool _instant)
	{
		drawable.fTargetAlpha = 0f;
		oscillateEffect.fTargetAlpha = 0f;
		if (_instant)
		{
			drawable.fAlphaTransitionTime = 1E-45f;
			oscillateEffect.fAlphaTransitionTime = 1E-45f;
		}
		else
		{
			drawable.fAlphaTransitionTime = 0.61f;
			oscillateEffect.fAlphaTransitionTime = 0.61f;
		}
		whiteFlashAlphaLerper.Init(whiteFlashAlphaLerper.CurrentValue, 0f, 0f, 0.4f, 0.2f, 0f);
	}

	public void UpdateLootItemGhostComponent(float _deltaTime)
	{
		lastKnownLerperStatus = whiteFlashAlphaLerper.OnUpdate(_deltaTime);
		if (drawable.fTargetAlpha > 1E-45f)
		{
			drawable.AlphaCycle(0.61f, 0.8f, 0.5f);
		}
		drawable.UpdateColours(_deltaTime);
		if (isDrawingOscillateEffect)
		{
			if (oscillateEffect.fTargetAlpha > 1E-45f)
			{
				oscillateEffect.AlphaCycle(2f, 0.6f, 0.3f);
			}
			oscillateEffect.UpdateColours(_deltaTime);
			oscillateEffectOffset.X = xOscillationMagnitude * SinOscillator.OscillateWithSin(ref xOscillationTime, 0.8f, _deltaTime);
			oscillateEffectOffset.Y = yOscillationMagnitude * SinOscillator.OscillateWithSin(ref yOscillationTime, 0.9f, _deltaTime);
		}
	}

	public bool IsWhiteFlashEffectPastPeak()
	{
		return lastKnownLerperStatus == POPLERPER_STATUS.REACHED_PEAK_THIS_FRAME || lastKnownLerperStatus == POPLERPER_STATUS.LERPING_TOWARD_END || lastKnownLerperStatus == POPLERPER_STATUS.REACHED_END_THIS_FRAME || lastKnownLerperStatus == POPLERPER_STATUS.COMPLETED;
	}

	public void DrawLootItemGhostComponent(SpriteBatch _targetSpriteBatch, Vector2 _position)
	{
		if (IsWhiteFlashEffectPastPeak())
		{
			if (isDrawingOscillateEffect)
			{
				oscillateEffect.vLocation = _position + oscillateEffectOffset;
				oscillateEffect.WorldOffsetDistanceDraw(_targetSpriteBatch, AssetContainer.SpriteSheet, CheckCull: true, UseZDepthForScale: false, XOnly: true);
			}
			drawable.vLocation = _position;
			drawable.WorldOffsetDistanceDraw(_targetSpriteBatch, AssetContainer.SpriteSheet, CheckCull: true, UseZDepthForScale: false, XOnly: true);
		}
		if (!instantTransition)
		{
			whiteFlashEffect.vLocation = _position;
			whiteFlashEffect.fAlpha = whiteFlashAlphaLerper.CurrentValue;
			whiteFlashEffect.WorldOffsetDistanceDraw(_targetSpriteBatch, AssetContainer.SpriteSheet, CheckCull: true, UseZDepthForScale: false, XOnly: true);
		}
	}
}
