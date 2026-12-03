using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.RewardsScreen.Panel;

internal class InfoPanel
{
	private bool IsFuture;

	private PanelText paneltext;

	private bool HasClaimed;

	private int Score;

	private Vector2 Position;

	private GameObject BG;

	private Vector2 BGScale;

	private WaveTokens wavetokens;

	private UITextButton claimbutton;

	public InfoPanel(int Page, Player player, float CentreX, float StartHeight, int EventID, int Tkn)
	{
		BG = new GameObject();
		BG.SetAllColours(ColourData.GoldTextColour);
		BG.SetAlpha(0.3f);
		BG.DrawOrigin.X = 0.5f;
		BG.DrawRect = Game1.WHitePixelRect;
		BG.vLocation.X = CentreX;
		BGScale = new Vector2(RewardEntry.Width + 20f, 200f + 200f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		Position = new Vector2(CentreX, StartHeight + 20f);
		HasClaimed = true;
		int rank = -1;
		switch (Page)
		{
		case -1:
			if (CurrentEventStaticHolder.HasEventInThePast)
			{
				bool IsFinal2 = false;
				rank = player.worldbossstatus.GetFinalRank(CurrentEventStaticHolder.QuickGetEventFrom_PAST_CheckFirst(QuickGet: true).Event_ID, out IsFinal2);
				Score = player.worldbossstatus.getScore(CurrentEventStaticHolder.QuickGetEventFrom_PAST_CheckFirst(QuickGet: true).Event_ID);
				if (Score > 0)
				{
					HasClaimed = player.worldbossstatus.GetCC(CurrentEventStaticHolder.QuickGetEventFrom_PAST_CheckFirst(QuickGet: true).Event_ID);
				}
			}
			break;
		case 0:
			if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
			{
				bool IsFinal = false;
				rank = player.worldbossstatus.GetFinalRank(CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).Event_ID, out IsFinal);
			}
			break;
		}
		wavetokens = new WaveTokens(player, EventID, Tkn);
		paneltext = new PanelText(player, Page, HasClaimed, Score, rank);
		if (Page == 1)
		{
			IsFuture = true;
		}
		if (!HasClaimed && paneltext.CanClaim)
		{
			claimbutton = new UITextButton(Localization.GetText(246), 0.66666f);
			claimbutton.vLocation = new Vector2(CentreX, 200f + 150f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		}
	}

	public void CheckHasClaimed(Player player)
	{
		if (CurrentEventStaticHolder.HasEventInThePast)
		{
			HasClaimed = player.worldbossstatus.GetCC(CurrentEventStaticHolder.QuickGetEventFrom_PAST_CheckFirst(QuickGet: true).Event_ID);
			paneltext.Reset(HasClaimed);
		}
	}

	public bool UpdateInfoPanel(float DeltaTime, Vector2 Offset, Player player, ref bool ShowingClaim)
	{
		bool result = false;
		wavetokens.UpdateWaveTokens();
		if (claimbutton != null && paneltext.CanClaim && !HasClaimed && claimbutton.IsClicked(player.player.touchinput, Offset, 10f, 10f) && !ShowingClaim)
		{
			result = true;
		}
		paneltext.UpdatePanelText();
		return result;
	}

	public void DrawInfoPanel(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		BG.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, BGScale);
		paneltext.DrawPanelText(Position + Offset, pointspritebatch);
		wavetokens.DrawWaveTokens(pointspritebatch, Position + Offset);
		if (paneltext.CanClaim && !HasClaimed)
		{
			claimbutton.DrawButton(pointspritebatch, Offset);
		}
	}
}
