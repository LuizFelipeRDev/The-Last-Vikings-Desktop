using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.Keyboard;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.FriendCode;

internal class CodeEntry
{
	public KeyLayoutHolder keylayoutholder;

	private GameObject TextInfo;

	private string Text;

	public CodeEntry()
	{
		keylayoutholder = new KeyLayoutHolder(12);
		TextInfo = new GameObject();
		TextInfo.vLocation = new Vector2(512f, 300f);
		TextInfo.scale = AssetContainer.TextScaleFour;
		TextInfo.SetAllColours(ColourData.GoldTextColour);
		Text = Localization.GetText(1668);
	}

	public bool UpdateCodeEntry(Player player, Vector2 LateralOffset, float DeltaTime)
	{
		return keylayoutholder.UpdateKeyLayoutHolder(player, LateralOffset, DeltaTime);
	}

	public void DrawCodeEntry(Vector2 LateralOffset, SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawJustifiedText(Text, TextInfo.scale, TextInfo.vLocation + LateralOffset, TextInfo.GetColour(), TextInfo.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		keylayoutholder.DrawKeyLayoutHolder(pointspritebatch, LateralOffset);
	}
}
