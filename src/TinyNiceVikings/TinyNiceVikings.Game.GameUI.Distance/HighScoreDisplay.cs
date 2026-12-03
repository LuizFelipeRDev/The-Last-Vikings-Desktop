using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using Spring.Comms;

namespace TinyNiceVikings.Game.GameUI.Distance;

internal class HighScoreDisplay
{
	private bool UsingHighScores;

	private HighScoreFrame highscoreframe;

	private HighScoreNumberDisplay highscorenumberdisplay;

	private Vector2 VerticalOffset;

	private bool ShowFacebookLogIn;

	public HighScoreDisplay(Player player)
	{
		player.socialData.GetThisUID(SocialType.Facebook, out var HasThisID);
		if (HasThisID)
		{
			ShowFacebookLogIn = false;
		}
		else
		{
			ShowFacebookLogIn = true;
		}
		if (player.stats.TotalRaidsAttempted >= 2)
		{
			UsingHighScores = true;
			highscoreframe = new HighScoreFrame();
			highscorenumberdisplay = new HighScoreNumberDisplay(player, ShowFacebookLogIn);
			VerticalOffset = new Vector2(0f, 84f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		}
		else
		{
			UsingHighScores = false;
		}
	}

	public void UpdateHighScoreDisplay(float DeltaTime, Player player)
	{
		if (FlagSettings.DisableLeaderboads || !UsingHighScores)
		{
			return;
		}
		if (ShowFacebookLogIn)
		{
			if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f && FlagSettings.SkipFaceBook)
			{
			}
		}
		else
		{
			highscorenumberdisplay.UpdateHighScoreNumberDisplay(player, DeltaTime);
		}
	}

	public void DrawHighScoreDisplay(SpriteBatch pointspritebatch, Vector2 Offset, int ActiveScore)
	{
		if (!FlagSettings.DisableLeaderboads && UsingHighScores)
		{
			highscoreframe.DrawHighScoreFrame(pointspritebatch, Offset);
			highscorenumberdisplay.DrawHighScoreNumberDisplay(pointspritebatch, Offset + VerticalOffset, ShowFacebookLogIn, ActiveScore);
		}
	}
}
