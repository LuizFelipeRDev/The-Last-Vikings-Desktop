using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Audio;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.Gashapon.Spinner;

namespace TinyNiceVikings.Gashapon;

internal class GachaSpinnerManager
{
	public ObjectSetter objectsetting;

	private RevealParticles revealparticles;

	public GachaSpinnerManager(GashaponCategories gachcategory, GachaGen gachagen)
	{
		objectsetting = new ObjectSetter(gachcategory, gachagen);
		revealparticles = new RevealParticles();
	}

	public void UpdateGachaSpinnerManager(bool ActivateNow, float DeltaTime, Vector2 MiniFranePosition)
	{
		objectsetting.UpdateObjectSetter(DeltaTime, ActivateNow);
		if (ActivateNow)
		{
			SoundEffectsManager.PlaySpecificSound(SoundEffectType.Coin02);
			revealparticles.StartExplosion(MiniFranePosition);
		}
		revealparticles.Updateexplodingthings(DeltaTime);
	}

	public void DrawGachaSpinnerManager(SpriteBatch pointspritebatch, Vector2 MiniFranePosition)
	{
		objectsetting.DrawObjectSetter(pointspritebatch, MiniFranePosition);
	}

	public void PostDraw(SpriteBatch pointspritebatch)
	{
		revealparticles.DrawExplodingThings(pointspritebatch);
	}
}
