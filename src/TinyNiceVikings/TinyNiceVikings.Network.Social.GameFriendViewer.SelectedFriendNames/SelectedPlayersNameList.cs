using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using SEngine.Text;

namespace TinyNiceVikings.Network.Social.GameFriendViewer.SelectedFriendNames;

internal class SelectedPlayersNameList
{
	private FRIENDSLISTVIEWERTYPE thismode;

	private ParagraphTeletext paragraph;

	private List<string> stuffForParagraph;

	private bool DontDrawText;

	private Vector2 Root;

	public SelectedPlayersNameList(FRIENDSLISTVIEWERTYPE _thismode)
	{
		thismode = _thismode;
		Root = new Vector2(512f, 40f);
	}

	public void Select(bool WasSelection, string PlayerDisplayName, bool IsInitialSetUp = false)
	{
		DontDrawText = false;
		Root.X = 760f;
		if (thismode == FRIENDSLISTVIEWERTYPE.SelectOnUserForBattle)
		{
			stuffForParagraph = new List<string>();
			if (WasSelection)
			{
				stuffForParagraph.Add(string.Format(Localization.GetText(1253), PlayerDisplayName));
			}
			else
			{
				stuffForParagraph.Add(Localization.GetText(1254));
			}
		}
		else if (thismode == FRIENDSLISTVIEWERTYPE.SelectNemesis)
		{
			stuffForParagraph = new List<string>();
			if (IsInitialSetUp)
			{
				if (string.IsNullOrEmpty(PlayerDisplayName))
				{
					stuffForParagraph.Add(Localization.GetText(1255));
				}
				else
				{
					stuffForParagraph.Add(string.Format(Localization.GetText(1256), PlayerDisplayName));
				}
			}
			else if (WasSelection)
			{
				stuffForParagraph.Add(string.Format(Localization.GetText(1258), PlayerDisplayName));
				Root.X = 512f;
			}
			else
			{
				Root.X = 512f;
				if (!string.IsNullOrEmpty(PlayerDisplayName))
				{
					stuffForParagraph.Add(string.Format(Localization.GetText(1259), PlayerDisplayName));
				}
			}
		}
		string text = "";
		for (int i = 0; i < stuffForParagraph.Count; i++)
		{
			text += stuffForParagraph[i];
		}
		if (stuffForParagraph.Count == 0)
		{
			DontDrawText = true;
			return;
		}
		paragraph = new ParagraphTeletext(DrawWithaFrame: false);
		paragraph.SetUpParagraph(Vector2.Zero, 0f, AssetContainer.PixelFont, AssetContainer.TextScaleFour, text, "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX", drawWithFrame: false);
		paragraph.AutoCompleteParagraph();
	}

	public void UpdateSelectedPlayersNameList(float DeltaTime)
	{
		paragraph.UpdateParagraphTeleText(DeltaTime);
	}

	public void DrawSelectedPlayersNameList(SpriteBatch pointspritebatch, Vector2 Offset_TopPosOfMask)
	{
		if (!DontDrawText && paragraph != null)
		{
			paragraph.DrawParagraphTeletext(AssetContainer.PixelFont, pointspritebatch, Offset_TopPosOfMask + Root, CenterJustify: true);
		}
	}
}
