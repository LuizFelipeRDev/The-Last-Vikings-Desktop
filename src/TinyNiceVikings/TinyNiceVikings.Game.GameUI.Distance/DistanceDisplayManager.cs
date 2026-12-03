using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.GameUI.Distance;

internal class DistanceDisplayManager
{
	private MainFrameForDistance mainframe;

	private LerpHandler_Float toplerper;

	private LerpHandler_Float sublerper;

	private Vector2 TopOffset;

	private Vector2 BaseOffset;

	private PlayerDistanceDisplay playerdistancedisplay;

	private HighScoreDisplay highscoredisplay;

	public DistanceDisplayManager(Player player)
	{
		toplerper = new LerpHandler_Float();
		toplerper.SetLerp(SetStartingSize: true, -512f, 0f, 3f);
		mainframe = new MainFrameForDistance();
		TopOffset = new Vector2(toplerper.Value, 0f);
		playerdistancedisplay = new PlayerDistanceDisplay();
		highscoredisplay = new HighScoreDisplay(player);
		sublerper = new LerpHandler_Float();
		sublerper.SetLerp(SetStartingSize: false, 0f, 0f, 3f);
		BaseOffset = new Vector2(sublerper.Value, 0f);
	}

	public void UpdateDistanceDisplayManager(float DeltaTime, Player player)
	{
		toplerper.UpdateLerpHandler(DeltaTime);
		sublerper.UpdateLerpHandler(DeltaTime);
		TopOffset = new Vector2(toplerper.Value, 0f);
		BaseOffset = new Vector2(sublerper.Value, 0f);
		playerdistancedisplay.UpdatePlayerDistanceDisplay(player, DeltaTime);
		highscoredisplay.UpdateHighScoreDisplay(DeltaTime, player);
	}

	public void DrawDistanceDisplayManager(SpriteBatch pointspritebatch)
	{
		mainframe.DrawMainFrameForDistance(pointspritebatch, TopOffset);
		playerdistancedisplay.DrawPlayerDistanceDisplay(pointspritebatch, TopOffset);
		highscoredisplay.DrawHighScoreDisplay(pointspritebatch, TopOffset + BaseOffset, playerdistancedisplay.Distance);
	}
}
