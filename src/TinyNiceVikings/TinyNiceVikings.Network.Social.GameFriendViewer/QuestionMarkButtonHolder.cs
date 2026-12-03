using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;

namespace TinyNiceVikings.Network.Social.GameFriendViewer;

internal class QuestionMarkButtonHolder
{
	private QuestionMarkButton questionmarkbutton;

	private LerpHandler_Float lerperForQuestionMark;

	private Vector2 Offset;

	public QuestionMarkButtonHolder()
	{
		questionmarkbutton = new QuestionMarkButton();
		questionmarkbutton.vLocation = new Vector2(990f, 32f);
		questionmarkbutton.scale = 3f;
		lerperForQuestionMark = new LerpHandler_Float();
		lerperForQuestionMark.SetLerp(SetStartingSize: true, 512f, 0f, 2f);
	}

	public void LerpOff()
	{
		lerperForQuestionMark.SetLerp(SetStartingSize: false, 0f, 512f, 2f);
	}

	public bool UpdateQuestionMarkButtonHolder(float DeltaTime, Player player)
	{
		lerperForQuestionMark.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(lerperForQuestionMark.Value, 0f);
		return questionmarkbutton.UpdateQuestionMarkButton(player, Offset);
	}

	public void DrawQuestionMarkButtonHolder(SpriteBatch pointspritebatch)
	{
		questionmarkbutton.DrawQuestionMarkButton(pointspritebatch, Offset);
	}
}
