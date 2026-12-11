using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Iap;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.IAP_View;

internal class IAP_Spcial_Heading : GameObject
{
	private string Text;

	private string TextTwo;

	private string TimeString;

	private bool IsSuccess;

	private PopLerper popleroer;

	private float Pmult;

	private VikingsPType vikingptype;

	public IAP_Spcial_Heading(bool MonsterBox)
	{
		SetUp();
		Text = Localization.GetText(2153);
		TextTwo = Localization.GetText(2154);
		Pmult = 0f;
	}

	public IAP_Spcial_Heading(VikingsPType _vikingptype)
	{
		SetUp();
		Text = Localization.GetText(2155);
		Pmult = 0f;
		vikingptype = _vikingptype;
		if (vikingptype == VikingsPType.FirstTimeBuyerPack_t05)
		{
			// Desktop: first pack, the Wolf pet reward for 10 land battles.
			Text = "LEVEL MILESTONE!";
			TextTwo = "10 LEVELS CLEARED!";
		}
		else if (vikingptype == VikingsPType.SecondTimeBuyerPack_t09)
		{
			// Desktop: repeatable supply pack; the milestone updates per claim.
			Text = "SUPPLY PACK!";
			TextTwo = "20 LEVELS CLEARED!";
		}
		else
		{
			TextTwo = " ";
		}
	}

	private void SetUp()
	{
		scale = 6f;
		SetAllColours(ColourData.GoldTextColour);
		vLocation = new Vector2(512f, 100f);
	}

	public void UpdateIAP_Spcial_Heading(float DeltaTime, Player player, bool HasMadePurchase = false)
	{
		AlphaCycle(0.3f, 1f, 0.7f);
		UpdateColours(DeltaTime);
		if (!IsSuccess && vikingptype == VikingsPType.SecondTimeBuyerPack_t09)
		{
			TextTwo = TravellingSalesmanScheduler.GetNextSupplyPackLevelRequirement(player) + " LEVELS CLEARED!";
		}
		if (HasMadePurchase && !PremiumCurrencyManager.PremiumOverlayactive
			&& ((vikingptype == VikingsPType.FirstTimeBuyerPack_t05 && player.travellingmerchentData.HasPurchasedFTBP0)
				|| vikingptype == VikingsPType.SecondTimeBuyerPack_t09))
		{
			Text = "REWARD CLAIMED!!";
			TextTwo = Localization.GetText(2160);
			IsSuccess = true;
		}
		if (IsSuccess)
		{
			if (popleroer == null)
			{
				popleroer = new PopLerper();
			}
			Pmult = popleroer.CurrentValue;
			popleroer.OnUpdate(DeltaTime);
		}
	}

	public void UpdateTimerString(DateTime OfferEndsAt)
	{
		TimeString = Localization.GetText(2158) + TimeUtils.GetDifferenceInTimeAsString(OfferEndsAt, Game1.timemanager.GetDateTimeNow(out var _));
	}

	public void DrawIAP_Spcial_Heading(SpriteBatch pointspritebatch, Vector2 Offset, bool HasMadePurchase)
	{
		float num = 1f;
		if (Pmult != 0f)
		{
			num *= Pmult;
		}
		fAlpha = 1f;
		TextFunctions.DrawJustifiedText(Text, scale * num, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		Offset.Y += 30f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		TextFunctions.DrawJustifiedText(TextTwo, 5f * num, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		if (TimeString != null)
		{
			Offset.Y += 30f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			TextFunctions.DrawJustifiedText(TimeString, AssetContainer.TextBoxTextSize, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		}
	}
}
