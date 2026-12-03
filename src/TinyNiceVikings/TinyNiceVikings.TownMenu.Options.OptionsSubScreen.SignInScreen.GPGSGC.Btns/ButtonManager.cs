using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.SubScreenIcons;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.GPGSGC.Btns;

internal class ButtonManager
{
	private SubScreenIconText subscreentext;

	private UITextButton StripAchievementsButton;

	private GameCentre_GPGSIcon gcIcon;

	private bool ScrubbingAchievements;

	public ButtonManager()
	{
		gcIcon = new GameCentre_GPGSIcon();
		gcIcon.vLocation = new Vector2(900f, 650f);
		subscreentext = new SubScreenIconText(IsSignedIn: true, SignInSCreenState.Leaderboards);
		StripAchievementsButton = new UITextButton(Localization.GetText(1661));
		StripAchievementsButton.vLocation = new Vector2(512f, 675f);
	}

	public void UpdateButtonManager(float DeltaTime, Player player, Vector2 Offset)
	{
		if (Offset.X == 0f)
		{
			if (player.player.touchinput.MultiTouchTapArray[0].X > 0f && MathStuff.CheckPointCollision(CollisionFromCentre: true, gcIcon.vLocation, gcIcon.scale, gcIcon.DrawRect.Width, (float)gcIcon.DrawRect.Height * Sengine.ScreenRatioUpwardsMultiplier.Y, player.player.touchinput.MultiTouchTapArray[0]))
			{
				SpringCenterManager.Instance().ShowLeaderboard(GPGS_GCManager.GetLEaderboardID());
			}
			if (StripAchievementsButton.IsClicked(player.player.touchinput, Offset, 3f, 5f) && StripAchievementsButton.bActive)
			{
				player.achievements.StripAchievements();
				player.achievements.ScrubAllAchievements(player);
				StripAchievementsButton.SetText(Localization.GetText(1662));
				StripAchievementsButton.SetToGreyedOut();
			}
		}
	}

	public void DrawButtonManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		subscreentext.DrawSubScreenIconText(pointspritebatch, Offset + gcIcon.vLocation);
		gcIcon.DrawGameCentre_GPGSIcon(pointspritebatch, Offset);
		StripAchievementsButton.DrawButton(pointspritebatch, Offset);
	}
}
