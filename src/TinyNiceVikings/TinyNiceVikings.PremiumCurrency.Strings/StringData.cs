using TinyNiceVikings.PremiumCurrency.Layout;

namespace TinyNiceVikings.PremiumCurrency.Strings;

internal class StringData
{
	public static string USE_XX_HACKSILVER = CommonData.FrameTextOrangeColorTag + "USE [VALUE] [ICON] TO HIRE THE BLACK HAND";

	public static string[] MERCENARIES_FRAME_MSG = new string[3] { "HIRE THE BLACK HAND TO BRING YOU AWESOME", "LOOT INSTANTLY! IF YOU DON'T KNOW WHO TO", "SEND, YOU CAN TRUST THE BLACK HAND!" };

	public static string TO_HIRE_THE_BLACK_HAND = "TO HIRE THE BLACK HAND?";

	public static string TO_REPAIR_YOUR_WEAPON = "TO REPAIR YOUR WEAPON?";

	public static string[] CANNOT_AFFORD_BOAT_SEATS_NO_GOLD = new string[1] { "You do not have enough gold." };

	public static string[] CANNOT_AFFORD_BOAT_SEATS_NO_RESOURCES = new string[1] { "You do not have enough resources" };

	public static string[] CANNOT_AFFORD_BOAT_SEATS_NO_GOLD_AND_RESOURCES = new string[1] { "You do not have enough gold and resources" };

	public static string[] NEED_MORE_GOLD_DESCRIPTION = new string[2] { "Play pvp, single player raids, or exchange", "hacksilver for more gold" };

	public static string[] NEED_MORE_RESOURCES_DESCRIPTION = new string[3] { "Play pvp, single player raids, or try your", "luck at the black hand for chance to get", "more resources" };

	public static string[] NEED_MORE_HACKSILVER_TOEXCHANGE_FOR_GOLD = new string[4]
	{
		CommonData.FrameTextRedColorTag + "you do not have enough hacksilver",
		CommonData.FrameTextRedColorTag + "to exchange for gold.",
		" ",
		CommonData.FrameTextOrangeColorTag + "buy more hacksilver?"
	};

	public static string[] NEED_MORE_HACKSILVER_HIRE_BLACKHAND = new string[4]
	{
		CommonData.FrameTextRedColorTag + "you do not have enough hacksilver",
		CommonData.FrameTextRedColorTag + "to hire the black hand.",
		" ",
		CommonData.FrameTextOrangeColorTag + "buy more hacksilver?"
	};

	public static string[] NEED_MORE_HACKSILVER_TO_REPAIR_WEAPON = new string[4]
	{
		CommonData.FrameTextRedColorTag + "you do not have enough hacksilver",
		CommonData.FrameTextRedColorTag + "to repair your weapon.",
		" ",
		CommonData.FrameTextOrangeColorTag + "buy more hacksilver?"
	};

	public static string[] NEED_MORE_GOLD_TO_LEVELUP_HERO = new string[2]
	{
		CommonData.FrameTextRedColorTag + "you do not have enough gold",
		CommonData.FrameTextRedColorTag + "to level up."
	};

	public static string[] CANNOT_EQUIP_SAME_WEAPON = new string[4]
	{
		CommonData.FrameTextOrangeColorTag + "weapon is already equipped!",
		" ",
		CommonData.FrameTextColorTag + "you cannot equip 2 weapons of the",
		"same type"
	};

	public static string[] NEW_BOAT_NOT_UNLOCKED = new string[3]
	{
		CommonData.FrameTextOrangeColorTag + "this boat is locked!",
		" ",
		CommonData.FrameTextColorTag + "try again later."
	};

	public static string[] BOAT_SEATS_MAX = new string[4]
	{
		CommonData.FrameTextOrangeColorTag + "Boat Is at Maximum size",
		" ",
		CommonData.FrameTextColorTag + "Buy a new boat to further",
		"expand your army"
	};

	public static string[] EQUIPMENT_REPAIR = new string[2] { "would you like to", "repair this weapon?" };

	public static string[] EQUIPMENT_FULL_DURABIITY = new string[2] { "this weapon's durability", "is full" };

	public static string[] EQUIPMENT_REPAIR_BROKEN = new string[3]
	{
		CommonData.FrameTextColorTag + "this weapon is broken!",
		CommonData.FrameTextOrangeColorTag + "would you like to",
		"repair this weapon?"
	};

	public static string[] EQUIPMENT_DISCARD_BROKEN = new string[5]
	{
		CommonData.FrameTextRedColorTag + "Warning! " + CommonData.FrameTextColorTag + "if you unequip",
		CommonData.FrameTextColorTag + "a broken weapon, it ",
		CommonData.FrameTextColorTag + "will be lost forever.",
		CommonData.FrameTextOrangeColorTag + "Are you sure you want",
		CommonData.FrameTextOrangeColorTag + "to destroy this weapon?"
	};

	public static string[] EQUIPMENT_SELL = new string[2] { "would you like to sell", "this weapon?" };
}
