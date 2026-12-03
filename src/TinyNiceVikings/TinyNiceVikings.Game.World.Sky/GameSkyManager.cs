using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Game.World.Sky.SkyGradient;

namespace TinyNiceVikings.Game.World.Sky;

internal class GameSkyManager
{
	private SkyGradientManager skygradient;

	public GameSkyManager()
	{
		skygradient = new SkyGradientManager(WorldLayoutData.CurrentlyActtive_Skytype);
	}

	public void UpdateGameSkyManager(float DeltaTime)
	{
		skygradient.UpdateSkyGradientManager(DeltaTime);
	}

	public void DrawGameSkyManager(SpriteBatch pointspritebatch)
	{
		skygradient.DrawSkyGradientManager(pointspritebatch);
	}
}
