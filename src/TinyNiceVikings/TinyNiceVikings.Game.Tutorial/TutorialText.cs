using SEngine.Localization;

namespace TinyNiceVikings.Game.Tutorial;

internal class TutorialText
{
	internal static string GetTutorialText_HoldTheButton()
	{
		return Localization.GetText(304);
	}

	internal static string GetReloadText(int TextIndex)
	{
		string text = Localization.GetText(305);
		if (TextIndex == 1)
		{
			text = Localization.GetText(306);
		}
		return text;
	}
}
