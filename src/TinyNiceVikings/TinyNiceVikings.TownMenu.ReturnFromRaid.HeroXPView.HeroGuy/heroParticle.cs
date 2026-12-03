using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.HeroGuy;

internal class heroParticle : GameObject
{
	private float Speed;

	public heroParticle(float ParentScale)
	{
		switch (Game1.Rnd.Next(0, 3))
		{
		case 0:
			DrawRect = new Rectangle(217, 4, 1, 4);
			break;
		case 1:
			DrawRect = new Rectangle(219, 4, 1, 5);
			break;
		default:
			DrawRect = new Rectangle(221, 4, 1, 10);
			break;
		}
		SetDrawOriginToCentre();
		scale = ParentScale;
		bActive = false;
	}

	public bool TryToSpawnNewParticle()
	{
		bool result = false;
		if (!bActive)
		{
			bActive = true;
			vLocation.Y = 0f;
			vLocation.X = Game1.Rnd.Next((int)(16f * (0f - scale)), (int)(16f * scale));
			Speed = Game1.Rnd.Next(100, 200);
			SetAlpha(AlphaTargetOnly: false, 0.5f, 0f, 1f);
			result = true;
		}
		return result;
	}

	public void UpdateheroParticle(float DeltaTime)
	{
		if (bActive)
		{
			vLocation.Y -= Speed * DeltaTime;
			if (vLocation.Y < 0f - (HeroXPPortraitManager.HeroGap - 100f) && fTargetAlpha != 0f)
			{
				SetAlpha(AlphaTargetOnly: true, 0.4f, 1f, 0f);
			}
			UpdateColours(DeltaTime);
			if (fAlpha == 0f)
			{
				bActive = false;
			}
		}
	}

	public void DrawheroParticle(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (bActive)
		{
			Draw(pointspritebatch, AssetContainer.UISheetTwo, Offset);
		}
	}
}
