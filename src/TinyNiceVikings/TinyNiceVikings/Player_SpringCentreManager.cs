using System.Collections.Generic;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings;

internal class Player_SpringCentreManager
{
	private static string LEADERBOARD_ID = "CgkI6q2495EREAIQHw";

	private bool IsUbmittingAchievements;

	private List<SpringCenterManager.AchievementSubmissionData> achievementsToSubmit;

	private bool[] SubmittingTheseAchieveents;

	internal static bool DoSignInCheck = false;

	public Player_SpringCentreManager()
	{
		SubmittingTheseAchieveents = new bool[29];
	}

	public void UpdatevPlayer_SpringCentreManager(LiveStats livestats, PlayerStats stats, SocialData socialData, Achievements_tlv achievements, Player player)
	{
		if (!livestats.HasTriedToSignInToSpringCentre && !SpringCenterManager.Instance().IsSignedIn() && menuStateManager.menustate == MenuState.Title)
		{
			bool flag = false;
			if (Flags.PlatformIsAndroid)
			{
				if (stats.TotalRaidsAttempted < 2)
				{
					flag = true;
				}
				if (Achievements_tlv.HasEverSignedInToGPGS_Android)
				{
					flag = true;
				}
			}
			else if (Achievements_tlv.HasEverSignedInToGameCentre_IOS)
			{
				flag = true;
			}
			if (flag)
			{
				SpringCenterManager.Instance().SignIn();
				player.InitializeSignInToLocalGameCenter();
				livestats.HasTriedToSignInToSpringCentre = true;
			}
		}
		if (!SpringCenterManager.Instance().IsSignedIn())
		{
			return;
		}
		if (!IsUbmittingAchievements)
		{
			if (achievements.HasNewAchievementsToUpload)
			{
				achievementsToSubmit = new List<SpringCenterManager.AchievementSubmissionData>();
				for (int i = 0; i < achievements.achievemnts_Statuses.Length; i++)
				{
					SubmittingTheseAchieveents[i] = false;
					if (achievements.achievemnts_Statuses[i].HasBeenEarned && !achievements.achievemnts_Statuses[i].HasBeenSetToServer_Apple)
					{
						SpringCenterManager.AchievementSubmissionData achievementSubmissionData = new SpringCenterManager.AchievementSubmissionData();
						if (achievements.AchievementIDs == null)
						{
							achievements.ConstructAchievements();
						}
						achievementSubmissionData.identifier = achievements.AchievementIDs[i];
						achievementSubmissionData.value = 100f;
						achievementsToSubmit.Add(achievementSubmissionData);
						SubmittingTheseAchieveents[i] = true;
					}
				}
				if (achievementsToSubmit.Count > 0)
				{
					SpringCenterManager.Instance().SubmitAchievementChained(achievementsToSubmit);
					IsUbmittingAchievements = true;
				}
			}
		}
		else if (SpringCenterManager.lastKnownSubmittingAchievementChainedStatus != SpringCenterManager.SubmittingAchievementChainedStatusKind.SUBMITTING_ACHIEVEMENT_CHAINED)
		{
			if (SpringCenterManager.lastKnownSubmittingAchievementChainedStatus == SpringCenterManager.SubmittingAchievementChainedStatusKind.SUBMITTING_ACHIEVEMENT_CHAINED_FAILED)
			{
				IsUbmittingAchievements = false;
			}
			else if (SpringCenterManager.lastKnownSubmittingAchievementChainedStatus == SpringCenterManager.SubmittingAchievementChainedStatusKind.SUBMITTING_ACHIEVEMENT_CHAINED_SUCCEEDED)
			{
				IsUbmittingAchievements = false;
				bool flag2 = false;
				for (int j = 0; j < SubmittingTheseAchieveents.Length; j++)
				{
					if (SubmittingTheseAchieveents[j])
					{
						flag2 = true;
						achievements.achievemnts_Statuses[j].HasBeenSetToServer_Apple = true;
					}
				}
				if (flag2)
				{
					player.SaveThisPlayer();
				}
			}
		}
		if (!livestats.LastestScoreHasBeenUploadedToSpringCenter)
		{
			SpringCenterManager.Instance().SubmitScore(LEADERBOARD_ID, player.stats.GetBestDistance_DisplayInt());
			livestats.LastestScoreHasBeenUploadedToSpringCenter = true;
		}
	}
}
