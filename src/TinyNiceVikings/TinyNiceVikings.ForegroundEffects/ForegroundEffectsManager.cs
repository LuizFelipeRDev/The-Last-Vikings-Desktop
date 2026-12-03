using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.ExplodingFrontParticles;

namespace TinyNiceVikings.ForegroundEffects;

internal class ForegroundEffectsManager
{
	public void Update(float DeltaTime)
	{
		ExplodingCoinsManager.GetInstance().Update(DeltaTime);
	}

	public void Draw(SpriteBatch pointspritebatch)
	{
		ExplodingCoinsManager.GetInstance().Draw(pointspritebatch);
	}
}
