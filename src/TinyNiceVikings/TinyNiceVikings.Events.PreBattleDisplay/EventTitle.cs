using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.PreBattleDisplay;

internal class EventTitle : GameObject
{
	private GameObject Frame;

	private LerpHandler_Float lerper;

	private string eventTitle;

	public EventTitle(string EventName, bool LerpDownFromTop)
	{
		eventTitle = EventName;
		vLocation = new Vector2(512f, 100f);
		scale = 6f;
		SetAllColours(ColourData.GoldTextColour);
		Frame = new GameObject();
		Frame.DrawRect = new Rectangle(292, 24, 1, 18);
		Frame.SetDrawOriginToCentre();
		Frame.DrawOrigin.X = 0f;
		lerper = new LerpHandler_Float();
		if (LerpDownFromTop)
		{
			lerper.SetLerp(SetStartingSize: true, -700f, 0f, 3f);
		}
	}

	public void Exit(bool LerpOn = false)
	{
		if (!LerpOn)
		{
			lerper.SetLerp(SetStartingSize: true, 0f, -700f, 3f);
		}
		else
		{
			lerper.SetLerp(SetStartingSize: true, -700f, 0f, 3f);
		}
	}

	public void UpdateEventTitle(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
	}

	public void DrawEventTitle(SpriteBatch pointspritebatch)
	{
		Frame.Draw(pointspritebatch, AssetContainer.UISheet, new Vector2(0f, lerper.Value + vLocation.Y - 5f), new Vector2(1024f, 4f));
		TextFunctions.DrawJustifiedText(eventTitle, scale, vLocation + new Vector2(0f, lerper.Value), GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true);
	}
}
