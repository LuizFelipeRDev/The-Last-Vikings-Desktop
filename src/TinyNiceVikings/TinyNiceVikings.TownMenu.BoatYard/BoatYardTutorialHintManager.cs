using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.World.FrontTreeLayer;
using TinyNiceVikings.TownMenu.World.MainLayer;

namespace TinyNiceVikings.TownMenu.BoatYard;

internal class BoatYardTutorialHintManager
{
	private ExclamaitionMark exclamaitionmark;

	public BoatYardTutorialHintManager(SHOPTYPE shop = SHOPTYPE.BoatStore)
	{
		exclamaitionmark = new ExclamaitionMark(BoatyardHouse.LocationOfBoatYard + new Vector2(-20f, -25f));
		switch (shop)
		{
		case SHOPTYPE.RecruitStore:
			exclamaitionmark.vLocation.X = RecruitmentAndWeaponHut.HutXLoc + 100f;
			exclamaitionmark.vLocation.Y -= 90f;
			break;
		case SHOPTYPE.PetStore:
			exclamaitionmark.vLocation.X = TavernHouse.TavernX;
			exclamaitionmark.vLocation.Y -= 90f;
			break;
		}
	}

	public void UpdateBoatYardTutorialHintManager(float DeltaTime)
	{
		exclamaitionmark.UpdateExclamaitionMark(DeltaTime);
	}

	public void DrawBoatYardTutorialHintManager(SpriteBatch pointspritebatch)
	{
		exclamaitionmark.DrawExclamaitionMark(pointspritebatch);
	}
}
