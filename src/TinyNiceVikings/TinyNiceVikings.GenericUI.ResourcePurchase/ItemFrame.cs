using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.GenericUI.ResourcePurchase;

internal class ItemFrame
{
	public ItemFrameBG itemframeBG;

	private CentralIcon centralIcon;

	public Vector2 vLocation;

	private ItemHeading heading;

	private CurrentCounter currentcounter;

	private ResourceUIBar uibar;

	private LootType loottype;

	public bool CanAfford;

	public ItemFrame(LootType _loottype, int Cost, int CurrentHeldResource)
	{
		if (CurrentHeldResource >= Cost)
		{
			CanAfford = true;
		}
		else
		{
			CanAfford = false;
		}
		loottype = _loottype;
		float scale = 3f;
		itemframeBG = new ItemFrameBG(scale, loottype);
		centralIcon = new CentralIcon(loottype, scale);
		heading = new ItemHeading(loottype, scale, Cost, CurrentHeldResource);
		currentcounter = new CurrentCounter(loottype, Cost, CurrentHeldResource, scale);
		uibar = new ResourceUIBar(Cost, CurrentHeldResource, scale);
	}

	public void SetUpAffordability(bool CanAfford)
	{
		if (loottype == LootType.None)
		{
			heading.SetUpAffordability(CanAfford);
			itemframeBG.SetUpAffordability(CanAfford);
		}
	}

	public bool UpdateItemFrame(Player player, Vector2 Offset, float DeltaTime)
	{
		bool result = false;
		heading.UpdateItemHeading(DeltaTime);
		if (loottype == LootType.None && player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			result = MathStuff.CheckPointCollision(CollisionFromCentre: true, Offset + vLocation, itemframeBG.scale, itemframeBG.DrawRect.Width, itemframeBG.DrawRect.Height, player.player.touchinput.MultiTouchTapArray[0]);
		}
		return result;
	}

	public void DrawItemFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset += vLocation;
		itemframeBG.DrawItemFrameBG(pointspritebatch, Offset, CanAfford);
		centralIcon.DrawContralIcon(pointspritebatch, Offset);
		heading.DrawItemHeading(pointspritebatch, Offset);
		if (loottype != LootType.None)
		{
			currentcounter.DrawCurrentCounter(pointspritebatch, Offset);
			uibar.DrawResourceUIBar(pointspritebatch, Offset);
		}
	}
}
