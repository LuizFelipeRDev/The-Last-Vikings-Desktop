using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.MessageDisplay;

namespace TinyNiceVikings.Game.SocialGameStatus.AddFriends.AddFriendsMessage;

internal class VikingFriendIDRequestMessageHandler
{
	private LerpHandler_Float lerper;

	private GFXContainer gfxcontainer;

	private float Timer;

	public VikingFriendIDRequestMessageHandler(string TextToeDisplay, string Heading)
	{
		gfxcontainer = new GFXContainer(Heading, new List<string> { TextToeDisplay }, MessageAvater.Squirrel);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -768f, 0f, 3f);
	}

	public bool UpdateUpdateMessageHandler(float DeltaTime, Player player)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		bool IsSHowingSecondaryStateNow = false;
		return gfxcontainer.UpdateGFXContainer(DeltaTime, player, new Vector2(0f, lerper.Value), null, WillSHowSecondaryState: false, ref IsSHowingSecondaryStateNow);
	}

	public void DrawUpdateMessageHandler(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		gfxcontainer.DrawGFXContainer(pointspritebatch, new Vector2(0f, lerper.Value) + Offset, isShowingLootRevealNow: false, null);
	}
}
