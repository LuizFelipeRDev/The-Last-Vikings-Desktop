using System;
using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.Cropper;

internal static class Cropper
{
	public enum CROP_RESULT_KIND
	{
		UNKNOWN = 0,
		CROPPED_TOP = 1,
		CROPPED_BOTTOM = 2,
		CROPPED_LEFT = 4,
		CROPPED_RIGHT = 8,
		CROPPED_TOP_BOTTOM = 3,
		CROPPED_TOP_LEFT = 5,
		CROPPED_TOP_RIGHT = 9,
		CROPPED_LEFT_RIGHT = 12,
		CROPPED_BOTTOM_LEFT = 6,
		CROPPED_BOTTOM_RIGHT = 10,
		CROPPED_TOP_LEFT_RIGHT = 13,
		CROPPED_TOP_BOTTOM_LEFT = 7,
		CROPPED_TOP_BOTTOM_RIGHT = 11,
		CROPPED_BOTTOM_LEFT_RIGHT = 14,
		CROPPED_TOP_BOTTOM_LEFT_RIGHT = 15,
		CROP_TOO_VERTICALLY_THIN = 16,
		CROP_TOO_HORIZONTALLY_THIN = 17,
		OBJECT_WIDTH_TOO_SMALL = 18,
		OBJECT_HEIGHT_TOO_SMALL = 19,
		REJECTED_CROP_TOO_LOW = 20,
		REJECTED_CROP_TOO_HIGH = 21,
		REJECTED_CROP_TOO_RIGHT = 22,
		REJECTED_CROP_TOO_LEFT = 23,
		REJECTED_CROP_TOO_LARGE = 24
	}

	internal static readonly float g_shiftScale = 0.99999f;

	internal static readonly float g_shiftInverseScale = 1.00001f;

	public static CROP_RESULT_KIND Crop(ref Rectangle _gameObjectOutDrawRect, ref Vector2 _gameObjectOutDrawOrigin, Vector2 _gameObjectPosition, Vector2 _gameObjectScale, Rectangle _fullRect, Vector2 _originalDrawOrigin, float _cropTop, float _cropBottom, float _cropLeft, float _cropRight)
	{
		_gameObjectOutDrawRect = _fullRect;
		_gameObjectOutDrawOrigin = _originalDrawOrigin;
		if (_originalDrawOrigin.Y == (float)_fullRect.Height)
		{
			_gameObjectOutDrawOrigin.Y *= g_shiftScale;
		}
		if (_originalDrawOrigin.X == (float)_fullRect.Width)
		{
			_gameObjectOutDrawOrigin.X *= g_shiftScale;
		}
		float num = (float)_fullRect.Width * _gameObjectScale.X;
		float num2 = Math.Abs(num);
		if (num2 < 1E-45f)
		{
			return CROP_RESULT_KIND.OBJECT_WIDTH_TOO_SMALL;
		}
		float num3 = (float)_fullRect.Height * _gameObjectScale.Y * Sengine.ScreenRatioUpwardsMultiplier.Y;
		float num4 = Math.Abs((float)_fullRect.Height * _gameObjectScale.Y * Sengine.ScreenRatioUpwardsMultiplier.Y);
		if (num4 < 1E-45f)
		{
			return CROP_RESULT_KIND.OBJECT_HEIGHT_TOO_SMALL;
		}
		if (_cropTop > _cropBottom)
		{
			float num5 = _cropTop;
			_cropTop = _cropBottom;
			_cropBottom = num5;
		}
		if (_cropLeft > _cropRight)
		{
			float num6 = _cropLeft;
			_cropLeft = _cropRight;
			_cropRight = num6;
		}
		float num7 = _gameObjectPosition.Y - _gameObjectScale.Y * _originalDrawOrigin.Y * Sengine.ScreenRatioUpwardsMultiplier.Y;
		float num8 = num7 + num3;
		if (num7 > num8)
		{
			float num9 = num7;
			num7 = num8;
			num8 = num9;
		}
		if (_cropBottom <= num7)
		{
			_gameObjectOutDrawRect = Rectangle.Empty;
			return CROP_RESULT_KIND.REJECTED_CROP_TOO_LOW;
		}
		if (_cropTop >= num8)
		{
			_gameObjectOutDrawRect = Rectangle.Empty;
			return CROP_RESULT_KIND.REJECTED_CROP_TOO_HIGH;
		}
		float num10 = _gameObjectPosition.X - _gameObjectScale.X * _originalDrawOrigin.X;
		float num11 = num10 + num;
		if (num7 > num8)
		{
			float num12 = num7;
			num7 = num8;
			num8 = num12;
		}
		if (num10 > num11)
		{
			float num13 = num10;
			num10 = num11;
			num11 = num13;
		}
		if (_cropRight <= num10)
		{
			_gameObjectOutDrawRect = Rectangle.Empty;
			return CROP_RESULT_KIND.REJECTED_CROP_TOO_LEFT;
		}
		if (_cropLeft >= num11)
		{
			_gameObjectOutDrawRect = Rectangle.Empty;
			return CROP_RESULT_KIND.REJECTED_CROP_TOO_RIGHT;
		}
		bool flag = _cropBottom >= num8;
		bool flag2 = _cropTop <= num7;
		bool flag3 = _cropLeft <= num10;
		bool flag4 = _cropRight >= num11;
		if (flag && flag2 && flag3 && flag4)
		{
			return CROP_RESULT_KIND.REJECTED_CROP_TOO_LARGE;
		}
		if (Math.Abs(_cropBottom - _cropTop) < 1f)
		{
			_gameObjectOutDrawRect = Rectangle.Empty;
			return CROP_RESULT_KIND.CROP_TOO_VERTICALLY_THIN;
		}
		if (Math.Abs(_cropRight - _cropLeft) < 1f)
		{
			_gameObjectOutDrawRect = Rectangle.Empty;
			return CROP_RESULT_KIND.CROP_TOO_HORIZONTALLY_THIN;
		}
		int num14 = 0;
		int num15 = _fullRect.Height;
		int num16 = 0;
		int num17 = _fullRect.Width;
		CROP_RESULT_KIND cROP_RESULT_KIND = CROP_RESULT_KIND.UNKNOWN;
		if (_gameObjectScale.Y >= 0f)
		{
			if (!flag)
			{
				float num18 = num8 - _cropBottom;
				float num19 = num18 / num4;
				num15 = (int)Math.Floor((1f - num19) * (float)_fullRect.Height);
				cROP_RESULT_KIND |= CROP_RESULT_KIND.CROPPED_BOTTOM;
			}
			if (!flag2)
			{
				float num20 = (_cropTop - num7) / num3;
				int num21 = (int)Math.Ceiling(num20 * (float)_fullRect.Height);
				num14 = num21;
				_gameObjectOutDrawOrigin.Y -= num21;
				cROP_RESULT_KIND |= CROP_RESULT_KIND.CROPPED_TOP;
			}
		}
		else
		{
			if (!flag2)
			{
				float num22 = _cropTop - num7;
				float num23 = num22 / num4;
				num15 = (int)Math.Floor((1f - num23) * (float)_fullRect.Height);
				cROP_RESULT_KIND |= CROP_RESULT_KIND.CROPPED_TOP;
			}
			if (!flag)
			{
				float num24 = (_cropBottom - num8) / num3;
				int num25 = (int)Math.Ceiling(num24 * (float)_fullRect.Height);
				num14 = num25;
				_gameObjectOutDrawOrigin.Y -= num25;
				cROP_RESULT_KIND |= CROP_RESULT_KIND.CROPPED_BOTTOM;
			}
		}
		if (_gameObjectScale.X >= 0f)
		{
			if (!flag4)
			{
				float num26 = num11 - _cropRight;
				float num27 = num26 / num2;
				num17 = (int)Math.Floor((1f - num27) * (float)_fullRect.Width);
				cROP_RESULT_KIND |= CROP_RESULT_KIND.CROPPED_RIGHT;
			}
			if (!flag3)
			{
				float num28 = (_cropLeft - num10) / num;
				int num29 = (int)Math.Ceiling(num28 * (float)_fullRect.Width);
				num16 = num29;
				_gameObjectOutDrawOrigin.X -= num29;
				cROP_RESULT_KIND |= CROP_RESULT_KIND.CROPPED_LEFT;
			}
		}
		else
		{
			if (!flag3)
			{
				float num30 = _cropLeft - num10;
				float num31 = num30 / num2;
				num17 = (int)Math.Floor((1f - num31) * (float)_fullRect.Width);
				cROP_RESULT_KIND |= CROP_RESULT_KIND.CROPPED_LEFT;
			}
			if (!flag4)
			{
				float num32 = (_cropRight - num11) / num;
				int num33 = _fullRect.Width - (_fullRect.Width - (int)Math.Ceiling(num32 * (float)_fullRect.Width));
				num16 = num33;
				_gameObjectOutDrawOrigin.X -= num33;
				cROP_RESULT_KIND |= CROP_RESULT_KIND.CROPPED_RIGHT;
			}
		}
		_gameObjectOutDrawRect = new Rectangle(_fullRect.X + num16, _fullRect.Y + num14, num17 - num16, num15 - num14);
		if (_originalDrawOrigin.Y == (float)_fullRect.Height)
		{
			_gameObjectOutDrawOrigin.Y *= g_shiftInverseScale;
		}
		if (_originalDrawOrigin.X == (float)_fullRect.Width)
		{
			_gameObjectOutDrawOrigin.X *= g_shiftInverseScale;
		}
		return cROP_RESULT_KIND;
	}
}
