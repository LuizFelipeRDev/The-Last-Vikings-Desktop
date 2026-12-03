using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MissionDeatils;

internal class MissionDetailsManager
{
	private UITiledFramebox framebox;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	private bool Exiting;

	private MissionDetailsButtonManager missiondetailbuttonmanager;

	public MissionDetailsManager()
	{
		int num = 4;
		framebox = new UITiledFramebox(6, num, SceneData.PixelScale);
		framebox.vLocation = new Vector2(512f, 100f);
		missiondetailbuttonmanager = new MissionDetailsButtonManager((float)num * 32f * SceneData.PixelScale);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
		Exiting = false;
	}

	public bool UpdateMissionDetailsManager(float DeltaTime, Player player)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(lerper.Value, 0f);
		if (missiondetailbuttonmanager.UpdateMissionDetailsButtonManager(player, Offset + framebox.vLocation) && !Exiting)
		{
			Exiting = true;
			lerper.SetLerp(SetStartingSize: false, 0f, 1300f, 3f, ForceResetSpeed: true);
		}
		if (Exiting && lerper.Value > 1000f)
		{
			result = true;
		}
		return result;
	}

	public void DrawMissionDetailsManager(SpriteBatch pointspritebatch)
	{
		framebox.vLocation = new Vector2(512f, 300f);
		framebox.DrawFramebox(pointspritebatch, Offset);
		missiondetailbuttonmanager.DrawMissionDetailsButtonManager(pointspritebatch, Offset + framebox.vLocation);
	}
}
