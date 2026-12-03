using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.PreBattleDisplay.MainPageButtons;

internal class MainPageButtonManager
{
	private UITextButton RewardButton;

	private UITextButton PartyButton;

	private PlayButtonManager playbutton;

	private WaveButtonSelector wavebutton;

	private bool UsingStartingWave;

	public MainPageButtonManager(int Page, Player player, EventHolder eventholder)
	{
		float num = 200f;
		RewardButton = new UITextButton(Localization.GetText(271));
		RewardButton.vLocation = new Vector2(840f, 300f);
		if (FlagSettings.AllowParties_InEvents)
		{
			PartyButton = new UITextButton("PARTY");
			PartyButton.vLocation = new Vector2(840f, 400f);
		}
		UsingStartingWave = false;
		playbutton = new PlayButtonManager(Page, player);
		if (Page == 0)
		{
			UsingStartingWave = true;
			wavebutton = new WaveButtonSelector(player, eventholder);
		}
	}

	public void UpdateMainPageButtonManager(Player player, float DeltaTime, Vector2 Offset, out bool SwitchToRewards, out bool PressedPlay, EventHolder eventholder, Vector2 RewardsOffset, out bool SwitchToParty)
	{
		SwitchToRewards = false;
		PressedPlay = false;
		bool somethingChanged = false;
		SwitchToParty = false;
		if (RewardsOffset.X != 0f)
		{
			return;
		}
		if (Offset.X == 0f)
		{
			SwitchToRewards = RewardButton.IsClicked(player.player.touchinput, Vector2.Zero, 10f, 10f);
			if (FlagSettings.AllowParties_InEvents)
			{
				SwitchToParty = PartyButton.IsClicked(player.player.touchinput, Vector2.Zero, 10f, 10f);
			}
		}
		if (UsingStartingWave && CurrentEventStaticHolder.HasCurrentlyActiveEvent)
		{
			somethingChanged = wavebutton.UpdateWaveButtonSelector(player, Offset, eventholder, DeltaTime);
		}
		PressedPlay = playbutton.UpdatePlayButtonManager(DeltaTime, player, Offset, somethingChanged);
	}

	public void DrawMainPageButtonManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (Offset.X < 0f)
		{
			Offset.X = 0f - Offset.X;
		}
		RewardButton.DrawButton(pointspritebatch, Offset);
		if (FlagSettings.AllowParties_InEvents)
		{
			PartyButton.DrawButton(pointspritebatch, Offset);
		}
		playbutton.DrawPlayButton(pointspritebatch, Offset);
		if (UsingStartingWave && CurrentEventStaticHolder.HasCurrentlyActiveEvent)
		{
			wavebutton.DrawWaveButtonSelector(pointspritebatch, Offset);
		}
	}
}
