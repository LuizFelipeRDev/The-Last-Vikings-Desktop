using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Economy;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.TargetIcon;

internal class TargetIcon : GameObject
{
	private static bool SinUpdated;

	private static float SinTime;

	private static float SinPoint;

	private Texture2D texture;

	public TargetIcon(int Wave, int TownIndex)
	{
		DrawRect = TargetRewards.GetRewardIconRect(TargetRewards.DoesThisLevelHaveASpecialTargetReward(Wave, TownIndex), ref texture);
		scale = 2f;
		SetDrawOriginToCentre();
		SinUpdated = false;
	}

	public void UpdateTargetIcon(float DeltaTime)
	{
		if (!SinUpdated)
		{
			SinUpdated = true;
			SinPoint = SinOscillator.OscillateWithSin(ref SinTime, 1f, DeltaTime);
		}
	}

	public void DrawTargetIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.Y += SinPoint * 5f;
		Draw(pointspritebatch, texture, Offset);
		SinUpdated = false;
	}
}
