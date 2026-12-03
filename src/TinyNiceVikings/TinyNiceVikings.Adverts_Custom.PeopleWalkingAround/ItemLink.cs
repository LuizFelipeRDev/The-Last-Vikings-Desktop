using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Adverts_Custom.AdData;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Adverts_Custom.PeopleWalkingAround;

internal class ItemLink
{
	private UITextButton HotLink;

	private UITextButton BackButton;

	private LerpHandler_Float Lerper;

	private bool Active;

	public ItemLink(AdInfo adinfo)
	{
		Active = false;
		HotLink = new UITextButton(adinfo.ButtonText);
		HotLink.vLocation = new Vector2(512f, 100f);
		BackButton = ButtonGetter.GetOKButton();
		Lerper = new LerpHandler_Float();
		Lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 2f);
	}

	public void ActivateLastPage()
	{
		Active = true;
	}

	public bool UpdateItemLink(float DeltaTime, Player player, AdInfo adinfo)
	{
		bool result = false;
		if (Active)
		{
			Lerper.UpdateLerpHandler(DeltaTime);
			if (Lerper.Value == 0f)
			{
				result = BackButton.IsClicked(player.player.touchinput, Vector2.Zero, 10f, 10f);
				if (player.inputmap.BackTapped)
				{
					player.inputmap.BackTapped = false;
					result = false;
				}
				if (HotLink.IsClicked(player.player.touchinput, Vector2.Zero, 10f, 10f))
				{
					if (adinfo.appstorelinkerShortCut != ExternalLinks.None)
					{
						AppStoreLinker.OpenAppStore(adinfo.appstorelinkerShortCut);
					}
					else
					{
						AppStoreLinker.LaunchBrowser(adinfo.WWWLINK);
					}
				}
			}
		}
		return result;
	}

	public void DrawItemLink(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			BackButton.DrawButton(pointspritebatch, new Vector2(0f - Lerper.Value, 0f));
			HotLink.DrawButton(pointspritebatch, new Vector2(0f, Lerper.Value));
		}
	}
}
