using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using Spring.Comms;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.PVPRaid.OpponentPicker;

internal class PanelButton : GameObject
{
	private string TextToDraw;

	private string SecondText;

	private bool UseSecondText;

	private GameObject textobject;

	private static Vector2 TopLineOffsetIfUsingSecond;

	public bool BlockText;

	public PanelButton(bool IsRandomOpponent, bool IsNemesisButton, int MaxNemesisButtons, int ThisButtonIndex, Player player)
	{
		TopLineOffsetIfUsingSecond = new Vector2(0f, -20f);
		textobject = new GameObject();
		textobject.scale = AssetContainer.TextScaleFour;
		textobject.SetAllColours(ColourData.GoldTextColour);
		vLocation = new Vector2(300f, 220f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier);
		scale = 3f;
		if (IsRandomOpponent)
		{
			TextToDraw = Localization.GetText(1416);
			DrawRect = new Rectangle(0, 260, 95, 76);
			vLocation.X = 512f + ((float)DrawRect.Width * 0.5f + 1f) * scale;
		}
		else
		{
			TextToDraw = Localization.GetText(1417);
			DrawRect = new Rectangle(97, 260, 95, 76);
			vLocation.X = 512f - ((float)DrawRect.Width * 0.5f + 1f) * scale;
		}
		if (IsNemesisButton)
		{
			ResetNemesisButton(player, ThisButtonIndex);
			DrawRect = new Rectangle(0, 337, 192, 37);
			vLocation.Y += (76f * scale + 1f) * 0.5f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
			float num = (float)((ThisButtonIndex + 1) * DrawRect.Height) * scale + (float)(ThisButtonIndex + 1) * scale;
			num -= (float)DrawRect.Height * scale * 0.5f;
			vLocation.Y += num * Sengine.ScreenRatioUpwardsMultiplier.Y;
			vLocation.X = 512f;
		}
		SetDrawOriginToCentre();
		textobject.vLocation = vLocation;
		if (!IsNemesisButton)
		{
			textobject.vLocation.Y -= 50f;
		}
		SetDrawOriginToCentre();
	}

	public void ResetNemesisButton(Player player, int ThisButtonIndex)
	{
		TextToDraw = Localization.GetText(1418);
		UseSecondText = false;
		if (ThisButtonIndex != 0 || !player.playerpvpinfo.HasSelectedANemesis)
		{
			return;
		}
		bool flag = true;
		for (int i = 0; i < player.friendslist.friends.Count; i++)
		{
			if (player.friendslist.friends[i].GetThisUID(SocialType.Vikings_UID, out var HasThisID) == player.playerpvpinfo.SelectedNemesisUID && HasThisID)
			{
				TextToDraw = Localization.GetText(1419) + (ThisButtonIndex + 1) + ":";
				UseSecondText = true;
				flag = true;
				player.playerpvpinfo.SelectedNemesisDisplayName = player.friendslist.friends[i].CurrentDisplayName;
				SecondText = player.friendslist.friends[i].CurrentDisplayName;
			}
		}
		if (!flag)
		{
			player.playerpvpinfo.DeselectNemesis(IsPrimaryNemesis: true, -1, player);
		}
	}

	public bool UpdatePanelButton(Player player, Vector2 Offset)
	{
		bool result = false;
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			result = MathStuff.CheckPointCollision(CollisionFromCentre: true, Offset + vLocation, scale, DrawRect.Width, (float)DrawRect.Height * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier, player.player.touchinput.MultiTouchTapArray[0]);
		}
		return result;
	}

	public void DrawPanelButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheetThree, Offset, new Vector2(scale, scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier));
		if (UseSecondText)
		{
			Offset += TopLineOffsetIfUsingSecond;
		}
		if (!BlockText)
		{
			TextFunctions.DrawJustifiedText(TextToDraw, textobject.scale * Sengine.UltraWideSreenDownardsMultiplier, textobject.vLocation + Offset, textobject.GetColour(), textobject.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		}
		if (UseSecondText)
		{
			TextFunctions.DrawJustifiedText(SecondText, textobject.scale * Sengine.UltraWideSreenDownardsMultiplier, textobject.vLocation + Offset + new Vector2(0f, 40f), textobject.GetColour(), textobject.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		}
	}
}
