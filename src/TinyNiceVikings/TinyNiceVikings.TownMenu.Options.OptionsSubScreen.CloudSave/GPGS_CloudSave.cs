using System;
using GooglePlayServices;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave;

internal class GPGS_CloudSave
{
	public bool WaitingForGoogle;

	public bool HasLoadedSave;

	public bool HasSavedSave;

	public string SaveStringReturned;

	public bool LocalTimeOut;

	private string originalStr;

	private float TimeOutTimer;

	public bool LoadError_StringLengthZero;

	public void OpenCloudSaveDialogue(Player player, string DescOfSave, string SaveFileName)
	{
		LoadError_StringLengthZero = false;
		WaitingForGoogle = true;
		HasLoadedSave = false;
		HasSavedSave = false;
		GooglePlayServicesManager.instance.saveBitmap = null;
		GooglePlayServicesManager.instance.currentSaveName = SaveFileName;
		GooglePlayServicesManager.instance.currentDescription = DescOfSave;
		originalStr = player.SaveThisPlayer(GetSaveAsString: true);
		GooglePlayServicesManager.instance.SetDataToBeSaved(originalStr);
		SpringCenterManager.Instance().ShowSavedGames();
		TimeOutTimer = 0f;
		LocalTimeOut = false;
	}

	public bool CheckCloudSaveDislogueStatus(float DeltaTime)
	{
		bool result = false;
		TimeOutTimer += DeltaTime;
		if (WaitingForGoogle)
		{
			if (GooglePlayServicesManager.instance.hasSavedSnapshotSuccessfully)
			{
				GooglePlayServicesManager.instance.hasSavedSnapshotSuccessfully = false;
				WaitingForGoogle = false;
				result = true;
				HasSavedSave = true;
				Console.WriteLine("saved to gplay");
			}
			if (GooglePlayServicesManager.instance.hasLoadedSnapshotSuccessfully)
			{
				Console.WriteLine("loaded from gplay");
				GooglePlayServicesManager.instance.hasLoadedSnapshotSuccessfully = false;
				SaveStringReturned = GooglePlayServicesManager.instance.GetMostRecentlyLoadedSnapshotDataAsString();
				WaitingForGoogle = false;
				result = true;
				HasLoadedSave = true;
				if (SaveStringReturned.Length == 0)
				{
					HasLoadedSave = false;
					LoadError_StringLengthZero = true;
				}
			}
		}
		return result;
	}
}
