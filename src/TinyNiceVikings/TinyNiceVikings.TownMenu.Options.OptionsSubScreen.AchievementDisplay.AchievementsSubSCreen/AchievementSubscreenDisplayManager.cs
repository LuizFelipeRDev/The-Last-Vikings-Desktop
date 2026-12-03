using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Gashapon.GachaRevealScreen;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.AchievementDisplay.AchievementsSubSCreen;

internal class AchievementSubscreenDisplayManager
{
	public Vector2 SubScreenOffset;

	private LerpHandler_Float lerper;

	private bool Active;

	private bool Exiting;

	private CheevValkyrie cheevemessage;

	private CheeveconDisplay cheeveicon;

	private UITextButton backbutton;

	private AchievmentRewards achievementrewards;

	private UITextButton ClaimRewardButton;

	private bool CanClaimReward = false;

	private GachaRevealManager gachadisplay;

	private bool ShowingGacha;

	private int ID;

	public bool ClaimedSomething;

	public AchievementSubscreenDisplayManager()
	{
		SubScreenOffset = Vector2.Zero;
		lerper = new LerpHandler_Float();
		CanClaimReward = false;
		ClaimedSomething = false;
	}

	public void ActivateSubSCreen(int IndexOfAchievement, Player player)
	{
		ClaimedSomething = false;
		ID = IndexOfAchievement;
		if (achievementrewards == null)
		{
			achievementrewards = new AchievmentRewards();
		}
		CanClaimReward = false;
		if (player.achievements.achievemnts_Statuses[IndexOfAchievement].HasBeenEarned && !player.achievements.achievemnts_Statuses[IndexOfAchievement].rewardclaimed)
		{
			CanClaimReward = true;
			ClaimRewardButton = new UITextButton(Localization.GetText(1828));
			ClaimRewardButton.vLocation = new Vector2(800f, 675f);
		}
		Active = true;
		lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
		backbutton = ButtonGetter.GetBackButton();
		cheevemessage = new CheevValkyrie(IndexOfAchievement, player, CanClaimReward);
		cheeveicon = new CheeveconDisplay(IndexOfAchievement, player);
		Exiting = false;
	}

	public void UpdateAchievementSubscreenDisplayManager(float DeltaTime, Player player, Vector2 Offset)
	{
		if (!Active)
		{
			return;
		}
		Offset.X += 1024f;
		lerper.UpdateLerpHandler(DeltaTime);
		SubScreenOffset = new Vector2(lerper.Value, 0f);
		if (!ShowingGacha)
		{
			bool flag = backbutton.IsClicked(player.player.touchinput, Offset + SubScreenOffset);
			if (player.inputmap.BackTapped)
			{
				flag = true;
			}
			if (flag && lerper.Value < -1000f && !Exiting)
			{
				Exiting = true;
				lerper.SetLerp(SetStartingSize: false, 0f, 0f, 3f);
			}
			if (Exiting && lerper.Value >= 0f)
			{
				Active = false;
				Offset.X = 0f;
			}
		}
		cheevemessage.UpdateCheevValkyrie(DeltaTime);
		if (CanClaimReward && ClaimRewardButton.IsClicked(player.player.touchinput, Offset + SubScreenOffset))
		{
			ClaimedSomething = true;
			CanClaimReward = false;
			if (!player.achievements.achievemnts_Statuses[ID].rewardclaimed && player.achievements.achievemnts_Statuses[ID].HasBeenEarned)
			{
				player.achievements.achievemnts_Statuses[ID].rewardclaimed = true;
				ShowingGacha = true;
				gachadisplay = new GachaRevealManager(achievementrewards.getGachaReward((ACHIEVEMENT_TYPE)ID), player, _WillUseLerper: true, 0f, GachaLocation.Achievement);
			}
		}
		if (ShowingGacha && gachadisplay.UpdateGachaRevealManager(DeltaTime, player))
		{
			ShowingGacha = false;
			cheevemessage = new CheevValkyrie(ID, player, CanClaimReward);
			cheeveicon.DisableClaim();
		}
		player.inputmap.ConsumBackButton();
	}

	public void DrawAchievementSubscreenDisplayManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (Active)
		{
			Offset.X += 1024f;
			backbutton.DrawButton(pointspritebatch, SubScreenOffset + Offset);
			cheeveicon.DrawCheeveconDisplay(pointspritebatch, SubScreenOffset + Offset);
			cheevemessage.DrawCheevValkyrie(pointspritebatch, SubScreenOffset + Offset);
			if (CanClaimReward)
			{
				ClaimRewardButton.DrawButton(pointspritebatch, SubScreenOffset + Offset);
			}
			if (ShowingGacha)
			{
				gachadisplay.DrawGachaRevealManager(pointspritebatch);
			}
		}
	}
}
