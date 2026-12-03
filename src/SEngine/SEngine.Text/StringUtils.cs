using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework;

namespace SEngine.Text;

public class StringUtils
{
	public static string AddCommasToANumber(int Number)
	{
		return $"{Number:n0}";
	}

	public static string StripURLSFromString(string texttostrip, string ReplaceURLWithThis, out List<string> URLS)
	{
		bool flag = false;
		string text = "";
		string item = "";
		URLS = new List<string>();
		for (int i = 0; i < texttostrip.Length; i++)
		{
			if (i < texttostrip.Length - 5)
			{
				if ((texttostrip[i] == 'H' || texttostrip[i] == 'h') && (texttostrip[i + 1] == 'T' || texttostrip[i + 1] == 't') && (texttostrip[i + 2] == 'T' || texttostrip[i + 2] == 't') && (texttostrip[i + 3] == 'P' || texttostrip[i + 3] == 'p'))
				{
					flag = true;
					text += ReplaceURLWithThis;
					item = "";
					item += texttostrip[i];
				}
				if (flag && texttostrip[i] == ' ')
				{
					URLS.Add(item);
					flag = false;
				}
				else if (!flag)
				{
					text += texttostrip[i];
				}
			}
			else if (!flag)
			{
				text += texttostrip[i];
			}
		}
		return text;
	}

	public static string FormatNumberWithCommas(string Number)
	{
		string text = "";
		for (int i = 0; i < Number.Length; i++)
		{
			text += Number[i];
			if ((Number.Length - (i + 1)) % 3 == 0 && i < Number.Length - 1 && Number.Length > 4)
			{
				text += ",";
			}
		}
		return text;
	}

	public static string RemoveNonAscii(string StringToStrip)
	{
		return Regex.Replace(StringToStrip, "[^\\u0000-\\u0491]", string.Empty);
	}

	public static string StripWeridStuffFromTwitter(string texttostrip)
	{
		texttostrip = RipOutThisString(texttostrip, "", "&#10;");
		texttostrip = RipOutThisString(texttostrip, "~", "\n");
		texttostrip = RipOutThisString(texttostrip, "->", "→");
		texttostrip = RipOutThisString(texttostrip, "-", "•");
		return texttostrip;
	}

	public static string ReplaceOtherLatinCharactersFromTwitter(string texttostrip)
	{
		texttostrip = RipOutThisString(texttostrip, "'", "’");
		texttostrip = RipOutThisString(texttostrip, "-", "—");
		texttostrip = RipOutThisString(texttostrip, "'", "\"");
		texttostrip = RipOutThisString(texttostrip, "'", "”");
		texttostrip = RipOutThisString(texttostrip, "'", "“");
		texttostrip = RipOutThisString(texttostrip, "^", "ˆ");
		texttostrip = RipOutThisString(texttostrip, "<", "‹");
		texttostrip = RipOutThisString(texttostrip, ",", "„");
		texttostrip = RipOutThisString(texttostrip, "'", "‘");
		texttostrip = RipOutThisString(texttostrip, "'", "’");
		texttostrip = RipOutThisString(texttostrip, "TM", "™");
		texttostrip = RipOutThisString(texttostrip, ">", "›");
		texttostrip = RipOutThisString(texttostrip, "1/4", "¼");
		texttostrip = RipOutThisString(texttostrip, "1/2", "½");
		texttostrip = RipOutThisString(texttostrip, "3/4", "¾");
		texttostrip = RipOutThisString(texttostrip, "x", "×");
		texttostrip = RipOutThisString(texttostrip, "/", "÷");
		texttostrip = RipOutThisString(texttostrip, "euro", "€");
		texttostrip = RipOutThisString(texttostrip, "cent", "¢");
		texttostrip = RipOutThisString(texttostrip, "pounds", "£");
		texttostrip = RipOutThisString(texttostrip, "currency", "¤");
		texttostrip = RipOutThisString(texttostrip, "yen", "¥");
		texttostrip = RipOutThisString(texttostrip, "f", "ƒ");
		texttostrip = RipOutThisString(texttostrip, "S", "Š");
		texttostrip = RipOutThisString(texttostrip, "OE", "Œ");
		texttostrip = RipOutThisString(texttostrip, "Z", "Ž");
		texttostrip = RipOutThisString(texttostrip, "s", "š");
		texttostrip = RipOutThisString(texttostrip, "oe", "œ");
		texttostrip = RipOutThisString(texttostrip, "z", "ž");
		texttostrip = RipOutThisString(texttostrip, "Y", "Ÿ");
		texttostrip = RipOutThisString(texttostrip, "A", "À");
		texttostrip = RipOutThisString(texttostrip, "A", "Á");
		texttostrip = RipOutThisString(texttostrip, "A", "Â");
		texttostrip = RipOutThisString(texttostrip, "A", "Ã");
		texttostrip = RipOutThisString(texttostrip, "A", "Ä");
		texttostrip = RipOutThisString(texttostrip, "A", "Å");
		texttostrip = RipOutThisString(texttostrip, "AE", "Æ");
		texttostrip = RipOutThisString(texttostrip, "C", "Ç");
		texttostrip = RipOutThisString(texttostrip, "E", "È");
		texttostrip = RipOutThisString(texttostrip, "E", "É");
		texttostrip = RipOutThisString(texttostrip, "E", "Ê");
		texttostrip = RipOutThisString(texttostrip, "E", "Ë");
		texttostrip = RipOutThisString(texttostrip, "I", "Ì");
		texttostrip = RipOutThisString(texttostrip, "I", "Í");
		texttostrip = RipOutThisString(texttostrip, "I", "Î");
		texttostrip = RipOutThisString(texttostrip, "I", "Ï");
		texttostrip = RipOutThisString(texttostrip, "(ETH)", "Ð");
		texttostrip = RipOutThisString(texttostrip, "N", "Ñ");
		texttostrip = RipOutThisString(texttostrip, "O", "Ò");
		texttostrip = RipOutThisString(texttostrip, "O", "Ó");
		texttostrip = RipOutThisString(texttostrip, "O", "Ô");
		texttostrip = RipOutThisString(texttostrip, "O", "Õ");
		texttostrip = RipOutThisString(texttostrip, "O", "Ö");
		texttostrip = RipOutThisString(texttostrip, "O", "Ø");
		texttostrip = RipOutThisString(texttostrip, "U", "Ù");
		texttostrip = RipOutThisString(texttostrip, "U", "Ú");
		texttostrip = RipOutThisString(texttostrip, "U", "Û");
		texttostrip = RipOutThisString(texttostrip, "U", "Ü");
		texttostrip = RipOutThisString(texttostrip, "Y", "Ý");
		texttostrip = RipOutThisString(texttostrip, "(THORN)", "Þ");
		texttostrip = RipOutThisString(texttostrip, "s", "ß");
		texttostrip = RipOutThisString(texttostrip, "a", "à");
		texttostrip = RipOutThisString(texttostrip, "a", "á");
		texttostrip = RipOutThisString(texttostrip, "a", "â");
		texttostrip = RipOutThisString(texttostrip, "a", "ã");
		texttostrip = RipOutThisString(texttostrip, "a", "ä");
		texttostrip = RipOutThisString(texttostrip, "a", "å");
		texttostrip = RipOutThisString(texttostrip, "ae", "æ");
		texttostrip = RipOutThisString(texttostrip, "c", "ç");
		texttostrip = RipOutThisString(texttostrip, "e", "è");
		texttostrip = RipOutThisString(texttostrip, "e", "é");
		texttostrip = RipOutThisString(texttostrip, "e", "ê");
		texttostrip = RipOutThisString(texttostrip, "e", "ë");
		texttostrip = RipOutThisString(texttostrip, "i", "ì");
		texttostrip = RipOutThisString(texttostrip, "i", "í");
		texttostrip = RipOutThisString(texttostrip, "i", "î");
		texttostrip = RipOutThisString(texttostrip, "i", "ï");
		texttostrip = RipOutThisString(texttostrip, "(eth)", "ð");
		texttostrip = RipOutThisString(texttostrip, "n", "ñ");
		texttostrip = RipOutThisString(texttostrip, "o", "ò");
		texttostrip = RipOutThisString(texttostrip, "o", "ó");
		texttostrip = RipOutThisString(texttostrip, "o", "ô");
		texttostrip = RipOutThisString(texttostrip, "o", "õ");
		texttostrip = RipOutThisString(texttostrip, "o", "ö");
		texttostrip = RipOutThisString(texttostrip, "o", "ø");
		texttostrip = RipOutThisString(texttostrip, "u", "ù");
		texttostrip = RipOutThisString(texttostrip, "u", "ú");
		texttostrip = RipOutThisString(texttostrip, "u", "û");
		texttostrip = RipOutThisString(texttostrip, "u", "ü");
		texttostrip = RipOutThisString(texttostrip, "y", "ý");
		texttostrip = RipOutThisString(texttostrip, "(thorn)", "þ");
		texttostrip = RipOutThisString(texttostrip, "y", "ÿ");
		return texttostrip;
	}

	internal static Rectangle GetStringToRectangle(string RectString)
	{
		return StringParser.GetStringToRectangle(RectString);
	}

	internal static string RipOutThisString(string texttostrip, string ReplaceWithThis, string StringToRemove, bool RemoveUntilNextSpace = false)
	{
		bool flag = false;
		string text = "";
		for (int i = 0; i < texttostrip.Length; i++)
		{
			if (i < texttostrip.Length - (StringToRemove.Length - 1) && texttostrip[i] == StringToRemove[0])
			{
				flag = true;
				for (int j = 1; j < StringToRemove.Length; j++)
				{
					if (texttostrip[i + 1] != StringToRemove[j])
					{
						flag = false;
					}
				}
				if (flag)
				{
					text += ReplaceWithThis;
				}
				flag = false;
				i += StringToRemove.Length;
			}
			if (i < texttostrip.Length)
			{
				text += texttostrip[i];
			}
		}
		return text;
	}
}
