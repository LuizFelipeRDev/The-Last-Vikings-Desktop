using SEngine;

namespace TinyNiceVikings;

internal class AchievementPair
{
	public bool HasBeenEarned;

	public bool HasBeenSetToServer_Google;

	public bool HasBeenSetToServer_Apple;

	public bool HasBeenSetToServer_WindowsPhone;

	public bool HasBeenSetToServer_Web;

	public bool rewardclaimed;

	public AchievementPair()
	{
		HasBeenEarned = false;
		HasBeenSetToServer_Google = false;
		HasBeenSetToServer_Apple = false;
		rewardclaimed = false;
	}

	public bool SetComplete(ref bool HasNewAchievementsToUpload)
	{
		if (!HasBeenEarned)
		{
			HasNewAchievementsToUpload = true;
			HasBeenEarned = true;
			return true;
		}
		return false;
	}

	public void ConfirmUploadToGameServices()
	{
		if (Flags.PlatformIsIOS)
		{
			HasBeenSetToServer_Apple = true;
		}
		else if (Flags.PlatformIsAndroid)
		{
			HasBeenSetToServer_Google = true;
		}
		else
		{
			HasBeenSetToServer_WindowsPhone = true;
		}
	}

	public bool ConfirmClaimThisReward()
	{
		if (!rewardclaimed)
		{
			rewardclaimed = true;
			return true;
		}
		return false;
	}

	public void SaveThisStatus(Writer writer)
	{
		writer.WriteBool("a", HasBeenEarned);
		writer.WriteBool("a", HasBeenSetToServer_Apple);
		writer.WriteBool("a", HasBeenSetToServer_Google);
		writer.WriteBool("a", HasBeenSetToServer_WindowsPhone);
		writer.WriteBool("a", HasBeenSetToServer_Web);
		writer.WriteBool("a", rewardclaimed);
	}

	public void LoadSaveThisStatus(Reader reader, ref bool HasNewAchievementsToUpload)
	{
		reader.ReadBool("a", ref HasBeenEarned);
		reader.ReadBool("a", ref HasBeenSetToServer_Apple);
		reader.ReadBool("a", ref HasBeenSetToServer_Google);
		reader.ReadBool("a", ref HasBeenSetToServer_WindowsPhone);
		reader.ReadBool("a", ref HasBeenSetToServer_Web);
		reader.ReadBool("a", ref rewardclaimed);
		if (HasBeenEarned)
		{
			if (Flags.PlatformIsAndroid && !HasBeenSetToServer_Google)
			{
				HasNewAchievementsToUpload = true;
			}
			if (Flags.PlatformIsIOS && !HasBeenSetToServer_Apple)
			{
				HasNewAchievementsToUpload = true;
			}
		}
	}
}
