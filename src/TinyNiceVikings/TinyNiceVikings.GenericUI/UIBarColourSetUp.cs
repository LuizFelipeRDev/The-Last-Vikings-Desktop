using Microsoft.Xna.Framework;

namespace TinyNiceVikings.GenericUI;

internal class UIBarColourSetUp
{
	internal static void SetColoursForBar(ref UI_Bar uibar)
	{
		uibar.SetUpColours(new Vector3(0.1764706f, 8f / 51f, 0.12156863f), new Vector3(10f / 51f, 0.1764706f, 7f / 51f), new Vector3(41f / 85f, 33f / 85f, 0.29411766f), new Vector3(0.57254905f, 41f / 85f, 0.39607844f), new Vector3(33f / 85f, 26f / 85f, 19f / 85f));
	}
}
