namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave;

internal enum CloudSaveState
{
	SelectSaveOrLoad,
	ConfirmSave,
	WaitingForSave,
	SaveComplete,
	ConfirmLoad,
	WaitingForLoad,
	CompareLoadSetUp,
	CompareLoad,
	ConfirmLoad_WithComparison,
	LoadFromCloudFinalScreen,
	ErrorScreen,
	NotSignedIn,
	GC_Cloudsave,
	GC_CloudsaveSetUp,
	None
}
