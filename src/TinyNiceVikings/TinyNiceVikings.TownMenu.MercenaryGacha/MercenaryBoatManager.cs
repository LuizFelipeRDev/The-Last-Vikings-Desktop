using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Boats;
using TinyNiceVikings.TownMenu.MercenaryGacha.WaterSplashes;

namespace TinyNiceVikings.TownMenu.MercenaryGacha;

internal class MercenaryBoatManager
{
	public Boat boat;

	private MercenaryWaterSplashes watersplashManager;

	public MercenaryBoatManager()
	{
		boat = new Boat(new PlayerBoatData(BoatType.BlackHand)
		{
			SeatsBuilt = 5,
			ThisBoatType = BoatType.BlackHand
		});
		boat.BoatPosition.X = 8000f;
		boat.BoatPosition.Y = 40f;
		watersplashManager = new MercenaryWaterSplashes(boat);
	}

	public void UpdateMercenaryBoatManager(float DeltaTime)
	{
		boat.UpdateBoat(DeltaTime);
		watersplashManager.UpdateMercenaryWaterSplashes(DeltaTime);
	}

	public void PreDrawMercenaryBoatManager(SpriteBatch pointsspritebatch)
	{
		boat.PreDrawBoat(pointsspritebatch);
	}

	public void DrawMercenaryBoatManager(SpriteBatch pointsspritebatch)
	{
		boat.DrawBoat(pointsspritebatch);
		watersplashManager.DrawMercenaryWaterSplashes(pointsspritebatch);
	}
}
