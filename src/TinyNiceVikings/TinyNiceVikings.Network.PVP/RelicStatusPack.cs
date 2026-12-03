using System.Collections.Generic;

namespace TinyNiceVikings.Network.PVP;

internal class RelicStatusPack
{
	public List<RelicWaveData> waves;

	public RelicStatusPack()
	{
		waves = new List<RelicWaveData>();
	}

	public void SetRelicStatusPackFromLocalPlayer(Player player)
	{
		for (int i = 0; i < player.trophy_andworldprogress.trophiesandprogress_FullWave.Count; i++)
		{
			RelicWaveData relicWaveData = new RelicWaveData();
			relicWaveData.RelicsHeld = new bool[player.trophy_andworldprogress.trophiesandprogress_FullWave[i].relicstatuses.Length];
			for (int j = 0; j < player.trophy_andworldprogress.trophiesandprogress_FullWave[i].relicstatuses.Length; j++)
			{
				if (player.trophy_andworldprogress.trophiesandprogress_FullWave[i].relicstatuses[j].Thisrelicstatus == RELICSTATUS.HELDBYPLAYER)
				{
					relicWaveData.RelicsHeld[j] = true;
				}
				else
				{
					relicWaveData.RelicsHeld[j] = false;
				}
			}
			waves.Add(relicWaveData);
		}
	}
}
