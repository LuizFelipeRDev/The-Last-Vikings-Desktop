using System;
using SEngine;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Game.World.Ocean;
using TinyNiceVikings.Game.World.Weather;

namespace TinyNiceVikings.Network.S3_TypeDataRequests;

internal class EventDataDeserialzer
{
	internal static string SerialzeEventData(EventHolder eventholdertoserialze)
	{
		Writer writer = new Writer("null", _isEncryptionDecryptionEnabled: false);
		writer.WriteString("", eventholdertoserialze.EventUID);
		writer.WriteLong("", eventholdertoserialze.EndTime.Ticks);
		writer.WriteLong("", eventholdertoserialze.StartTime.Ticks);
		writer.WriteByte("", (byte)eventholdertoserialze.Coverted_eventtype);
		writer.WriteString("", eventholdertoserialze.EventName);
		writer.WriteFloat("", eventholdertoserialze.eventenvironment.TintElements.X);
		writer.WriteFloat("", eventholdertoserialze.eventenvironment.TintElements.Y);
		writer.WriteFloat("", eventholdertoserialze.eventenvironment.TintElements.Z);
		writer.WriteFloat("", eventholdertoserialze.eventenvironment.TintSky.X);
		writer.WriteFloat("", eventholdertoserialze.eventenvironment.TintSky.Y);
		writer.WriteFloat("", eventholdertoserialze.eventenvironment.TintSky.Z);
		writer.WriteFloat("", eventholdertoserialze.eventenvironment.TintWeather.X);
		writer.WriteFloat("", eventholdertoserialze.eventenvironment.TintWeather.Y);
		writer.WriteFloat("", eventholdertoserialze.eventenvironment.TintWeather.Z);
		writer.WriteFloat("", eventholdertoserialze.eventenvironment.TintOcean.X);
		writer.WriteFloat("", eventholdertoserialze.eventenvironment.TintOcean.Y);
		writer.WriteFloat("", eventholdertoserialze.eventenvironment.TintOcean.Z);
		writer.WriteByte("", (byte)eventholdertoserialze.eventenvironment.Event_DistantMountainType);
		writer.WriteByte("", (byte)eventholdertoserialze.eventenvironment.Event_TreeLinetype);
		writer.WriteByte("", (byte)eventholdertoserialze.eventenvironment.Event_ClosestIslandType);
		writer.WriteByte("", (byte)eventholdertoserialze.eventenvironment.Event_VillageLineType);
		writer.WriteByte("", (byte)eventholdertoserialze.eventenvironment.Event_Skytype);
		writer.WriteByte("", (byte)eventholdertoserialze.eventenvironment.Event_Cloudtype);
		writer.WriteByte("", (byte)eventholdertoserialze.eventenvironment.Event_OceanType);
		writer.WriteByte("", (byte)eventholdertoserialze.eventenvironment.Event_WeatherType);
		if (eventholdertoserialze.Coverted_eventtype == EventType.WaveBasedMonsterRush)
		{
			writer.WriteFloat("", eventholdertoserialze.MonsterRush.SpawnRateMultiplierMax_IsASmallNumber);
			writer.WriteFloat("", eventholdertoserialze.MonsterRush.SecondBetweenSpawnRateCycles);
			writer.WriteFloat("", eventholdertoserialze.MonsterRush.maximumIncrease);
			writer.WriteFloat("", eventholdertoserialze.MonsterRush.DamageMultiplierMax);
			writer.WriteFloat("", eventholdertoserialze.MonsterRush.DamageMultiplierIncrement);
			writer.WriteFloat("", eventholdertoserialze.MonsterRush.DamageMultiplierCycleTime);
			writer.WriteInt("", eventholdertoserialze.MonsterRush.ExtraDamagedPerCycle);
			writer.WriteInt("", eventholdertoserialze.MonsterRush.enemyprojectiletypes.Length);
			for (int i = 0; i < eventholdertoserialze.MonsterRush.enemyprojectiletypes.Length; i++)
			{
				writer.WriteInt("", (int)eventholdertoserialze.MonsterRush.enemyprojectiletypes[i]);
			}
			writer.WriteInt("", eventholdertoserialze.MonsterRush.ProjectileRandomWeight.Length);
			for (int j = 0; j < eventholdertoserialze.MonsterRush.ProjectileRandomWeight.Length; j++)
			{
				writer.WriteInt("", eventholdertoserialze.MonsterRush.ProjectileRandomWeight[j]);
			}
			writer.WriteBool("", eventholdertoserialze.MonsterRush.UseRandomWeightForRandom_NotCyclic_Projectiles);
			writer.WriteFloat("", eventholdertoserialze.MonsterRush.MinimimSpawnTimeForProjectile);
			writer.WriteFloat("", eventholdertoserialze.MonsterRush.MaxSpawnTimeForProjectile);
			writer.WriteInt("", eventholdertoserialze.MonsterRush.enemyvehicles.Length);
			for (int k = 0; k < eventholdertoserialze.MonsterRush.enemyvehicles.Length; k++)
			{
				writer.WriteInt("", (int)eventholdertoserialze.MonsterRush.enemyvehicles[k]);
			}
			writer.WriteFloat("", eventholdertoserialze.MonsterRush.MinSpawnTimeForVehicle);
			writer.WriteFloat("", eventholdertoserialze.MonsterRush.MaxSpawnTimeForVehicle);
			writer.WriteInt("", eventholdertoserialze.MonsterRush.MaxActiveVehicles);
			writer.WriteInt("", eventholdertoserialze.MonsterRush.VehicleRandomWeight.Length);
			for (int l = 0; l < eventholdertoserialze.MonsterRush.VehicleRandomWeight.Length; l++)
			{
				writer.WriteInt("", eventholdertoserialze.MonsterRush.VehicleRandomWeight[l]);
			}
			writer.WriteBool("", eventholdertoserialze.MonsterRush.UseVEHICLERandomWeightForRandom_NotCyclic_Projectiles);
		}
		return writer.PrepareAndGetDataToWrite();
	}

	internal static EventHolder DeserailizeEventData(string StringToDeserialze)
	{
		EventHolder eventHolder = new EventHolder();
		Reader reader = new Reader();
		reader.FromString(StringToDeserialze);
		long _out = 0L;
		byte _out2 = 0;
		int _out3 = 0;
		reader.ReadString("", ref eventHolder.EventUID);
		reader.ReadLong("", ref _out);
		eventHolder.EndTime = new DateTime(_out);
		reader.ReadLong("", ref _out);
		eventHolder.StartTime = new DateTime(_out);
		reader.ReadByte("", ref _out2);
		eventHolder.Coverted_eventtype = (EventType)_out2;
		reader.ReadString("", ref eventHolder.EventName);
		reader.ReadFloat("", ref eventHolder.eventenvironment.TintElements.X);
		reader.ReadFloat("", ref eventHolder.eventenvironment.TintElements.Y);
		reader.ReadFloat("", ref eventHolder.eventenvironment.TintElements.Z);
		reader.ReadFloat("", ref eventHolder.eventenvironment.TintSky.X);
		reader.ReadFloat("", ref eventHolder.eventenvironment.TintSky.Y);
		reader.ReadFloat("", ref eventHolder.eventenvironment.TintSky.Z);
		reader.ReadFloat("", ref eventHolder.eventenvironment.TintWeather.X);
		reader.ReadFloat("", ref eventHolder.eventenvironment.TintWeather.Y);
		reader.ReadFloat("", ref eventHolder.eventenvironment.TintWeather.Z);
		reader.ReadFloat("", ref eventHolder.eventenvironment.TintOcean.X);
		reader.ReadFloat("", ref eventHolder.eventenvironment.TintOcean.Y);
		reader.ReadFloat("", ref eventHolder.eventenvironment.TintOcean.Z);
		reader.ReadByte("", ref _out2);
		eventHolder.eventenvironment.Event_DistantMountainType = (DistantMountainType)_out2;
		reader.ReadByte("", ref _out2);
		eventHolder.eventenvironment.Event_TreeLinetype = (TreeLineType)_out2;
		reader.ReadByte("", ref _out2);
		eventHolder.eventenvironment.Event_ClosestIslandType = (ClosestIslandType)_out2;
		reader.ReadByte("", ref _out2);
		eventHolder.eventenvironment.Event_VillageLineType = (VillageLineType)_out2;
		reader.ReadByte("", ref _out2);
		eventHolder.eventenvironment.Event_Skytype = (GameSkyType)_out2;
		reader.ReadByte("", ref _out2);
		eventHolder.eventenvironment.Event_Cloudtype = (GameCloudType)_out2;
		reader.ReadByte("", ref _out2);
		eventHolder.eventenvironment.Event_OceanType = (OceanType)_out2;
		reader.ReadByte("", ref _out2);
		eventHolder.eventenvironment.Event_WeatherType = (WEATHERTYPE)_out2;
		if (eventHolder.Coverted_eventtype == EventType.WaveBasedMonsterRush)
		{
			reader.ReadFloat("", ref eventHolder.MonsterRush.SpawnRateMultiplierMax_IsASmallNumber);
			reader.ReadFloat("", ref eventHolder.MonsterRush.SecondBetweenSpawnRateCycles);
			reader.ReadFloat("", ref eventHolder.MonsterRush.maximumIncrease);
			reader.ReadFloat("", ref eventHolder.MonsterRush.DamageMultiplierMax);
			reader.ReadFloat("", ref eventHolder.MonsterRush.DamageMultiplierIncrement);
			reader.ReadFloat("", ref eventHolder.MonsterRush.DamageMultiplierCycleTime);
			reader.ReadInt("", ref eventHolder.MonsterRush.ExtraDamagedPerCycle);
			reader.ReadInt("", ref _out3);
			eventHolder.MonsterRush.enemyprojectiletypes = new EnemyProjectileType[_out3];
			for (int i = 0; i < eventHolder.MonsterRush.enemyprojectiletypes.Length; i++)
			{
				reader.ReadInt("", ref _out3);
				eventHolder.MonsterRush.enemyprojectiletypes[i] = (EnemyProjectileType)_out3;
			}
			reader.ReadInt("", ref _out3);
			eventHolder.MonsterRush.ProjectileRandomWeight = new int[_out3];
			for (int j = 0; j < eventHolder.MonsterRush.ProjectileRandomWeight.Length; j++)
			{
				reader.ReadInt("", ref _out3);
				eventHolder.MonsterRush.ProjectileRandomWeight[j] = _out3;
			}
			reader.ReadBool("", ref eventHolder.MonsterRush.UseRandomWeightForRandom_NotCyclic_Projectiles);
			reader.ReadFloat("", ref eventHolder.MonsterRush.MinimimSpawnTimeForProjectile);
			reader.ReadFloat("", ref eventHolder.MonsterRush.MaxSpawnTimeForProjectile);
			reader.ReadInt("", ref _out3);
			eventHolder.MonsterRush.enemyvehicles = new ENEMY_VEHICLE_TYPE[_out3];
			for (int k = 0; k < eventHolder.MonsterRush.enemyvehicles.Length; k++)
			{
				reader.ReadInt("", ref _out3);
				eventHolder.MonsterRush.enemyvehicles[k] = (ENEMY_VEHICLE_TYPE)_out3;
			}
			reader.ReadFloat("", ref eventHolder.MonsterRush.MinSpawnTimeForVehicle);
			reader.ReadFloat("", ref eventHolder.MonsterRush.MaxSpawnTimeForVehicle);
			reader.ReadInt("", ref eventHolder.MonsterRush.MaxActiveVehicles);
			reader.ReadInt("", ref _out3);
			eventHolder.MonsterRush.VehicleRandomWeight = new int[_out3];
			for (int l = 0; l < eventHolder.MonsterRush.VehicleRandomWeight.Length; l++)
			{
				reader.ReadInt("", ref eventHolder.MonsterRush.VehicleRandomWeight[l]);
			}
			reader.ReadBool("", ref eventHolder.MonsterRush.UseVEHICLERandomWeightForRandom_NotCyclic_Projectiles);
		}
		return eventHolder;
	}
}
