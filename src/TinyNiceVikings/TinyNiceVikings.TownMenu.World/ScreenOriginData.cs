using System;
using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.TownMenu.World;

internal class ScreenOriginData
{
	internal static float DefaultY;

	internal static MenuState GetNearestMenu(Vector3 CurrentPosition)
	{
		Vector2 currentMenuPosition = new Vector2(CurrentPosition.X, CurrentPosition.Y);
		MenuState ClosestMenuState = MenuState.None;
		float Shortest = 1E+09f;
		CheckThisState(ref ClosestMenuState, MenuState.CampFire, currentMenuPosition, ref Shortest);
		CheckThisState(ref ClosestMenuState, MenuState.BoatYard, currentMenuPosition, ref Shortest);
		CheckThisState(ref ClosestMenuState, MenuState.Options, currentMenuPosition, ref Shortest);
		CheckThisState(ref ClosestMenuState, MenuState.Pier, currentMenuPosition, ref Shortest);
		CheckThisState(ref ClosestMenuState, MenuState.TownHub, currentMenuPosition, ref Shortest);
		return ClosestMenuState;
	}

	private static void CheckThisState(ref MenuState ClosestMenuState, MenuState menustatetoCheck, Vector2 CurrentMenuPosition, ref float Shortest)
	{
		Vector2 screenOriginForThisScreenType = GetScreenOriginForThisScreenType(menustatetoCheck);
		float num = Math.Abs((CurrentMenuPosition - screenOriginForThisScreenType).Length());
		if (num < Shortest)
		{
			Shortest = Math.Abs(CurrentMenuPosition.Length() - screenOriginForThisScreenType.Length());
			ClosestMenuState = menustatetoCheck;
		}
	}

	internal static Vector2 GetScreenOriginForThisScreenType(MenuState targetscreen)
	{
		DefaultY = (0f - Sengine.ReferenceScreenRes.Y) * 0.5f + SceneData.FloorHeight * SceneData.PixelScale;
		Vector2 result = Vector2.Zero;
		switch (targetscreen)
		{
		case MenuState.CampFire:
			result = new Vector2(0f, DefaultY);
			break;
		case MenuState.BoatYard:
			result = new Vector2(2200f, DefaultY);
			break;
		case MenuState.Options:
			result = new Vector2(-3048f, DefaultY);
			break;
		case MenuState.Pier:
			result = new Vector2(4000f, DefaultY);
			break;
		case MenuState.PierAfterReturnFromBattle_UsedForSettingHeroLocationOnly:
			result = new Vector2(4000f, DefaultY);
			break;
		case MenuState.TownHub:
			result = new Vector2(-1450f, DefaultY);
			break;
		case MenuState.Title:
		{
			result = new Vector2(0f, 0f - (Sengine.ReferenceScreenRes.Y + 400f) * Sengine.ScreenRatioUpwardsMultiplier.Y);
			Vector2 vector = new Vector2(0f, 0f - (Sengine.ReferenceScreenRes.Y + 400f));
			result = vector;
			break;
		}
		case MenuState.Vault:
			result = new Vector2(-5320f, DefaultY);
			break;
		case MenuState.Valhalla:
			result = new Vector2(0f, DefaultY);
			break;
		}
		return result;
	}
}
