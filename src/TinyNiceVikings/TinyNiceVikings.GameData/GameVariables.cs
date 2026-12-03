using System;
using SEngine;
using TinyNiceVikings.Annalytics;
using TinyNiceVikings.Game;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.GameData;

internal class GameVariables
{
	internal static void InitializeGameVariables(ref Player[] players)
	{
		Game1.Rnd = new Random();
		players = new Player[1];
		players[0] = new Player(0);
		WorldLayoutData.CreateTowns();
		Game1.screenfade = new ScreenFade(Game1.WHitePixelRect);
		Game1.ClsCLR = new CLSColour();
		MetricsEventManager.SetPlayerRef(players[0]);
		Flags.UseTextRatioMultiplier = false;
	}
}
