using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons;

internal class VikingsInBaseCampDisplay : GameObject
{
	private string Value;

	public VikingsInBaseCampDisplay(int TownIndex, RelicStatus relisstatus, int WaveIndex, Player player)
	{
		bActive = false;
		if (relisstatus.Thisrelicstatus != RELICSTATUS.NOTHELD)
		{
			Value = relisstatus.BarricadeHealthRemaining.ToString() ?? "";
			bActive = true;
			scale = 3f;
			SetAllColours(0.2f, 0.3f, 0.3f);
			if (relisstatus.Thisrelicstatus != RELICSTATUS.HELDBYPLAYER)
			{
				Value = "x";
			}
			else if (relisstatus.BarricadeHealthRemaining > 0)
			{
				SetAllColours(0.4f, 0.6f, 0.6f);
			}
			Vector2 vector = SpringFontUtil.MeasureString(Value, AssetContainer.PixelFont);
			vLocation.X = 0f - vector.X * scale * 0.5f;
			vLocation.Y = 42f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
	}

	public void UpdateVikingsInBaseCampDisplay()
	{
	}

	public void DrawVikingsInBaseCampDisplay(SpriteBatch pointspritebatch, Vector2 PositionOfParent)
	{
		if (!bActive)
		{
		}
	}
}
