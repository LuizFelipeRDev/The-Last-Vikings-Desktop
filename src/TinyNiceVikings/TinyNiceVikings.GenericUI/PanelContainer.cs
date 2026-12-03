using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.GenericUI;

internal class PanelContainer
{
	public Vector2 vLocation = Vector2.Zero;

	public float spacing = 12f;

	private List<UIPanelIconAndLabelButton> panelButtonList;

	private IAPSaleBanner iapsalebanner;

	public float Width
	{
		get
		{
			float num = 0f;
			num += panelButtonList[0].Width;
			for (int i = 1; i < panelButtonList.Count; i++)
			{
				num += spacing;
				num += panelButtonList[i].Width;
			}
			return num;
		}
	}

	public PanelContainer()
	{
		panelButtonList = new List<UIPanelIconAndLabelButton>();
		iapsalebanner = new IAPSaleBanner();
	}

	public void AddPanelButton(UIPanelIconAndLabelButton panelButton)
	{
		panelButtonList.Add(panelButton);
	}

	private void AdjustButtonPosition()
	{
		if (panelButtonList.Count != 0)
		{
			float num = Width * 0.5f;
			float num2 = vLocation.X - num;
			for (int i = 0; i < panelButtonList.Count; i++)
			{
				num2 += panelButtonList[i].Width * 0.5f;
				panelButtonList[i].vLocation = new Vector2(num2, vLocation.Y);
				num2 += panelButtonList[i].Width * 0.5f + spacing;
			}
		}
	}

	public void DrawPanel(SpriteBatch pointspritebatch, Vector2 offset)
	{
		AdjustButtonPosition();
		iapsalebanner.DrawIAPSaleBanner(pointspritebatch);
		for (int i = 0; i < panelButtonList.Count; i++)
		{
			panelButtonList[i].DrawButton(pointspritebatch, offset);
		}
	}
}
