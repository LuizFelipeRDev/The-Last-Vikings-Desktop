using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.SmashFriendRelic.SmashWorld;

namespace TinyNiceVikings.SmashFriendRelic.SmashedOtherPlayer;

internal class SmashOtherPlayersmanager
{
	private int NumberOfPlayersToSHow;

	private SmashworldManager smashworldmanager;

	private GameObject Hero;

	private bool Exiting;

	private float exitstimer;

	private Texture2D texturetodrawherowith;

	public SmashOtherPlayersmanager(Player player)
	{
		NumberOfPlayersToSHow = player.livestats.LeaderboardFriendsJustBeaten.Count;
		smashworldmanager = new SmashworldManager(ShowButtons: true, player, _IsGameOverFromSingingShip: false);
		Hero = new GameObject();
		Hero.vLocation = new Vector2(512f, 400f);
		Hero.DrawRect = HeroData.GetHeroPortraitRectangle((HEROTYPE)player.herostatusinfo.PrimarySelectedHeroID, ref texturetodrawherowith);
		Hero.SetDrawOriginToCentre();
		Hero.DrawOrigin.Y = Hero.DrawRect.Height;
		Hero.scale = 3f;
		exitstimer = 0f;
	}

	public bool UpdateSmashOtherPlayersmanager(Player player, float DeltaTime)
	{
		bool result = false;
		if (smashworldmanager.UpdateSmashworldManager(DeltaTime, player, Exiting) && !Exiting)
		{
			Exiting = true;
		}
		if (Exiting)
		{
			exitstimer += DeltaTime;
			if (exitstimer > 0.25f)
			{
				result = true;
			}
		}
		return result;
	}

	public void DrawSmashOtherPlayersmanager(SpriteBatch pointspritebatch)
	{
		Hero.vLocation.Y = 600f;
		Hero.Draw(pointspritebatch, texturetodrawherowith);
		smashworldmanager.DrawSmashworldManager(pointspritebatch);
	}
}
