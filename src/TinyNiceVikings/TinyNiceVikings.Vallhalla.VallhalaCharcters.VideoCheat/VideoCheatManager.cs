using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters.VideoCheat;

/// <summary>
/// Desktop farewell scene: the rewarded-video revive portal was removed because
/// the desktop build has no advert SDK. Ratatoskr closes the Valhalla sequence and
/// the owl flies the player back to town.
/// </summary>
internal class VideoCheatManager
{
	private squirrelGuy Ratatoskr;

	private bool LinksAreACtive;

	private SkipToTownButton skiptotownbuttin;

	private bool Exiting;

	public VideoCheatManager(Player player)
	{
		Ratatoskr = new squirrelGuy();
		skiptotownbuttin = new SkipToTownButton(player);
		LinksAreACtive = false;
		Exiting = false;
	}

	public bool UpdateVideoCheatManager(float DeltaTime, Player player)
	{
		bool result = false;
		Ratatoskr.UpdatesquirrelGuy(DeltaTime, out LinksAreACtive, player);
		if (LinksAreACtive && !Exiting && skiptotownbuttin.UpdateSkipToTownButton(DeltaTime, player))
		{
			Exiting = true;
			result = true;
		}
		return result;
	}

	public void DrawVideoCheatManager(SpriteBatch pointspritebatch)
	{
		if (LinksAreACtive)
		{
			skiptotownbuttin.DrawSkipToTownButton(pointspritebatch);
		}
		Ratatoskr.DrawsquirrelGuy(pointspritebatch);
	}
}
