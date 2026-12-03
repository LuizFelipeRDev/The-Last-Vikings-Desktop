using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Cropper;

internal class CropLines
{
	private GameObject m_cropLeftEdge;

	private GameObject m_cropRightEdge;

	private GameObject m_cropTopEdge;

	private GameObject m_cropBottomEdge;

	public LerpHandler_Float lerperForCropLeft;

	public LerpHandler_Float lerperForCropRight;

	public LerpHandler_Float lerperForCropTop;

	public LerpHandler_Float lerperForCropBottom;

	public float CropLeft => lerperForCropLeft.Value;

	public float CropRight => lerperForCropRight.Value;

	public float CropTop => lerperForCropTop.Value;

	public float CropBottom => lerperForCropBottom.Value;

	private CropLines()
	{
	}

	public CropLines(float _cropLeft, float _cropRight, float _cropTop, float _cropBottom)
	{
		lerperForCropLeft = new LerpHandler_Float();
		lerperForCropRight = new LerpHandler_Float();
		lerperForCropTop = new LerpHandler_Float();
		lerperForCropBottom = new LerpHandler_Float();
		lerperForCropLeft.SetLerp(SetStartingSize: true, _cropLeft, _cropLeft, 0f);
		lerperForCropRight.SetLerp(SetStartingSize: true, _cropRight, _cropRight, 0f);
		lerperForCropTop.SetLerp(SetStartingSize: true, _cropTop, _cropRight, 0f);
		lerperForCropBottom.SetLerp(SetStartingSize: true, _cropBottom, _cropBottom, 0f);
		m_cropLeftEdge = new GameObject();
		m_cropLeftEdge.DrawRect = new Rectangle(1, 1, 1, 1);
		m_cropLeftEdge.scale = 0f;
		m_cropLeftEdge.SetDrawOriginToCentre();
		m_cropLeftEdge.fRed = 0f;
		m_cropLeftEdge.fGreen = 1f;
		m_cropLeftEdge.fBlue = 1f;
		m_cropRightEdge = new GameObject();
		m_cropRightEdge.DrawRect = new Rectangle(1, 1, 1, 1);
		m_cropRightEdge.scale = 0f;
		m_cropRightEdge.SetDrawOriginToCentre();
		m_cropRightEdge.fRed = 1f;
		m_cropRightEdge.fGreen = 0f;
		m_cropRightEdge.fBlue = 0f;
		m_cropTopEdge = new GameObject();
		m_cropTopEdge.DrawRect = new Rectangle(1, 1, 1, 1);
		m_cropTopEdge.scale = 0f;
		m_cropTopEdge.SetDrawOriginToCentre();
		m_cropTopEdge.fRed = 0f;
		m_cropTopEdge.fGreen = 1f;
		m_cropTopEdge.fBlue = 0f;
		m_cropBottomEdge = new GameObject();
		m_cropBottomEdge.DrawRect = new Rectangle(1, 1, 1, 1);
		m_cropBottomEdge.scale = 0f;
		m_cropBottomEdge.SetDrawOriginToCentre();
		m_cropBottomEdge.fRed = 1f;
		m_cropBottomEdge.fGreen = 0f;
		m_cropBottomEdge.fBlue = 1f;
	}

	public bool OnUpdateCropLines(float _deltaTime)
	{
		bool flag = lerperForCropLeft.UpdateLerpHandler(_deltaTime);
		bool flag2 = lerperForCropRight.UpdateLerpHandler(_deltaTime);
		bool flag3 = lerperForCropTop.UpdateLerpHandler(_deltaTime);
		bool flag4 = lerperForCropBottom.UpdateLerpHandler(_deltaTime);
		return flag && flag2 && flag3 && flag4;
	}

	public void OnDrawCropLines(SpriteBatch _targetSpriteBatch, Texture2D _targetSpriteSheet, Vector2 _offset)
	{
		m_cropLeftEdge.vLocation.X = lerperForCropLeft.Value;
		m_cropLeftEdge.vLocation.Y = 0.5f * (lerperForCropTop.Value + lerperForCropBottom.Value);
		m_cropRightEdge.vLocation.X = lerperForCropRight.Value;
		m_cropRightEdge.vLocation.Y = m_cropLeftEdge.vLocation.Y;
		m_cropTopEdge.vLocation.Y = lerperForCropTop.Value;
		m_cropTopEdge.vLocation.X = 0.5f * (m_cropLeftEdge.vLocation.X + m_cropRightEdge.vLocation.X);
		m_cropBottomEdge.vLocation.Y = lerperForCropBottom.Value;
		m_cropBottomEdge.vLocation.X = m_cropTopEdge.vLocation.X;
		float x = Math.Abs(m_cropRightEdge.vLocation.X - m_cropLeftEdge.vLocation.X);
		float y = Math.Abs(m_cropBottomEdge.vLocation.Y - m_cropTopEdge.vLocation.Y);
		float x2 = 2f;
		float y2 = 2f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		m_cropLeftEdge.Draw(_targetSpriteBatch, _targetSpriteSheet, _offset, new Vector2(x2, y));
		m_cropRightEdge.Draw(_targetSpriteBatch, _targetSpriteSheet, _offset, new Vector2(x2, y));
		m_cropTopEdge.Draw(_targetSpriteBatch, _targetSpriteSheet, _offset, new Vector2(x, y2));
		m_cropBottomEdge.Draw(_targetSpriteBatch, _targetSpriteSheet, _offset, new Vector2(x, y2));
	}

	public void OnDrawCropLinesInWorldOffsetSpace(SpriteBatch _targetSpriteBatch, Texture2D _targetSpriteSheet, Vector2 _offset)
	{
		m_cropLeftEdge.vLocation.X = lerperForCropLeft.Value;
		m_cropLeftEdge.vLocation.Y = 0.5f * (lerperForCropTop.Value + lerperForCropBottom.Value);
		m_cropRightEdge.vLocation.X = lerperForCropRight.Value;
		m_cropRightEdge.vLocation.Y = m_cropLeftEdge.vLocation.Y;
		m_cropTopEdge.vLocation.Y = lerperForCropTop.Value;
		m_cropTopEdge.vLocation.X = 0.5f * (m_cropLeftEdge.vLocation.X + m_cropRightEdge.vLocation.X);
		m_cropBottomEdge.vLocation.Y = lerperForCropBottom.Value;
		m_cropBottomEdge.vLocation.X = m_cropTopEdge.vLocation.X;
		float x = 1f + Math.Abs(m_cropRightEdge.vLocation.X - m_cropLeftEdge.vLocation.X);
		float y = 1f + Math.Abs(m_cropBottomEdge.vLocation.Y - m_cropTopEdge.vLocation.Y) * Sengine.ScreenRationReductionMultiplier.Y;
		float x2 = 2f;
		float y2 = 2f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		m_cropLeftEdge.WorldOffsetDraw(_targetSpriteBatch, _targetSpriteSheet, m_cropLeftEdge.vLocation + _offset, new Vector2(x2, y), 0f);
		m_cropRightEdge.WorldOffsetDraw(_targetSpriteBatch, _targetSpriteSheet, m_cropRightEdge.vLocation + _offset, new Vector2(x2, y), 0f);
		m_cropTopEdge.WorldOffsetDraw(_targetSpriteBatch, _targetSpriteSheet, m_cropTopEdge.vLocation + _offset, new Vector2(x, y2), 0f);
		m_cropBottomEdge.WorldOffsetDraw(_targetSpriteBatch, _targetSpriteSheet, m_cropBottomEdge.vLocation + _offset, new Vector2(x, y2), 0f);
	}
}
