using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.RewardsScreen.Panel;

internal class WaveTokens
{
	private WaveToken wavetoken;

	private string TokenCount;

	private GameObject textGameObject;

	public WaveTokens(Player player, int EventID, int Tkn)
	{
		wavetoken = new WaveToken();
		wavetoken.vLocation.X -= 180f;
		wavetoken.vLocation.Y -= 5f;
		TokenCount = Localization.GetText(236) + player.worldbossstatus.GetTokens(EventID) + "/" + Tkn;
		textGameObject = new GameObject();
		textGameObject.vLocation = new Vector2(-20f, 0f);
		textGameObject.scale = AssetContainer.TextScaleFour;
		textGameObject.SetAllColours(ColourData.GoldTextColour);
	}

	public void UpdateWaveTokens()
	{
	}

	public void DrawWaveTokens(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		wavetoken.DrawWaveToken(pointspritebatch, Offset);
		TextFunctions.DrawJustifiedText(TokenCount, textGameObject.scale, textGameObject.vLocation + Offset, textGameObject.GetColour(), textGameObject.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}
