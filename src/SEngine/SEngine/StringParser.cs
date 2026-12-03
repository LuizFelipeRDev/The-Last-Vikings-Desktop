using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace SEngine;

public class StringParser
{
	public static Rectangle GetStringToRectangle(string RectString)
	{
		Rectangle result = new Rectangle(0, 0, 0, 0);
		string text = "";
		int num = 0;
		for (int i = 0; i < RectString.Length; i++)
		{
			if (RectString[i] == ' ')
			{
				continue;
			}
			if (RectString[i] == ',')
			{
				int num2 = Convert.ToInt32(text);
				switch (num)
				{
				case 0:
					result.X = num2;
					break;
				case 1:
					result.Y = num2;
					break;
				case 2:
					result.Width = num2;
					break;
				case 3:
					result.Height = num2;
					break;
				}
				num++;
				text = "";
			}
			else if (RectString[i] != '.')
			{
				text += RectString[i];
			}
		}
		if (num == 3)
		{
			int height = Convert.ToInt32(text);
			result.Height = height;
		}
		return result;
	}

	public static List<int> GetIntsFromString(string ThisString)
	{
		List<int> list = new List<int>();
		string text = "";
		for (int i = 0; i < ThisString.Length; i++)
		{
			if (ThisString[i] == ',')
			{
				list.Add(Convert.ToInt32(text));
				text = "";
			}
			else if (ThisString[i] != ' ')
			{
				text += ThisString[i];
			}
		}
		if (text.Length > 0)
		{
			list.Add(Convert.ToInt32(text));
		}
		return list;
	}

	public static bool GetStringToBool(string Text)
	{
		switch (Text)
		{
		case "false":
		case "False":
		case "FALSE":
			return false;
		default:
			return true;
		}
	}

	public static SinCurveType GetStringToSinCurve(string SpecialString)
	{
		SinCurveType result = SinCurveType.Linear_NoCurve;
		switch (SpecialString)
		{
		case "I":
			result = SinCurveType.EaseIn;
			break;
		case "O":
			result = SinCurveType.EaseOut;
			break;
		case "B":
			result = SinCurveType.EaseInAndOut;
			break;
		case "S":
			result = SinCurveType.Special_ZeroOneZero;
			break;
		}
		return result;
	}

	public static Vector3 GetStringToVector3RoundedNumbersOnly(string Text)
	{
		Vector3 zero = Vector3.Zero;
		byte b = 0;
		string text = "";
		for (int i = 0; i < Text.Length; i++)
		{
			if (Text[i] == ' ')
			{
				continue;
			}
			if (Text[i] == ',')
			{
				switch (b)
				{
				case 0:
					zero.X = Convert.ToInt32(text);
					break;
				case 1:
					zero.Y = Convert.ToInt32(text);
					break;
				default:
					zero.Z = Convert.ToInt32(text);
					break;
				}
				b++;
				text = "";
			}
			else
			{
				text += Text[i];
			}
		}
		return zero;
	}

	public static Vector2 GetStringToVector2RoundedNumbersOnly(string Text)
	{
		Vector2 result = default(Vector2);
		int num = 0;
		string text = "";
		for (int i = 0; i < Text.Length; i++)
		{
			if (Text[i] == ' ')
			{
				continue;
			}
			if (Text[i] == ',')
			{
				switch (num)
				{
				case 0:
					result.X = Convert.ToInt32(text);
					num++;
					text = "";
					break;
				case 1:
					result.Y = Convert.ToInt32(text);
					num++;
					break;
				}
			}
			else
			{
				text += Text[i];
			}
		}
		if (num == 1)
		{
			result.Y = Convert.ToInt32(text);
		}
		return result;
	}

	public static Vector3Int GetStringToVector3Int(string Text)
	{
		string text = "";
		Vector3Int vector3Int = new Vector3Int();
		int num = 0;
		for (int i = 0; i < Text.Length; i++)
		{
			if (Text[i] == ' ')
			{
				continue;
			}
			if (Text[i] == ',')
			{
				int num2 = Convert.ToInt32(text);
				switch (num)
				{
				case 0:
					vector3Int.X = num2;
					break;
				case 1:
					vector3Int.Y = num2;
					break;
				case 2:
					vector3Int.Z = num2;
					break;
				}
				text = "";
				num++;
			}
			else
			{
				text += Text[i];
			}
		}
		return vector3Int;
	}

	public static float GetStringToFloat(string Text)
	{
		float num = 0f;
		try
		{
			num = (float)Convert.ToDouble(Text);
			return num;
		}
		catch
		{
			string text = "";
			bool flag = false;
			for (int i = 0; i < Text.Length; i++)
			{
				if (Text[i] == ' ')
				{
					continue;
				}
				if (Text[i] == '.')
				{
					if (text.Length > 0)
					{
						num = (flag ? (num + DoSubNumber(text)) : ((float)Convert.ToInt32(text)));
					}
					flag = true;
					text = "";
				}
				else
				{
					text += Text[i];
				}
			}
			if (text.Length > 0)
			{
				num = (flag ? (num + DoSubNumber(text)) : ((float)Convert.ToInt32(text)));
			}
			return num;
		}
	}

	private static float DoSubNumber(string Worker)
	{
		float num = Convert.ToInt32(Worker);
		for (int i = 0; i < Worker.Length; i++)
		{
			num *= 0.1f;
		}
		return num;
	}
}
