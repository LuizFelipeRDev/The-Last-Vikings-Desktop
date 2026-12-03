using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.HeroGuy;

internal class CentreBeam : GameObject
{
	private GameObject ThinOne;

	public Vector2 vscale;

	public CentreBeam(float ParentScale)
	{
		scale = ParentScale;
		DrawRect = new Rectangle(217, 1, 11, 1);
		SetDrawOriginToCentre();
		DrawOrigin.Y = 1f;
		ThinOne = new GameObject();
		ThinOne.DrawRect = new Rectangle(229, 1, 7, 1);
		ThinOne.SetDrawOriginToCentre();
		ThinOne.DrawOrigin.Y = 1f;
		vscale = new Vector2(ParentScale, HeroXPPortraitManager.HeroGap);
	}

	public void UpdateCentreBeam(float DeltaTime)
	{
		ThinOne.AlphaCycle(0.3f, 1f, 0.6f);
		ThinOne.UpdateColours(DeltaTime);
		AlphaCycle(0.8f, 1f, 0.6f);
		SetAllColours(1f, 1f, 1f);
		UpdateColours(DeltaTime);
	}

	public void DrawCentreBeam(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheetTwo, Offset, vscale);
		ThinOne.Draw(pointspritebatch, AssetContainer.UISheetTwo, Offset, vscale);
	}
}
