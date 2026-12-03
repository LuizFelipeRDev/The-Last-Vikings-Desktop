using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.GameBoat.BoatArmy;

internal class Oar
{
	private const int ROWING_FPS = 6;

	private const int TOTAL_FRAMES = 20;

	private AnimatedGameObjectExt oarSprite;

	public Vector2 vLocation = Vector2.Zero;

	public AnimatedGameObjectExt AnimatedObj => oarSprite;

	public Oar(float scale, int rowerindex, Player player)
	{
		int num;
		for (num = rowerindex * 2; num > 20; num -= 20)
		{
		}
		int num2 = (19 + num) % 20;
		int[] array = new int[20]
		{
			0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
			10, 11, 12, 13, 14, 15, 16, 17, 18, 19
		};
		for (int i = 0; i < array.Length; i++)
		{
			array[i] += num;
			array[i] %= 20;
		}
		PlayerBoatData mostRecentlySelectedBoatData = player.boatdatamanager.GetMostRecentlySelectedBoatData();
		Rectangle rectange = RowerData.GetRectange(RowerData.SPRITE.OAR);
		oarSprite = new AnimatedGameObjectExt();
		oarSprite.AddAnimation("idle", rectange, new int[1] { num2 }, 0, loop: false);
		oarSprite.AddAnimation("row", rectange, array, 6, loop: false);
		oarSprite.DrawOrigin = new Vector2((float)rectange.Width * 0.5f, RowerOffset.GetOarDrawOriginY(mostRecentlySelectedBoatData.ThisBoatType));
		oarSprite.scale = scale;
	}

	public void DoRow(float speedMod = 1f, bool force = true)
	{
		if (oarSprite.CurrentAnimation == "row" && !force)
		{
			oarSprite.Play("row", oarSprite.CurrentFrame, speedMod);
		}
		else
		{
			oarSprite.Play("row", 0, speedMod);
		}
	}

	public void Update(float dt)
	{
		oarSprite.UpdateAnimatedObject(dt);
	}

	public void Draw(SpriteBatch pointspritebatch)
	{
		oarSprite.vLocation = vLocation;
		oarSprite.WorldOffsetDraw(pointspritebatch, RowerData.GetTexture(RowerData.SPRITE.OAR));
	}
}
