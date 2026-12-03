using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;

internal class DurabilityBar : GameObject
{
	private GameObject LittleHammer;

	public DurabilityBar(int WeaponIndex, PlayerInventory inventory)
	{
		LittleHammer = new GameObject();
		LittleHammer.scale = SceneData.PixelScale;
		LittleHammer.DrawRect = new Rectangle(912, 674, 4, 4);
		LittleHammer.SetDrawOriginToCentre();
	}

	public void UpdateDurabilityBar(float DeltaTime)
	{
	}

	public void DrawDurabilityBar(SpriteBatch pointspritebatch, Vector2 Offset, float QuarterOfFrameWidth)
	{
		LittleHammer.Draw(pointspritebatch, AssetContainer.UISheet, Offset + new Vector2(0f - QuarterOfFrameWidth + (float)LittleHammer.DrawRect.Width * LittleHammer.scale, 0f - QuarterOfFrameWidth));
	}
}
