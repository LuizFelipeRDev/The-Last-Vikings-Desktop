using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Iap;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.IAP_View;

internal class IAPButton : GameObject
{
	private GameObject textclr;

	private VikingsPType packtype;

	private int requiredLevels;

	private bool IsActive;

	public IAPButton(TravellingGuyMessageDisplayHandler displayhandler)
	{
		DrawRect = new Rectangle(511, 82, 51, 65);
		IsActive = true;
		vLocation = new Vector2(750f, 600f);
		SetDrawOriginToCentre();
		scale = 3f;
		textclr = new GameObject();
		textclr.scale = 4f;
		textclr.vLocation = new Vector2(0f, 73f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		textclr.SetColoursToXNAColours(TargetColoursOnly: false, Color.YellowGreen);
		packtype = VikingsPType.FirstTimeBuyerPack_t05;
		if (displayhandler.apytype == VikingsPType.SecondTimeBuyerPack_t09)
		{
			packtype = VikingsPType.SecondTimeBuyerPack_t09;
		}
		requiredLevels = (packtype == VikingsPType.SecondTimeBuyerPack_t09)
			? TravellingSalesmanScheduler.SecondPackLevelRequirement
			: TravellingSalesmanScheduler.FirstPackLevelRequirement;
	}

	public bool UpdateIAPButton(Player player, bool Exiting, Vector2 Offset, float DeltaTime)
	{
		bool flag = false;
		requiredLevels = (packtype == VikingsPType.SecondTimeBuyerPack_t09)
			? TravellingSalesmanScheduler.GetNextSupplyPackLevelRequirement(player)
			: TravellingSalesmanScheduler.FirstPackLevelRequirement;
		textclr.AlphaCycle(0.4f, 1f, 0.7f);
		textclr.UpdateColours(DeltaTime);
		if (IsActive && player.player.touchinput.MultiTouchTapArray[0].X >= 0f && !Exiting && Offset.Y == 0f)
		{
			flag = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation, scale, DrawRect.Width, DrawRect.Height, player.player.touchinput.MultiTouchTapArray[0]);
			if (flag)
			{
				player.player.touchinput.MultiTouchTapArray[0] = new Vector2(-10000f, -10000f);
			}
		}
		if (!IsActive)
		{
			SetAllColours(0.3f, 0.3f, 0.3f);
		}
		return flag;
	}

	public void SetCannotBuy()
	{
		IsActive = false;
		SetColours(TargetColoursOnly: false, 0.3f, 1f, 1f, 1f, 0.3f, 0.3f, 0.3f);
	}

	public void DrawIAPButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		if (IsActive)
		{
			TextFunctions.DrawJustifiedText("CLAIM", textclr.scale, vLocation + new Vector2(0f, -65f) + Offset, textclr.GetColour(), textclr.fAlpha, AssetContainer.PixelFont, pointspritebatch);
			TextFunctions.DrawJustifiedText("LEVEL " + requiredLevels, textclr.scale, vLocation + textclr.vLocation + Offset, textclr.GetColour(), textclr.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		}
	}
}
