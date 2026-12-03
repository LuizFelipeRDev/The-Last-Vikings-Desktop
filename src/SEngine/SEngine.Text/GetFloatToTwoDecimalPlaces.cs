using System.Text;

namespace SEngine.Text;

public class GetFloatToTwoDecimalPlaces
{
	public static string GetFloatToDecimalPoints(float Value, int NumberOfDecimalPoints)
	{
		string result = "0.0";
		StringBuilder stringBuilder = new StringBuilder("                         ");
		float num = 10f;
		if (NumberOfDecimalPoints == 2)
		{
			num = 100f;
			result = "0.00";
		}
		if (NumberOfDecimalPoints == 3)
		{
			num = 1000f;
			result = "0.000";
		}
		if (NumberOfDecimalPoints == 4)
		{
			num = 10000f;
			result = "0.0000";
		}
		if (Value != 0f)
		{
			string text = ((int)(Value * num)).ToString();
			int num2 = 0;
			for (int i = 0; i < text.Length; i++)
			{
				stringBuilder[i + num2] = text[i];
				if (i == text.Length - (NumberOfDecimalPoints + 1))
				{
					num2 = 1;
					stringBuilder[i + num2] = '.';
				}
			}
			StringBuilder stringBuilder2 = new StringBuilder("");
			for (int j = 0; j < stringBuilder.Length; j++)
			{
				if (stringBuilder[j] != ' ')
				{
					stringBuilder2.Append(stringBuilder[j]);
				}
			}
			result = stringBuilder2.ToString();
		}
		return result;
	}
}
