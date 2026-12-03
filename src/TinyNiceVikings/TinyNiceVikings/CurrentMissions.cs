using SEngine;
using SEngine.Localization;

namespace TinyNiceVikings;

internal class CurrentMissions
{
	public string GetMissionString(int Mission)
	{
		if (FlagSettings.BlockMissionsSystem)
		{
			return Localization.GetText(1327);
		}
		return Localization.GetText(1327);
	}

	public string GetMissionProgressString(int Mission)
	{
		if (FlagSettings.BlockMissionsSystem)
		{
			return "  ";
		}
		return "Progress X/XX";
	}

	public void SaveCurrentMissions(Writer writer)
	{
	}

	public void LoadCurrentMissions(Reader reader, int VersionNumber_ForLoad)
	{
	}
}
