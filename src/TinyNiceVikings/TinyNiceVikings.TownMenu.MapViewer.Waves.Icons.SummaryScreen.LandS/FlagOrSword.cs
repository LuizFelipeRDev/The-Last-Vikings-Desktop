using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.LandS;

internal class FlagOrSword : GameObject
{
	public FlagOrSword(bool IsFlag, bool IsBarricade, bool isSword, bool LandBattleIsAvailable_FromTimeCheck_FlagIsNotDim)
	{
		if (IsFlag)
		{
			DrawRect = new Rectangle(442, 33, 17, 17);
		}
		else if (IsBarricade)
		{
			DrawRect = new Rectangle(845, 0, 17, 17);
		}
		else
		{
			DrawRect = new Rectangle(863, 0, 17, 17);
		}
		if (IsFlag && !LandBattleIsAvailable_FromTimeCheck_FlagIsNotDim)
		{
			SetAllColours(0.4f, 0.4f, 0.4f);
			SetAlpha(0.7f);
		}
		SetDrawOriginToCentre();
		scale = 3f;
	}

	public void DrawFlagOrSword(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet2, Offset);
	}
}
