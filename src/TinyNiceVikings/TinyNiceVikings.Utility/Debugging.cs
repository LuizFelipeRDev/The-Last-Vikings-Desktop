using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Utility;

internal static class Debugging
{
	private static GameObject m_gameObjForPointRenderer;

	private static GameObject m_gameObjForLineRenderer;

	private static Rectangle m_whitePixelRect;

	private static float m_lineThickness = 2f;

	internal static void Init(Rectangle _whitePixelRect)
	{
		m_whitePixelRect = _whitePixelRect;
		m_gameObjForPointRenderer = new GameObject();
		m_gameObjForPointRenderer.DrawRect = m_whitePixelRect;
		m_gameObjForPointRenderer.scale = 4f;
		m_gameObjForPointRenderer.fRed = 1f;
		m_gameObjForPointRenderer.fGreen = 0f;
		m_gameObjForPointRenderer.fBlue = 0f;
		m_gameObjForPointRenderer.SetDrawOriginToCentre();
		m_gameObjForLineRenderer = new GameObject();
		m_gameObjForLineRenderer.DrawRect = m_whitePixelRect;
		m_gameObjForLineRenderer.scale = 2f;
		m_gameObjForLineRenderer.fRed = 0f;
		m_gameObjForLineRenderer.fGreen = 1f;
		m_gameObjForLineRenderer.fBlue = 1f;
		m_gameObjForLineRenderer.DrawOrigin = Vector2.Zero;
	}

	internal static void SetLineThickness(float _thickness)
	{
		m_lineThickness = _thickness;
	}

	internal static float GetLineThickness()
	{
		return m_lineThickness;
	}

	internal static void SetPointRendererColor(float _red, float _green, float _blue)
	{
		m_gameObjForPointRenderer.SetAllColours(_red, _green, _blue);
	}

	internal static void SetPointRendererOpacity(float _alpha)
	{
		m_gameObjForPointRenderer.fTargetAlpha = (m_gameObjForPointRenderer.fAlpha = _alpha);
	}

	internal static void SetLineRendererColor(float _red, float _green, float _blue)
	{
		m_gameObjForLineRenderer.SetAllColours(_red, _green, _blue);
	}

	internal static void SetLineRendererOpacity(float _alpha)
	{
		m_gameObjForLineRenderer.fTargetAlpha = (m_gameObjForLineRenderer.fAlpha = _alpha);
	}

	internal static void SetPointRendererScale(float _scale)
	{
		m_gameObjForPointRenderer.scale = _scale;
	}

	internal static float GetPointRendererScale()
	{
		return m_gameObjForPointRenderer.scale;
	}

	internal static GameObject MakeDebuggingPoint(Vector2 _location, float _red, float _green, float _blue)
	{
		GameObject gameObject = new GameObject();
		gameObject.DrawRect = m_whitePixelRect;
		gameObject.scale = 4f;
		gameObject.SetDrawOriginToCentre();
		gameObject.fTargetRed = (gameObject.fRed = _red);
		gameObject.fTargetGreen = (gameObject.fGreen = _green);
		gameObject.fTargetBlue = (gameObject.fBlue = _blue);
		return gameObject;
	}

	private static void _DrawObjectInScreenSpace(SpriteBatch _targetSpriteBatch, Texture2D _targetSpriteSheet, GameObject _gameObj, Vector2 _scale, float _angle, float _alpha, Color _color)
	{
		_gameObj.Draw(_targetSpriteBatch, _targetSpriteSheet, m_gameObjForLineRenderer.vLocation, _scale, _angle, m_gameObjForLineRenderer.DrawRect, _alpha, _color);
	}

	private static void _DrawObjectInWorldOffsetSpace(SpriteBatch _targetSpriteBatch, Texture2D _targetSpriteSheet, GameObject _gameObj, Vector2 _scale, float _angle, float _alpha, Color _color)
	{
		_gameObj.WorldOffsetDraw(_targetSpriteBatch, _targetSpriteSheet, m_gameObjForLineRenderer.vLocation, _scale, _angle, m_gameObjForLineRenderer.DrawRect, _alpha, _color, 0f, ScaleVector: true);
	}

	private static void _PrepareLineObject(Vector2 _startPos, Vector2 _endPos, ref GameObject _outObj, out Vector2 _outScale, out float _outAngle)
	{
		_outObj.vLocation = _startPos;
		float num = (_endPos.Y - _startPos.Y) * Sengine.ScreenRationReductionMultiplier.Y;
		float num2 = _endPos.X - _startPos.X;
		_outAngle = (float)Math.Atan2(num, num2);
		Vector2 vector = new Vector2(_endPos.X - _startPos.X, _endPos.Y - _startPos.Y);
		vector.Y *= Sengine.ScreenRationReductionMultiplier.Y;
		_outScale = new Vector2((float)Math.Sqrt(Vector2.Dot(vector, vector)), m_lineThickness);
	}

	internal static void DrawLine(SpriteBatch _targetSpriteBatch, Texture2D _targetSpriteSheet, Vector2 _startPos, Vector2 _endPos)
	{
		_PrepareLineObject(_startPos, _endPos, ref m_gameObjForLineRenderer, out var _outScale, out var _outAngle);
		_DrawObjectInScreenSpace(_targetSpriteBatch, _targetSpriteSheet, m_gameObjForLineRenderer, _outScale, _outAngle, m_gameObjForLineRenderer.fAlpha, m_gameObjForLineRenderer.GetColour());
	}

	internal static void DrawLineInWorldOffsetSpace(SpriteBatch _targetSpriteBatch, Texture2D _targetSpriteSheet, Vector2 _startPos, Vector2 _endPos, Color _color, float _alpha)
	{
		_PrepareLineObject(_startPos, _endPos, ref m_gameObjForLineRenderer, out var _outScale, out var _outAngle);
		_DrawObjectInWorldOffsetSpace(_targetSpriteBatch, _targetSpriteSheet, m_gameObjForLineRenderer, _outScale, _outAngle, _alpha, _color);
	}

	internal static void DrawPoint(SpriteBatch _targetSpriteBatch, Texture2D _targetSpriteSheet, Vector2 _pos)
	{
		m_gameObjForPointRenderer.vLocation = _pos;
		m_gameObjForPointRenderer.Draw(_targetSpriteBatch, _targetSpriteSheet);
	}

	internal static void DrawPointInWorldOffsetSpace(SpriteBatch _targetSpriteBatch, Texture2D _targetSpriteSheet, Vector2 _pos)
	{
		m_gameObjForPointRenderer.vLocation = _pos;
		m_gameObjForPointRenderer.WorldOffsetDraw(_targetSpriteBatch, _targetSpriteSheet);
	}
}
