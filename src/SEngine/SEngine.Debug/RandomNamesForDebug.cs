using System;

namespace SEngine.Debug;

public class RandomNamesForDebug
{
	public static string GetRandomName(Random Rnd)
	{
		string result = "Bob";
		switch (Rnd.Next(0, 14))
		{
		case 0:
			result = "Mario";
			break;
		case 1:
			result = "Luigi";
			break;
		case 2:
			result = "Link";
			break;
		case 3:
			result = "Mark Hammil";
			break;
		case 4:
			result = "Harrison Ford";
			break;
		case 5:
			result = "Carrie FISHER";
			break;
		case 6:
			result = "Yu Suzuki";
			break;
		case 7:
			result = "Hiroshi Kawaguchi";
			break;
		case 8:
			result = "Tetsuya Mizuguchi";
			break;
		case 9:
			result = "Snake";
			break;
		case 10:
			result = "Captain Olimar";
			break;
		case 11:
			result = "Fumito Ueda";
			break;
		case 12:
			result = "Ico";
			break;
		case 13:
			result = "Ulala";
			break;
		}
		return result;
	}
}
