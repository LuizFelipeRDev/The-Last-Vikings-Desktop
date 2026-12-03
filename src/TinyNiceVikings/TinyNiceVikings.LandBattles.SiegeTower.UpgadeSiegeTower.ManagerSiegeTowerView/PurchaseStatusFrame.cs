using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StatusAndUpgradesPage;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StatusFrame;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView;

internal class PurchaseStatusFrame : GameObject
{
	private StatusPageFrameHeading statuspageheading;

	private GameObject OtherBit;

	private StatusText statustext;

	public NextPurchaseDisplay nextpurchase;

	private Vector2 vScale;

	private Vector2 HeadingPos;

	private Vector2 ExtraFrameOffset;

	public PurchaseStatusFrame(SiegeTowerPage towerpage, Player player)
	{
		DrawRect = new Rectangle(78, 650, 60, 64);
		SetDrawOriginToCentre();
		scale = 3f;
		statuspageheading = new StatusPageFrameHeading(towerpage);
		vLocation = new Vector2(170f, 200f);
		OtherBit = new GameObject();
		OtherBit.DrawRect = new Rectangle(82, 650, 60, 64);
		OtherBit.SetDrawOriginToCentre();
		OtherBit.scale = 3f;
		OtherBit.DrawOrigin.X = 10f;
		DrawOrigin.X = DrawRect.Width - 10;
		OtherBit.vLocation = vLocation;
		statustext = new StatusText(towerpage, player);
		nextpurchase = new NextPurchaseDisplay(vLocation.Y, towerpage, player, statustext.CurrentSubLevel, statustext.TotalSubLevels);
		if (nextpurchase.IsAtMax)
		{
			statustext.SetMax();
		}
		if (FlagSettings.UseNewSiegeTowerPurchaseLayout)
		{
			DrawRect = Game1.WHitePixelRect;
			vScale = new Vector2(250f, 90f);
			SetDrawOriginToCentre();
			vLocation.Y = 315f;
			SetAllColours(ColourData.StandardDarkBGCenter);
			HeadingPos = new Vector2(170f, 40f);
			ExtraFrameOffset = new Vector2(-30f, -4f);
		}
	}

	public void updatePurchaseStatusFrame(float DeltaTime)
	{
	}

	public void DrawPurchaseStatusFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (FlagSettings.UseNewSiegeTowerPurchaseLayout)
		{
			vScale.Y = 90f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			vLocation.X = 200f;
			vLocation.Y = 165f + 150f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset + ExtraFrameOffset, vScale);
			HeadingPos.Y = 124f + 40f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			statuspageheading.DrawStatusPageFrameHeading(pointspritebatch, Offset + HeadingPos);
		}
		else
		{
			Draw(pointspritebatch, AssetContainer.UISheet, Offset);
			OtherBit.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
			statuspageheading.DrawStatusPageFrameHeading(pointspritebatch, Offset + vLocation);
		}
		statustext.DrawStatusText(pointspritebatch, Offset + vLocation, nextpurchase.IsAtMax);
		nextpurchase.DrawNextPurchaseDisplay(pointspritebatch, Offset);
	}
}
