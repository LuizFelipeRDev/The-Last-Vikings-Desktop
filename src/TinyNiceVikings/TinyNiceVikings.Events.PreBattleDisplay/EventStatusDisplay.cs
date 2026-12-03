using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Gashapon.GachaRevealScreen.Chest.ItemGet.AwardHUD;
using TinyNiceVikings.Network.Events;

namespace TinyNiceVikings.Events.PreBattleDisplay;

internal class EventStatusDisplay
{
	private List<HUD_Piece> displayentries;

	private bool PositionSet;

	private int currentPo;

	public EventStatusDisplay(Player player)
	{
		displayentries = new List<HUD_Piece>();
		int num = 0;
		HUD_Piece item = new HUD_Piece(Localization.GetText(247) + "??", num);
		currentPo = EventLeaderboardManager.CurrentEventLeaderboardPosition;
		if (EventLeaderboardManager.CurrentEventLeaderboardPosition != 0)
		{
			item = new HUD_Piece(Localization.GetText(247) + EventLeaderboardManager.CurrentEventLeaderboardPosition, num);
		}
		num++;
		displayentries.Add(item);
		item = new HUD_Piece(Localization.GetText(248), num);
		num++;
		displayentries.Add(item);
		item = new HUD_Piece(Localization.GetText(249), num);
		num++;
		displayentries.Add(item);
		for (int i = 0; i < displayentries.Count; i++)
		{
			displayentries[i].vLocation.Y = i * 100;
		}
	}

	public void UpdateEventStatusDisplay(float DeltaTime, Player player, EventHolder eventholder)
	{
		if (currentPo != EventLeaderboardManager.CurrentEventLeaderboardPosition)
		{
			currentPo = EventLeaderboardManager.CurrentEventLeaderboardPosition;
			displayentries[0].TextToWrite = Localization.GetText(247) + EventLeaderboardManager.CurrentEventLeaderboardPosition;
		}
		player.worldbossstatus.UpdateBossTimer(eventholder);
		displayentries[1].TextToWrite = Localization.GetText(248) + player.worldbossstatus.TimerRemainingForEvent;
		for (int i = 0; i < displayentries.Count; i++)
		{
			displayentries[i].UpdateHUD_Piece(DeltaTime);
		}
		if ((!PositionSet || EventLeaderboardManager.NewPositionSet) && (EventLeaderboardManager.LeaderboardHasBeenSet || EventLeaderboardManager.NewPositionSet))
		{
			EventLeaderboardManager.NewPositionSet = false;
			PositionSet = true;
			displayentries[0] = new HUD_Piece(Localization.GetText(247) + EventLeaderboardManager.CurrentEventLeaderboardPosition, 0);
		}
	}

	public void DrawEventStatusDisplay(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < displayentries.Count; i++)
		{
			displayentries[i].DrawHUD_Piece(pointspritebatch, Offset + new Vector2(0f, 200f));
		}
	}
}
