using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.Dailies.Calendar;

internal class CalendarIcon : GameObject
{
	private bool UsingPC;

	private static HackSilver hacksilver;

	private static bool Updated;

	public CalendarIcon(LootType loottype, GACHATYPE type)
	{
		if (hacksilver == null)
		{
			hacksilver = new HackSilver(3f);
		}
		UsingPC = false;
		if (type == GACHATYPE.PremiumCurrency)
		{
			UsingPC = true;
		}
		else
		{
			DrawRect = LootTypes.GetLootTypeToRectangle(loottype);
		}
		scale = 3f;
		SetDrawOriginToCentre();
	}

	public void UpdateIcons(float DeltaTime)
	{
		if (!Updated)
		{
			Updated = true;
			hacksilver.UpdateHackSilver(DeltaTime);
		}
	}

	public void DrawCalendarIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (UsingPC)
		{
			Updated = false;
			hacksilver.DrawHackSilver(pointspritebatch, Offset);
		}
		else
		{
			Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		}
	}
}
