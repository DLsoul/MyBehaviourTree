using RR.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	public static class BTRootExtension
	{
		public static void RootInit(this BTRoot root, BTRootAsset asset, GameObject obj = null)
		{
			root.Asset = asset;
			var blackboard = root.Asset.Blackboard.CreateRuntimeBlackboard();
			var evtHub = new EventHub();
			var context = new BTRuntimeContext(obj, blackboard, evtHub);
			var drive = new BTDrive(root, context);
			root.RuntimeInit(drive, context);
		}
	}
}
