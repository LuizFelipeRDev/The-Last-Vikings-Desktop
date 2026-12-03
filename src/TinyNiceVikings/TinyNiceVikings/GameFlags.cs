using SEngine;

namespace TinyNiceVikings;

internal class GameFlags
{
	private static bool BlockDialogueButtons = false;

	internal static bool TapHintOnTextButtons = false;

	internal static bool UsingIdleGame = false;

	internal static bool IsSongkran = false;

	internal static bool HasShownSongkranMessage = false;

	internal static bool IsCNY = false;

	internal static bool IsCNYTwo = false;

	internal static bool IsValentines = false;

	internal static bool HasShownCNY = false;

	internal static bool IsEaster = false;

	internal static bool HasShownEaster = false;

	internal static bool GetBlockDialogueButtons()
	{
		return BlockDialogueButtons;
	}

	internal static void SetBlockDialogueButtons(bool SetToThis)
	{
		BlockDialogueButtons = SetToThis;
	}

	internal static float GetNewTextSize()
	{
		AssetContainer.TextBoxTextSize = AssetContainer.TextBoxTextSize;
		return 3f * Sengine.UltraWideSreenDownardsMultiplier;
	}
}
