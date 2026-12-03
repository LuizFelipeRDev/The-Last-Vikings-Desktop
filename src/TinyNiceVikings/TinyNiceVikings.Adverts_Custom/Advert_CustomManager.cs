using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Adverts_Custom.AdData;
using TinyNiceVikings.Adverts_Custom.AdWorld;
using TinyNiceVikings.Adverts_Custom.PeopleWalkingAround;
using TinyNiceVikings.Audio;

namespace TinyNiceVikings.Adverts_Custom;

internal class Advert_CustomManager
{
	public AdInfo adinfo;

	private AdWorldManager world;

	private ItemLink buttons;

	private peopleManager peoplemanager;

	internal static float FloorHeightForAdvertWorld;

	internal static float AdverScale = 4f;

	private bool Exiting;

	private InformationOverlay infooverlay;

	private AdvertBanner banner;

	public Advert_CustomManager(ContentManager Content)
	{
		banner = new AdvertBanner();
		int num = Game1.Rnd.Next(0, 5);
		SongTitle songToPlay = SongTitle.BeachBattle;
		switch (num)
		{
		case 1:
			songToPlay = SongTitle.IntroStory;
			break;
		case 2:
			songToPlay = SongTitle.Forge;
			break;
		case 3:
			songToPlay = SongTitle.Ascend;
			break;
		case 4:
			songToPlay = SongTitle.Boss;
			break;
		}
		MusicManager.playsong(songToPlay, ref Game1.MusicMngr, restart: true);
		FloorHeightForAdvertWorld = Sengine.ReferenceScreenRes.Y - 180f;
		if (AssetContainer.AdvertSheet == null)
		{
			AssetContainer.AdvertSheet = Content.Load<Texture2D>("AdvertSheet");
		}
		adinfo = AdvertData.GetAdInfo();
		buttons = new ItemLink(adinfo);
		world = new AdWorldManager(adinfo);
		peoplemanager = new peopleManager(adinfo);
		Exiting = false;
		infooverlay = new InformationOverlay();
		Game1.screenfade.BeginFade(FadeToBlack: false);
	}

	public void UpdateAdvert_CustomManager(float DeltaTime, Player player)
	{
		banner.UpdateAdvertBanner(DeltaTime);
		infooverlay.UpdateInformationOverlay(Exiting, player, DeltaTime);
		if (!infooverlay.Active)
		{
			bool flag = buttons.UpdateItemLink(DeltaTime, player, adinfo);
			if (peoplemanager.UpdatepeopleManager(DeltaTime, player, adinfo))
			{
				buttons.ActivateLastPage();
			}
			if (flag && !Exiting)
			{
				Exiting = true;
				Game1.screenfade.BeginFade(FadeToBlack: true);
				Game1.nextgamestate = GameState.Advertising;
				MusicManager.playsong(SongTitle.RandomMenu, ref Game1.MusicMngr, restart: true);
			}
		}
	}

	public void DrawAdvert_CustomManager(SpriteBatch pointspritebatch)
	{
		world.DrawAdWorldManager(pointspritebatch);
		peoplemanager.DrawpeopleManager(pointspritebatch);
		banner.DrawAdvertBanner(pointspritebatch);
		buttons.DrawItemLink(pointspritebatch);
		infooverlay.DrawInformationOverlay(pointspritebatch);
	}
}
