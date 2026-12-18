using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.Pets.InGame.PetDataStuff;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent.TravelCalculator;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.MerchantShop;

internal class ShopIcon : GameObject
{
	private CountDown countdown;

	private NoInternet nointernet;

	private GameObject middlepiece;

	private AnimatedGameObject ExMiddlePiece;

	private Texture2D midtex;

	private Texture2D exMidTex;

	private GameObject Tick;

	public ShopIconType shopicontype;

	private bool Blocked;

	internal bool IsBlocked => Blocked;

	private string ProgressText;

	public ShopIcon(ShopIconType icontype, Player player, FreeStuff freeestuff)
	{
		Blocked = false;
		shopicontype = icontype;
		scale = 3f * Sengine.ScreenRationReductionMultiplier.Y;
		DrawRect = new Rectangle(415, 180, 49, 67);
		middlepiece = new GameObject();
		middlepiece.scale = scale;
		SetDrawOriginToCentre();
		midtex = AssetContainer.UISheet;
		Tick = new GameObject();
		Tick.DrawRect = new Rectangle(100, 150, 27, 20);
		Tick.SetDrawOriginToCentre();
		Tick.scale = scale;
		Tick.bActive = false;
		float num = 0.5f;
		switch (icontype)
		{
		case ShopIconType.FreeThing:
			middlepiece.DrawRect = new Rectangle(697, 563, 59, 59);
			midtex = AssetContainer.UISheetThree;
			middlepiece.scale /= 2f;
			if (freeestuff.IsFreeStuffAvailable)
			{
				Blocked = false;
				break;
			}
			Blocked = true;
			countdown = new CountDown();
			middlepiece.SetAllColours(num, num, num);
			break;
		case ShopIconType.FTBP01:
			// Desktop: repeatable supply pack, unlocks every 10 battles from 20.
			middlepiece.DrawRect = new Rectangle(518, 100, 36, 34);
			if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime)
			{
				Blocked = true;
				middlepiece.SetAllColours(num, num, num);
			}
			else if (!TravellingSalesmanScheduler.IsPetPackClaimed(player))
			{
				Blocked = true;
				middlepiece.SetAllColours(num, num, num);
				ProgressText = "PET PACK FIRST";
			}
			else
			{
				int nextRequirement = TravellingSalesmanScheduler.GetNextSupplyPackLevelRequirement(player);
				if (player.stats.LandBattlesWon < nextRequirement)
				{
					Blocked = true;
					middlepiece.SetAllColours(num, num, num);
					ProgressText = player.stats.LandBattlesWon + "/" + nextRequirement + " BATTLES";
				}
			}
			break;
		case ShopIconType.FTBP02:
		{
			// Desktop: first pack, the Wolf pet reward for 10 land battles.
			ExMiddlePiece = new AnimatedGameObject();
			int Farmes = 0;
			Weapon weapon = Weapon.None;
			float FrameRate = 0f;
			ExMiddlePiece.DrawRect = PetData.GetPetAnimation(PETTYPE.Wolf, ref Farmes, ref FrameRate, ref exMidTex, ref weapon);
			ExMiddlePiece.SetUpAnimation(ExMiddlePiece.DrawRect, Farmes, StartOnRandomFrame: true, FrameRate, FrameRate, Game1.Rnd);
			ExMiddlePiece.SetDrawOriginToCentre();
			middlepiece.DrawRect = new Rectangle(863, 511, 33, 25);
			if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime)
			{
				Blocked = true;
				ExMiddlePiece.SetAllColours(num, num, num);
				middlepiece.SetAllColours(num, num, num);
			}
			else if (TravellingSalesmanScheduler.IsPetPackClaimed(player))
			{
				Tick.bActive = true;
				Blocked = true;
				ExMiddlePiece.SetAllColours(num, num, num);
				middlepiece.SetAllColours(num, num, num);
			}
			else if (player.stats.LandBattlesWon < TravellingSalesmanScheduler.FirstPackLevelRequirement)
			{
				Blocked = true;
				ExMiddlePiece.SetAllColours(num, num, num);
				middlepiece.SetAllColours(num, num, num);
				ProgressText = player.stats.LandBattlesWon + "/" + TravellingSalesmanScheduler.FirstPackLevelRequirement + " BATTLES";
			}
			break;
		}
		case ShopIconType.MonsterBox:
		{
			Mbox mbox = new Mbox(player);
			middlepiece.DrawRect = new Rectangle(817, 563, 59, 59);
			midtex = AssetContainer.UISheetThree;
			middlepiece.scale /= 2f;
			TravellingMerchantGuy.scheduler.mbox = mbox;
			if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime)
			{
				Blocked = true;
				middlepiece.SetAllColours(num, num, num);
			}
			else if (!TravellingMerchantGuy.scheduler.mbox.MboxIsAvailable)
			{
				Blocked = true;
				countdown = new CountDown(TravellingMerchantGuy.scheduler.mbox.StartTime);
				middlepiece.SetAllColours(num, num, num);
			}
			break;
		}
		}
		middlepiece.SetDrawOriginToCentre();
	}

	public bool UpdateShopIconType(Player player, Vector2 Offset, float DeltaTime)
	{
		if (ExMiddlePiece != null)
		{
			ExMiddlePiece.UpdateAnimation(DeltaTime);
		}
		if (countdown != null)
		{
			countdown.UpdateCountDown();
		}
		if (!Blocked && player.player.touchinput.MultiTouchTapArray[0].X > 0f)
		{
			return MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation + Offset, scale, DrawRect.Width, (float)DrawRect.Height * Sengine.ScreenRatioUpwardsMultiplier.Y, player.player.touchinput.MultiTouchTapArray[0]);
		}
		return false;
	}

	public void DrawShopIconType(Vector2 Offset)
	{
		Draw(AssetContainer.pointspritebatch, AssetContainer.UISheetTwo, Offset);
		middlepiece.Draw(AssetContainer.pointspritebatch, midtex, Offset + vLocation);
		if (ExMiddlePiece != null)
		{
			ExMiddlePiece.scale = scale;
			ExMiddlePiece.Draw(AssetContainer.pointspritebatch, exMidTex, Offset + vLocation);
		}
		if (Tick.bActive)
		{
			Tick.Draw(AssetContainer.pointspritebatch, AssetContainer.UISheet, Offset + vLocation);
		}
		if (countdown != null)
		{
			countdown.DrawCountDown(Offset + vLocation);
		}
		if (ProgressText != null)
		{
			Vector2 progressLocation = Offset + vLocation + new Vector2(0f, 50f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			TextFunctions.DrawJustifiedText(ProgressText, 2f, progressLocation, Color.Goldenrod, 0.85f, AssetContainer.RevisedPixelFont, AssetContainer.pointspritebatch, DrawWithDropShadow: true);
		}
	}
}
