using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Adverts_Custom.AdWorld;

internal class RandomBits
{
	private List<GameObject> Bits;

	public RandomBits(AdverBitsType advertBitsType)
	{
		Bits = new List<GameObject>();
		bool Done = false;
		float Xpos = Game1.Rnd.Next(-100, 100);
		while (!Done)
		{
			GameObject gameObject = new GameObject();
			SetUpRandomBut(gameObject, ref Xpos, ref Done, advertBitsType);
			Bits.Add(gameObject);
		}
	}

	public void DrawRandomBits(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < Bits.Count; i++)
		{
			Bits[i].Draw(pointspritebatch, AssetContainer.AdvertSheet);
		}
	}

	private void SetUpRandomBut(GameObject GameOb, ref float Xpos, ref bool Done, AdverBitsType advertBitsType)
	{
		int Min = 0;
		int Max = 0;
		GameOb.DrawRect = GetGObjRect(advertBitsType, ref Min, ref Max);
		GameOb.DrawOrigin.Y = GameOb.DrawRect.Height;
		GameOb.vLocation = new Vector2(Xpos, Advert_CustomManager.FloorHeightForAdvertWorld);
		GameOb.scale = Advert_CustomManager.AdverScale;
		float num = Xpos;
		Xpos += (float)GameOb.DrawRect.Width * Advert_CustomManager.AdverScale;
		Xpos += Game1.Rnd.Next(Min, Max);
		if (Xpos < num + 50f)
		{
			Xpos = num + 50f;
		}
		if (Xpos > 1024f || GameOb.DrawRect.Width == 0)
		{
			Done = true;
		}
		if (advertBitsType == AdverBitsType.FarGreyBuildings || advertBitsType == AdverBitsType.VeryFarGreyBuildings)
		{
			GameOb.SetAlpha(0.7f);
		}
	}

	private Rectangle GetGObjRect(AdverBitsType advertBitsType, ref int Min, ref int Max)
	{
		Min = 0;
		Max = 300;
		Rectangle result = new Rectangle(0, 21, 39, 39);
		switch (advertBitsType)
		{
		case AdverBitsType.Atlantis:
			result = ((Game1.Rnd.Next(0, 2) != 0) ? new Rectangle(159, 33, 84, 75) : new Rectangle(41, 21, 118, 87));
			break;
		case AdverBitsType.FarGreyBuildings:
			Max = 50;
			result = Game1.Rnd.Next(0, 4) switch
			{
				0 => new Rectangle(108, 136, 156, 49), 
				1 => new Rectangle(265, 117, 66, 68), 
				2 => new Rectangle(349, 136, 63, 49), 
				_ => new Rectangle(413, 109, 68, 76), 
			};
			break;
		case AdverBitsType.JeepAndGas:
			Max = 400;
			result = ((Game1.Rnd.Next(0, 2) != 0) ? new Rectangle(104, 428, 9, 10) : new Rectangle(69, 417, 34, 21));
			break;
		case AdverBitsType.RedTrees:
			Max = 100;
			Min = -100;
			result = ((Game1.Rnd.Next(0, 2) != 0) ? new Rectangle(34, 420, 34, 32) : new Rectangle(0, 417, 33, 35));
			break;
		case AdverBitsType.Palms:
			Max = 100;
			Min = -100;
			result = ((Game1.Rnd.Next(0, 2) != 0) ? new Rectangle(49, 109, 58, 68) : new Rectangle(0, 109, 48, 53));
			break;
		case AdverBitsType.SandMountains:
			Max = 180;
			Min = 0;
			result = Game1.Rnd.Next(0, 8) switch
			{
				0 => new Rectangle(0, 387, 25, 29), 
				1 => new Rectangle(26, 387, 27, 29), 
				2 => new Rectangle(57, 387, 26, 29), 
				3 => new Rectangle(84, 387, 23, 29), 
				4 => new Rectangle(108, 387, 23, 29), 
				5 => new Rectangle(132, 387, 25, 29), 
				6 => new Rectangle(158, 387, 14, 29), 
				_ => new Rectangle(173, 387, 27, 29), 
			};
			break;
		case AdverBitsType.ShopHouses:
			Min = 5;
			Max = 25;
			result = Game1.Rnd.Next(0, 8) switch
			{
				0 => new Rectangle(0, 186, 65, 108), 
				1 => new Rectangle(67, 186, 66, 108), 
				2 => new Rectangle(134, 186, 65, 108), 
				3 => new Rectangle(199, 186, 65, 108), 
				4 => new Rectangle(265, 186, 66, 108), 
				5 => new Rectangle(332, 186, 66, 108), 
				6 => new Rectangle(399, 186, 66, 108), 
				_ => new Rectangle(466, 186, 66, 108), 
			};
			break;
		case AdverBitsType.VeryFarGreyBuildings:
			Min = 0;
			Max = 20;
			result = Game1.Rnd.Next(0, 13) switch
			{
				0 => new Rectangle(0, 453, 19, 101), 
				1 => new Rectangle(20, 453, 27, 101), 
				2 => new Rectangle(48, 453, 22, 101), 
				3 => new Rectangle(72, 453, 30, 101), 
				4 => new Rectangle(103, 453, 40, 101), 
				5 => new Rectangle(228, 453, 17, 101), 
				6 => new Rectangle(246, 453, 24, 101), 
				7 => new Rectangle(271, 453, 31, 101), 
				8 => new Rectangle(303, 453, 32, 101), 
				9 => new Rectangle(458, 453, 26, 101), 
				10 => new Rectangle(485, 453, 47, 101), 
				11 => new Rectangle(533, 453, 44, 101), 
				12 => new Rectangle(579, 453, 22, 101), 
				_ => new Rectangle(603, 453, 19, 101), 
			};
			break;
		}
		return result;
	}
}
