using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using SEngine.Debug;
using SEngine.Input;
using SEngine.Localization;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network.Messages.MessageTypes;

namespace TinyNiceVikings;

internal class DebugFunctions
{
	internal static bool SpeedUpActive;

	internal static bool pauseActive;

	internal static bool DebugAutoFastScrollForLookingAtArt;

	internal static void UpdateDebugFunctions(InputMap inputmap, Player player, GraphicsDeviceManager graphics, ContentManager contentmanager)
	{
		if (inputmap.DebugToggleTrackerHasBeenClaimed)
		{
			player.checkInSystem.TreasureTrackerHasBeenClaimedToday = !player.checkInSystem.TreasureTrackerHasBeenClaimedToday;
		}
		if (inputmap.DebugPauseTapped)
		{
			pauseActive = !pauseActive;
		}
		if (inputmap.DebugRotate)
		{
			Debug_RotateDevice.DoDebugRotate(graphics, UseLowResScreen: true);
		}
		if (inputmap.DebugSpeedUpTapped)
		{
			SpeedUpActive = !SpeedUpActive;
		}
		if (inputmap.AutoScrollWorld)
		{
		}
		if (PC_KeyState.L_PressedThisFrame)
		{
			if (player.playersetlanguage == Language.English)
			{
				player.SetLanguage(Language.Japanese);
			}
			else
			{
				player.SetLanguage(Language.English);
			}
		}
		if (!inputmap.AddInventoryTapped)
		{
		}
	}

	internal static void AddDeveloperPopUp(Player player)
	{
		bool flag = false;
		List<string> list = new List<string>();
		if (!flag)
		{
			list.Add(Localization.GetText(2729));
			list.Add(Localization.GetText(2730));
		}
		MessageBase_GeneralAnnouncement messageToAdd = new MessageBase_GeneralAnnouncement(list, Localization.GetText(2731));
		PendingMessages.AddNewmessage(messageToAdd, player);
	}
}
