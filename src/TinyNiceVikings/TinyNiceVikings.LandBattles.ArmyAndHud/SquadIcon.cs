using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.LandBattles.ArmyAndHud;

internal class SquadIcon : GameObject
{
	public SquadIcon(int Index, int TotalToMake)
	{
		DrawRect = new Rectangle(206, 320, 17, 16);
		SetDrawOriginToCentre();
		scale = 2f;
		vLocation = new Vector2(900 - (TotalToMake - Index) * 35, 734f);
	}

	public void PlayerJustKilledThisSquad()
	{
		DrawRect = new Rectangle(206, 336, 17, 16);
	}

	public void UpdateSquadIcon(float DeltaTime)
	{
	}

	public void DrawSquadIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}
