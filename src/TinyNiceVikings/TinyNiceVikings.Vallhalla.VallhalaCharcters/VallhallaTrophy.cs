using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Particles;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Game.World.Relics;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters;

internal class VallhallaTrophy : GameObject
{
	private bool IsBeingCarried;

	private BounceController bouncer;

	private bool RelicIsExploding;

	private RelicExploder relicexploder;

	private float ScaleMult;

	private ItemBubbleShield itembubbleshield;

	public VallhallaTrophy(int RelicTaken, RelicStatus relisstatus)
	{
		ScaleMult = 1f;
		if (RelicTaken > -1)
		{
			bActive = true;
			DrawRect = RelicData.GetRelicRectangle((TownName)RelicTaken);
			scale = 3f;
			SetDrawOriginToCentre();
			DrawOrigin.Y = DrawRect.Height;
			IsBeingCarried = true;
			if (relisstatus.ThisTownStatus == TOWNSTATUS.Held)
			{
				itembubbleshield = new ItemBubbleShield(relisstatus);
				itembubbleshield.DrawOrigin.Y = (float)itembubbleshield.DrawRect.Height - 2f;
			}
		}
		else
		{
			bActive = false;
		}
	}

	public void DestroyRelicNow()
	{
		relicexploder = new RelicExploder(vLocation, _UseWorldSpace: true, 0f, itembubbleshield != null);
		if (itembubbleshield != null)
		{
			itembubbleshield.SetAlpha(AlphaTargetOnly: true, 0.3f, 1f, 0f);
		}
		else
		{
			SetAlpha(AlphaTargetOnly: true, 0.3f, 1f, 0f);
		}
		RelicIsExploding = true;
	}

	public void UpdateVallhallaTrophy(float DeltaTime, ValkyrieManager valkyriemanager)
	{
		if (!bActive)
		{
			return;
		}
		if (IsBeingCarried)
		{
			vLocation = valkyriemanager.Valkyries[1].flyinglady.vLocation;
			vLocation.Y += 4f * scale;
			if (valkyriemanager.Valkyries[1].flyinglady.Frame == 0)
			{
				vLocation.Y -= 1f * scale;
			}
			else if (valkyriemanager.Valkyries[1].flyinglady.Frame == 2 || valkyriemanager.Valkyries[0].flyinglady.Frame == 3)
			{
				vLocation.Y += 1f * scale;
			}
			if (valkyriemanager.DropRelicNow)
			{
				IsBeingCarried = false;
				bouncer = new BounceController(vLocation, -100f, 0f, 0.4f, 0.5f, 150f, 500f, 6);
			}
		}
		else if (RelicIsExploding)
		{
			relicexploder.UpdateRelicExploder(DeltaTime);
			UpdateColours(DeltaTime);
			if (itembubbleshield == null)
			{
				ScaleMult -= DeltaTime * 3f;
				scale = 3f * ScaleMult;
			}
		}
		else
		{
			vLocation += bouncer.UpdateBounceController_GetChangeFromLastFrame(DeltaTime);
		}
		if (itembubbleshield != null)
		{
			itembubbleshield.UpdateColours(DeltaTime);
		}
	}

	public void DrawVallhallaTrophy(SpriteBatch pointspritebatch)
	{
		if (bActive)
		{
			WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet2);
			if (itembubbleshield != null)
			{
				itembubbleshield.vLocation = vLocation;
				itembubbleshield.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheet);
			}
			if (RelicIsExploding)
			{
				relicexploder.DrawRelicExploder(pointspritebatch);
			}
		}
	}
}
