using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using Newtonsoft.Json;
using Spring.Comms.Utils;

namespace Spring.Comms.Core.PushProcessors;

public class PushProcessorManager
{
	private static PushProcessorManager singleton;

	public object QueueLock = new object();

	public bool ProcessingLock;

	private Queue<PushProcessorAndObjectPair> RecievedPush = new Queue<PushProcessorAndObjectPair>();

	private Queue<PushProcessorAndObjectPair> ProcessingPush = new Queue<PushProcessorAndObjectPair>();

	private Dictionary<string, BasePushProcessor> InstanceCreators = new Dictionary<string, BasePushProcessor>();

	internal RijndaelManaged HashRijn;

	internal byte[] HashRignKey;

	public static PushProcessorManager Singleton
	{
		get
		{
			if (singleton == null)
			{
				singleton = new PushProcessorManager();
			}
			return singleton;
		}
	}

	public void RegisterPushProcessor<T>(BasePushProcessor inBasePushProcessor)
	{
		Type typeFromHandle = typeof(T);
		string key = typeFromHandle.Name.ToString();
		if (!InstanceCreators.ContainsKey(key))
		{
			InstanceCreators[key] = inBasePushProcessor;
		}
	}

	public void PushRequestString(string inPushString)
	{
		if (HashRijn == null)
		{
			return;
		}
		while (ProcessingLock)
		{
		}
		lock (QueueLock)
		{
			try
			{
				PushResponse pushResponse = JsonConvert.DeserializeObject<PushResponse>(inPushString);
				pushResponse.Res = pushResponse.Res.Replace(".", "/");
				pushResponse.Res = pushResponse.Res.Replace("@", "+");
				pushResponse.Hdr = pushResponse.Hdr.Replace(".", "/");
				pushResponse.Hdr = pushResponse.Hdr.Replace("@", "+");
				string res = pushResponse.Res;
				string hdr = pushResponse.Hdr;
				res = StringCipher.Decrypt(res, HashRijn, ref HashRignKey);
				res = res.Replace("\0", "");
				BasePushProcessor basePushProcessor = InstanceCreators[hdr];
				object objectData = JsonConvert.DeserializeObject(res, basePushProcessor.DataSerialzeType, new JsonSerializerSettings
				{
					Error = delegate
					{
						throw new Exception();
					}
				});
				RecievedPush.Enqueue(new PushProcessorAndObjectPair
				{
					PushProcessor = basePushProcessor,
					ObjectData = objectData
				});
			}
			catch (Exception)
			{
			}
		}
	}

	public void ProcessPump()
	{
		ProcessingLock = true;
		lock (QueueLock)
		{
			while (RecievedPush.Count != 0)
			{
				ProcessingPush.Enqueue(RecievedPush.Dequeue());
			}
		}
		ProcessingLock = false;
		while (ProcessingPush.Count != 0)
		{
			PushProcessorAndObjectPair pushProcessorAndObjectPair = ProcessingPush.Dequeue();
			pushProcessorAndObjectPair.PushProcessor.OnHandlePush(pushProcessorAndObjectPair.ObjectData);
		}
	}
}
