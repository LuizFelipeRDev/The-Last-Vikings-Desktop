using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.TownAttackIcon;

internal class AttackSwordsManager
{
	private AttackSwords attackswords;

	private bool HasBeenEarned;

	public AttackSwordsManager()
	{
		attackswords = new AttackSwords();
	}

	public void Activate(bool _HasBeenEarned, bool Usingbarricadehint, bool UsingTackerIcon)
	{
		HasBeenEarned = _HasBeenEarned;
		attackswords.SetAlphaOnSpaen(_HasBeenEarned, Usingbarricadehint, UsingTackerIcon);
	}

	public void UpdateAttackSwordsManager(float DeltaTime)
	{
		attackswords.UpdateAttackSwords(DeltaTime);
	}

	public void DrawAttackSwordsManager(SpriteBatch pointspritebatch, Vector2 CenterOfBox, float BoxAlpha, float CycingAlpha)
	{
		if (!HasBeenEarned)
		{
			BoxAlpha *= CycingAlpha;
		}
		attackswords.DrawAttackSwords(pointspritebatch, CenterOfBox, BoxAlpha);
	}
}
