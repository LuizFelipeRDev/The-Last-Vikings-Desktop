using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.RowBar.Balancing;

namespace TinyNiceVikings.Game.RowBar.RowBarIcons;

internal class RowBarIconManager
{
	private RowBarIcon icon;

	public float XPosition;

	public RowBarIconManager(TargetZone targetzon, bool IsLandBattle)
	{
		icon = new RowBarIcon(targetzon, IsLandBattle);
	}

	public void SetUpWithNewBar(float XOffset)
	{
		XPosition = XOffset;
		icon.SetUpWithNewBar();
	}

	public void PlayerJustCompletedStroke(bool WasCorrectZone)
	{
		if (!WasCorrectZone)
		{
			icon.PlayerJustFinishedRow_ThisWasTheWrongOne();
		}
	}

	public void UpdateRowBarIconManager(float DeltaTime)
	{
		icon.UpdateRowBarIcon(DeltaTime);
	}

	public void DrawRowBarIconManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		icon.DrawRowBarIcon(pointspritebatch, Offset + new Vector2(XPosition, 0f));
	}
}
