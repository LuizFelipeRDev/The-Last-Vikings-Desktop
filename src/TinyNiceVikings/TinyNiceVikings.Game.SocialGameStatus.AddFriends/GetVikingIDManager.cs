using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SpringSocial.Facebook;
using TinyNiceVikings.Game.SocialGameStatus.AddFriends.WaitingForVikingsIDDisplay;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Friends;

namespace TinyNiceVikings.Game.SocialGameStatus.AddFriends;

internal class GetVikingIDManager
{
	private GetPixonaAndVikingIDRequestManager requestmanager;

	private WaitingForVikingsIDDisplaymanager displaymanager;

	private GameObject screenblack;

	private bool UseBlackout;

	public bool ForceExit;

	public GetVikingIDManager(Player player, List<FacebookUser> facebookIDentifiers, out bool DidStartRequest, out bool NoNewFriendsToAdd, out int friendsthatweredeleted, bool _UseBlackout = false)
	{
		ForceExit = false;
		screenblack = new GameObject();
		screenblack.SetAlpha(AlphaTargetOnly: true, 0.2f, 0f, 0.8f);
		screenblack.SetAllColours(Vector3.Zero);
		screenblack.DrawRect = Game1.WHitePixelRect;
		requestmanager = new GetPixonaAndVikingIDRequestManager(player, facebookIDentifiers, out DidStartRequest, out NoNewFriendsToAdd, out friendsthatweredeleted);
		if (DidStartRequest)
		{
			displaymanager = new WaitingForVikingsIDDisplaymanager();
		}
		else
		{
			ForceExit = true;
		}
		UseBlackout = _UseBlackout;
	}

	public bool UpdateGetVikingIDManager(float DeltaTime, Player player)
	{
		bool result = false;
		screenblack.UpdateColours(DeltaTime);
		displaymanager.UpdateWaitingForVikingsIDDisplaymanager(DeltaTime, player);
		if (requestmanager.HasGotResponse)
		{
			if (requestmanager.response.errortype == ServerRequestErrorType.NoError_EverythingIsGreat)
			{
				player.friendslist.AssignFreindsVikingUIDs(requestmanager.response, player);
				result = true;
			}
			else
			{
				result = true;
			}
		}
		player.SaveThisPlayer();
		return result;
	}

	public void DrawGetVikingIDManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (UseBlackout)
		{
			screenblack.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, Sengine.ReferenceScreenRes);
		}
		displaymanager.DrawWaitingForVikingsIDDisplaymanager(pointspritebatch, Offset);
	}
}
