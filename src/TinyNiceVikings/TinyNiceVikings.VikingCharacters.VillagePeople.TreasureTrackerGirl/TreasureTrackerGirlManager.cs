using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Gashapon.GachaRevealScreen;
using TinyNiceVikings.VikingCharacters.VillagePeople.TreasureTrackerGirl.gs;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.TreasureTrackerGirl;

internal class TreasureTrackerGirlManager
{
	private TREASURESTATE displaystate;

	private TreasureTracker treassuretracker;

	private float Timer;

	public bool IsComplete;

	private GachaRevealManager gachareveal;

	public TreasureTrackerGirlManager()
	{
		IsComplete = false;
		treassuretracker = new TreasureTracker();
		displaystate = TREASURESTATE.WaitingToStart;
	}

	public void UpdateTreasureTrackerGirlManager(float DeltaTime, Player player)
	{
		if (displaystate == TREASURESTATE.WaitingToStart)
		{
			Timer += DeltaTime;
			if (Timer > 0.5f)
			{
				treassuretracker.SayThis(TreasureTrackerIntroText.GetIntroText(player));
				displaystate = TREASURESTATE.ShowingIntroSpeech;
				Timer = 0f;
			}
		}
		if (displaystate == TREASURESTATE.ShowingIntroSpeech && DoTextBox(player))
		{
			gst gst = new gst(player);
			displaystate = TREASURESTATE.GivingShit;
			gachareveal = new GachaRevealManager(gst.gc, player, _WillUseLerper: true, 0f, GachaLocation.Maria);
			player.checkInSystem.ClaimTreasuerTracker();
			player.SaveThisPlayer();
		}
		if (displaystate == TREASURESTATE.GivingShit && gachareveal.UpdateGachaRevealManager(DeltaTime, player))
		{
			displaystate = TREASURESTATE.ShowingPostText;
			treassuretracker.SayThis(TreasureTrackerIntroText.GetPostIntroText(player));
		}
		if (displaystate == TREASURESTATE.ShowingPostText && DoTextBox(player))
		{
			displaystate = TREASURESTATE.Complete;
			IsComplete = true;
		}
		treassuretracker.UpdateTreasureTracker(DeltaTime);
	}

	public bool DoTextBox(Player player)
	{
		bool result = false;
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || player.inputmap.BackTapped)
		{
			if (!treassuretracker.textbox.textbox.paragraph.ParagraphIsComplete)
			{
				treassuretracker.textbox.textbox.paragraph.AutoCompleteParagraph();
			}
			else
			{
				result = true;
				treassuretracker.StopTalking();
			}
			player.inputmap.ConsumBackButton();
		}
		return result;
	}

	public void DrawTreasureTrackerGirlManager(SpriteBatch pointspritebatch)
	{
		treassuretracker.DrawTreassureTracker(pointspritebatch);
	}

	public void PostDraw(SpriteBatch pointspritebatch)
	{
		treassuretracker.DrawTreassureTrackerTextBox(pointspritebatch);
		if (displaystate == TREASURESTATE.GivingShit)
		{
			gachareveal.DrawGachaRevealManager(pointspritebatch);
		}
	}
}
