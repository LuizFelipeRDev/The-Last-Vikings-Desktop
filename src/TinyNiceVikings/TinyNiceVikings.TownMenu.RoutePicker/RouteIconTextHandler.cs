using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;

namespace TinyNiceVikings.TownMenu.RoutePicker;

internal class RouteIconTextHandler
{
	private string RouteName;

	private string LocationName;

	private string RouteDescription_RelicsCount;

	private Route route;

	private static GameObject MainHeadingClour;

	private static GameObject RelicTextColour;

	private static GameObject LocationColour;

	private static GameObject MercenariesColour;

	private Vector2 MainHeadingOffset;

	private Vector2 RelicsTextOffset;

	private Vector2 LocationTextOffset;

	private Mercenary_RoutIconDetail mercenary_routeiconExtras;

	private float DarknessColourMultiplier;

	private StaminaFrame staminafromforPVP;

	public RouteIconTextHandler(Route _route, Player player)
	{
		DarknessColourMultiplier = 1f;
		if (MainHeadingClour == null)
		{
			MainHeadingClour = new GameObject();
			MainHeadingClour.SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
			RelicTextColour = new GameObject();
			RelicTextColour.SetAllColours(ColourData.PaleBrownTextColourForRouteIcons.X, ColourData.PaleBrownTextColourForRouteIcons.Y, ColourData.PaleBrownTextColourForRouteIcons.Z);
			LocationColour = new GameObject();
			LocationColour.SetAllColours(ColourData.PaleGreyTextColourForRouteIcons.X, ColourData.PaleGreyTextColourForRouteIcons.Y, ColourData.PaleGreyTextColourForRouteIcons.Z);
			MercenariesColour = new GameObject();
			MercenariesColour.SetAllColours(new Vector3(0.6f, 0.8f, 0.6f));
		}
		route = _route;
		RouteName = RouteData.GetRoutNameToString(_route, player);
		MainHeadingOffset = new Vector2(-160f, -47f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		RelicsTextOffset = new Vector2(-93f, 28f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		LocationName = "";
		switch (_route)
		{
		case Route.MultiPlayer:
			RouteDescription_RelicsCount = Localization.GetText(1499);
			MainHeadingOffset = new Vector2(0f, -87f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			RelicsTextOffset = new Vector2(0f, 0f);
			player.pvp_ticketsystem.UpdateCountDown(player);
			StaminaFrame.ConstructStaminaBar(ref staminafromforPVP, 4, player.playerpvpinfo.PvpStam.GetUnvallidatedValue());
			break;
		case Route.WorldBoss:
			RouteDescription_RelicsCount = Localization.GetText(1500);
			MainHeadingOffset = new Vector2(0f, -87f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			break;
		default:
			RelicsTextOffset = new Vector2(-160f, 15f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			LocationTextOffset = new Vector2(-160f, -17f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			LocationName = RouteData.GetRoutNameToString(_route, player);
			RouteDescription_RelicsCount = RouteData.GetDescription(_route, player);
			RouteName = Localization.GetText(1501);
			if (route == Route.Mercenaries)
			{
				RouteName = Localization.GetText(1502);
			}
			else if (route == Route.DailyCI)
			{
				RouteName = Localization.GetText(1503);
			}
			else if (route == Route.Mission02)
			{
				RouteName = Localization.GetText(1504);
			}
			break;
		}
		if (route == Route.Mercenaries)
		{
			mercenary_routeiconExtras = new Mercenary_RoutIconDetail();
		}
	}

	public void SetDarkness(float TheDarkness)
	{
		DarknessColourMultiplier = TheDarkness;
	}

	public void UpdateRouteIconTextHandler(float DeltaTime, Player player, EventHolder eventholder)
	{
		if (route == Route.MultiPlayer)
		{
			player.pvp_ticketsystem.UpdateCountDown(player);
			if (player.playerpvpinfo.PvpStam.GetUnvallidatedValue() != staminafromforPVP.CurrentContentsOnCreate)
			{
				StaminaFrame.ConstructStaminaBar(ref staminafromforPVP, 4, player.playerpvpinfo.PvpStam.GetUnvallidatedValue());
			}
		}
		else if (route == Route.WorldBoss)
		{
			player.worldbossstatus.UpdateBossTimer(eventholder);
		}
		if (route == Route.Mercenaries)
		{
			mercenary_routeiconExtras.UpdateMercenary_RoutIconDetail(DeltaTime);
		}
	}

	public void DrawRouteIconTextHandler(SpriteBatch pointspritebatch, Vector2 ParentDrawPosition, Player player, out bool SwitchRectangleDueToTimerStateChange, bool IsDisabled)
	{
		float textScaleFour = AssetContainer.TextScaleFour;
		SwitchRectangleDueToTimerStateChange = false;
		if (route == Route.MultiPlayer || route == Route.WorldBoss)
		{
			TextFunctions.DrawJustifiedText(RouteName, 4f, MainHeadingOffset + ParentDrawPosition, MainHeadingClour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
			if (route == Route.MultiPlayer)
			{
				if (route == Route.MultiPlayer && (FlagSettings.BlockPVP || !player.stats.PVPIsUnlocked))
				{
					TextFunctions.DrawJustifiedText(Localization.GetText(1505), textScaleFour, new Vector2(0f, -60f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
					TextFunctions.DrawJustifiedText(Localization.GetText(1506), textScaleFour, new Vector2(0f, -30f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
				}
				else if (!player.socialData.HasPixonaID && !player.pvp_ticketsystem.IsNotReadyForBattleDueToError)
				{
					float alpha = 0.6f + FlashingAlpha.Medium.fAlpha * 0.4f;
					Color clr = new Color(ColourData.MainRed.X, ColourData.MainRed.Y, ColourData.MainRed.Z);
					TextFunctions.DrawJustifiedText(Localization.GetText(1637), textScaleFour, new Vector2(0f, -58f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, clr, alpha, AssetContainer.PixelFont, pointspritebatch);
					TextFunctions.DrawJustifiedText(Localization.GetText(1507), textScaleFour, new Vector2(0f, -28f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, clr, alpha, AssetContainer.PixelFont, pointspritebatch);
				}
				else if (player.pvp_ticketsystem.IsReadyForBattle && !IsDisabled)
				{
					if (!player.pvp_ticketsystem.PlayerHasSeenReadyForBattle)
					{
						player.pvp_ticketsystem.PlayerHasSeenReadyForBattle = true;
						SwitchRectangleDueToTimerStateChange = true;
					}
					float alpha2 = 0.5f + FlashingAlpha.Medium.fAlpha * 0.5f;
					TextFunctions.DrawJustifiedText(Localization.GetText(1508), textScaleFour, new Vector2(0f, -58f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, Color.GreenYellow, alpha2, AssetContainer.PixelFont, pointspritebatch);
					TextFunctions.DrawJustifiedText(Localization.GetText(1509), textScaleFour, new Vector2(0f, -28f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, Color.GreenYellow, alpha2, AssetContainer.PixelFont, pointspritebatch);
					staminafromforPVP.DrawStaminaFrame(pointspritebatch, ParentDrawPosition + new Vector2(0f, 85f * Sengine.ScreenRatioUpwardsMultiplier.Y), 1f);
				}
				else
				{
					TextFunctions.DrawJustifiedText(Localization.GetText(1510), textScaleFour, new Vector2(0f, -60f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
					if (!IsDisabled)
					{
						TextFunctions.DrawJustifiedText(player.pvp_ticketsystem.TimeRemainingSTring, textScaleFour, new Vector2(0f, -30f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
					}
				}
			}
			else if (FlagSettings.BlockEvents || (player.stats.PVPIsUnlocked && FlagSettings.IsShowingComingSoonOnEvents))
			{
				TextFunctions.DrawJustifiedText(Localization.GetText(1526), textScaleFour, new Vector2(0f, -58f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
			}
			else if (!IsDisabled && RouteSelectionManager.EventIconIsAvailable)
			{
				if (!player.socialData.HasPixonaID)
				{
					float alpha3 = 0.6f + FlashingAlpha.Medium.fAlpha * 0.4f;
					Color clr2 = new Color(ColourData.MainRed.X, ColourData.MainRed.Y, ColourData.MainRed.Z);
					TextFunctions.DrawJustifiedText(Localization.GetText(1512), textScaleFour, new Vector2(0f, -58f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, clr2, alpha3, AssetContainer.PixelFont, pointspritebatch);
					TextFunctions.DrawJustifiedText(Localization.GetText(251), textScaleFour, new Vector2(0f, -28f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, clr2, alpha3, AssetContainer.PixelFont, pointspritebatch);
				}
				else if (!CurrentEventStaticHolder.IsServerTime)
				{
					TextFunctions.DrawJustifiedText(Localization.GetText(1288), textScaleFour, new Vector2(0f, -58f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
					TextFunctions.DrawJustifiedText(Localization.GetText(1513), textScaleFour, new Vector2(0f, -28f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
				}
				else if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
				{
					float alpha4 = 0.5f + FlashingAlpha.Medium.fAlpha * 0.5f;
					if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
					{
						TextFunctions.DrawJustifiedText(Localization.GetText(248), textScaleFour, new Vector2(0f, -58f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, Color.GreenYellow, alpha4, AssetContainer.PixelFont, pointspritebatch);
					}
					else
					{
						TextFunctions.DrawJustifiedText(Localization.GetText(1514), textScaleFour, new Vector2(0f, -58f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, alpha4, AssetContainer.PixelFont, pointspritebatch);
					}
					TextFunctions.DrawJustifiedText(player.worldbossstatus.TimerRemainingForEvent, textScaleFour, new Vector2(0f, -30f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
				}
				else if (CurrentEventStaticHolder.HasEventInTheFuture)
				{
					TextFunctions.DrawJustifiedText(Localization.GetText(1288), textScaleFour, new Vector2(0f, -58f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
					TextFunctions.DrawJustifiedText(Localization.GetText(1515), textScaleFour, new Vector2(0f, -28f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
				}
				else if (CurrentEventStaticHolder.HasEventInThePast)
				{
					TextFunctions.DrawJustifiedText(Localization.GetText(1516), textScaleFour, new Vector2(0f, -58f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
					TextFunctions.DrawJustifiedText(Localization.GetText(1517), textScaleFour, new Vector2(0f, -28f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
				}
				else
				{
					TextFunctions.DrawJustifiedText(Localization.GetText(1518), textScaleFour, new Vector2(0f, -58f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
					TextFunctions.DrawJustifiedText(Localization.GetText(1519), textScaleFour, new Vector2(0f, -28f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
				}
			}
			else if (!RouteSelectionManager.EventIconIsAvailable)
			{
				TextFunctions.DrawJustifiedText(Localization.GetText(1517), textScaleFour, new Vector2(0f, -58f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
				TextFunctions.DrawJustifiedText(Localization.GetText(1520), textScaleFour, new Vector2(0f, -28f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
			}
			else
			{
				TextFunctions.DrawJustifiedText(Localization.GetText(1518), textScaleFour, new Vector2(0f, -58f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
				TextFunctions.DrawJustifiedText(Localization.GetText(1519), textScaleFour, new Vector2(0f, -28f * Sengine.ScreenRatioUpwardsMultiplier.Y) + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch);
			}
		}
		else
		{
			float num = 1f;
			string stringToDraw = RouteName;
			if (IsDisabled)
			{
				stringToDraw = Localization.GetText(1520);
				num = 0.5f;
			}
			TextFunctions.DrawTextWithDropShadow(stringToDraw, textScaleFour, MainHeadingOffset + ParentDrawPosition, MainHeadingClour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
			if (route == Route.Mercenaries)
			{
				if (!IsDisabled)
				{
					TextFunctions.DrawTextWithDropShadow(Localization.GetText(1521), textScaleFour, LocationTextOffset + ParentDrawPosition, MercenariesColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
					TextFunctions.DrawTextWithDropShadow(Localization.GetText(1522), textScaleFour, RelicsTextOffset + ParentDrawPosition, MercenariesColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
				}
			}
			else
			{
				if (route == Route.SinglePlayerGame)
				{
					if (DarknessColourMultiplier < 1f)
					{
						TextFunctions.DrawTextWithDropShadow(LocationName, textScaleFour, LocationTextOffset + ParentDrawPosition, Color.DarkGray * DarknessColourMultiplier, 0.5f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
					}
					else
					{
						float alpha5 = 0.5f + FlashingAlpha.Medium.fAlpha * 0.5f;
						TextFunctions.DrawTextWithDropShadow(LocationName, textScaleFour, LocationTextOffset + ParentDrawPosition, Color.GreenYellow * DarknessColourMultiplier, alpha5, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
					}
				}
				else if (route == Route.DailyCI)
				{
					if (IsDisabled)
					{
						TextFunctions.DrawTextWithDropShadow(Localization.GetText(1520), textScaleFour, LocationTextOffset + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
					}
					else if (player.checkInSystem.HasClaimedDailyToday)
					{
						TextFunctions.DrawTextWithDropShadow(LocationName, textScaleFour, LocationTextOffset + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
					}
					else if (Game1.timemanager.IsCurrentlyUsingServerTime)
					{
						float alpha6 = 0.5f + FlashingAlpha.Medium.fAlpha * 0.5f;
						TextFunctions.DrawTextWithDropShadow(LocationName, textScaleFour, LocationTextOffset + ParentDrawPosition, Color.GreenYellow * DarknessColourMultiplier, alpha6, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
					}
					else
					{
						TextFunctions.DrawTextWithDropShadow(Localization.GetText(1320), textScaleFour, LocationTextOffset + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
					}
				}
				else
				{
					TextFunctions.DrawTextWithDropShadow(LocationName, textScaleFour, LocationTextOffset + ParentDrawPosition, LocationColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
				}
				TextFunctions.DrawTextWithDropShadow(RouteDescription_RelicsCount, textScaleFour, RelicsTextOffset + ParentDrawPosition, RelicTextColour.GetColour() * DarknessColourMultiplier, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
			}
		}
		if (route == Route.Mercenaries && !IsDisabled)
		{
			mercenary_routeiconExtras.DrawMercenary_RoutIconDetail(pointspritebatch, ParentDrawPosition);
		}
	}
}
