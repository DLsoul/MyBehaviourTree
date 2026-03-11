
using MyAct;
using RR.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	public static class BTDef
	{
		public const int MaxNodeCount = 1 << 10;
		public const int MaxDecoCount = 1 << 8;
	}
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public  struct BTSnap
	{
		public int id;
		public int treeType;
		public uint runtime;
		public byte byteParam1;
		public byte byteParam2;
		public byte byteParam3;
		public byte byteParam4;
		public uint uintParam1;
		public uint uintParam2;
		public long longParam1;
		public long longParam2;
	}
	public class BTRuntimeContext
	{
		public BTRuntimeContext(GameObject actor, RuntimeBlackboard blackboard, IEventHub eventHub)
		{
			Actor = actor;
			Blackboard = blackboard;
			EventHub = eventHub;
		}
		public BTRuntimeContext() { }
		public GameObject Actor { get; set; }
		public RuntimeBlackboard Blackboard { get; set; }
		public IEventHub EventHub { get; set; }
		public RR.Events.EventBroker Broker { get => Blackboard.EvtBroker; }

	}
}
