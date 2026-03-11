using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	[BTAssetRoute(typeof(BTWaitAsset))]
	public class BTWait : BTLeafNode<BTWaitAsset>
	{
		uint cacheDeltaTime;
		protected override void OnEnter()
		{
			cacheDeltaTime = 0;
		}

		protected override EBTNodeState OnTick()
		{
			cacheDeltaTime += Root.Drive.TickInterval;
			if (cacheDeltaTime >= asset.ms)
			{
				//Debug.Log($"wait {asset.ms} ms complate");
				return EBTNodeState.Success;
			}
			return EBTNodeState.Running;
		}
	}
}
