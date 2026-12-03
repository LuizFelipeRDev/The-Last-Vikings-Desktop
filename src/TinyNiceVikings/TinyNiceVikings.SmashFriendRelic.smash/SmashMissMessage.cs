using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.SmashFriendRelic.SmashWorld;

namespace TinyNiceVikings.SmashFriendRelic.smash;

internal class SmashMissMessage
{
	private SimpleOdin simpleodin;

	private float Timer;

	private GameObject TextItiem;

	public SmashMissMessage()
	{
		TextItiem = new GameObject();
		TextItiem.vLocation = new Vector2(512f, 100f);
		TextItiem.scale = 7f;
		TextItiem.SetAllColours(ColourData.MainRed);
		simpleodin = new SimpleOdin();
		simpleodin.Odincharacter.vLocation = new Vector2(0f, -950f);
		simpleodin.Odincharacter.TargetLocation = simpleodin.Odincharacter.vLocation;
	}

	public void StartExit()
	{
		simpleodin.NoLongerSpeakMightOdin_ICOMMANDYOUTOSTOP();
	}

	public void UpdateSmashMissMessage(float DeltaTime, Player player)
	{
		TextItiem.AlphaCycle(0.3f, 1f, 0.6f);
		TextItiem.UpdateColours(DeltaTime);
		if (Timer < 0.8f)
		{
			Timer += DeltaTime;
			if (Timer >= 0.8f)
			{
				simpleodin.SpeakOdin(OdinDestructionTextGetter.GetOdinFailedToSmashRelicText(player));
			}
		}
		simpleodin.UpdateSimpleOdin(DeltaTime);
	}

	public void DrawSmashMissMessage(SpriteBatch pointspritebatch, float lerperval)
	{
		TextFunctions.DrawJustifiedText("NEW HIGHSCORE LOST!", TextItiem.scale, TextItiem.vLocation + new Vector2(0f, lerperval), TextItiem.GetColour(), TextItiem.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		simpleodin.DrawSimpleOdin(pointspritebatch);
	}
}
