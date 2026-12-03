using System;
using Microsoft.Xna.Framework;

namespace SEngine.Colours;

public static class HSV_RGB
{
	public struct RGB
	{
		internal double R;

		internal double G;

		internal double B;
	}

	public struct HSB
	{
		internal double H;

		internal double S;

		internal double B;
	}

	public static Color GetComplimentaryColour(Color source, bool preserveOpacity)
	{
		Color color = source;
		byte b = (byte)((source.R + source.G + source.B) / 3);
		int num = Math.Abs(source.R - b);
		int num2 = Math.Abs(source.G - b);
		int num3 = Math.Abs(source.B - b);
		if (num < 20 && num2 < 20 && num3 < 20)
		{
			if (b < 123)
			{
				color.B = 220;
				color.G = 230;
				color.R = 50;
			}
			else
			{
				color.R = 255;
				color.G = 255;
				color.B = 50;
			}
		}
		byte a = source.A;
		if (!preserveOpacity)
		{
			a = Math.Max(source.A, (byte)127);
		}
		RGB rgb = new RGB
		{
			R = (int)color.R,
			G = (int)color.G,
			B = (int)color.B
		};
		HSB hsb = ConvertToHSB(rgb);
		hsb.H = ((hsb.H < 180.0) ? (hsb.H + 180.0) : (hsb.H - 180.0));
		rgb = ConvertToRGB(hsb);
		return new Color
		{
			A = a,
			R = (byte)rgb.R,
			G = (byte)rgb.G,
			B = (byte)rgb.B
		};
	}

	public static RGB ConvertToRGB(HSB hsb)
	{
		double num = hsb.S * hsb.B;
		double num2 = hsb.H / 60.0;
		double num3 = num * (1.0 - Math.Abs(num2 % 2.0 - 1.0));
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		if (num2 >= 0.0 && num2 < 1.0)
		{
			num4 = num;
			num5 = num3;
		}
		else if (num2 >= 1.0 && num2 < 2.0)
		{
			num4 = num3;
			num5 = num;
		}
		else if (num2 >= 2.0 && num2 < 3.0)
		{
			num5 = num;
			num6 = num3;
		}
		else if (num2 >= 3.0 && num2 < 4.0)
		{
			num5 = num3;
			num6 = num;
		}
		else if (num2 >= 4.0 && num2 < 5.0)
		{
			num4 = num3;
			num6 = num;
		}
		else if (num2 >= 5.0 && num2 <= 6.0)
		{
			num4 = num;
			num6 = num3;
		}
		double num7 = hsb.B - num;
		return new RGB
		{
			R = num4 + num7,
			G = num5 + num7,
			B = num6 + num7
		};
	}

	public static HSB ConvertToHSB(RGB rgb)
	{
		double r = rgb.R;
		double g = rgb.G;
		double b = rgb.B;
		double num = Max_Double(r, g, b);
		double num2 = Min_Double(r, g, b);
		double num3 = num - num2;
		double num4 = 0.0;
		if (num3 != 0.0)
		{
			num4 = ((num == r) ? ((g - b) / num3) : ((num != g) ? ((r - g) / num3 + 4.0) : ((b - r) / num3 + 2.0)));
		}
		double num5 = num4 * 60.0;
		if (num5 < 0.0)
		{
			num5 += 360.0;
		}
		double num6 = num;
		double s = 0.0;
		if (num3 != 0.0)
		{
			s = num3 / num6;
		}
		return new HSB
		{
			H = num5,
			S = s,
			B = num6
		};
	}

	public static double Max_Double(double d1, double d2, double d3)
	{
		if (d1 > d2)
		{
			return Math.Max(d1, d3);
		}
		return Math.Max(d2, d3);
	}

	public static double Min_Double(double d1, double d2, double d3)
	{
		if (d1 < d2)
		{
			return Math.Min(d1, d3);
		}
		return Math.Min(d2, d3);
	}
}
