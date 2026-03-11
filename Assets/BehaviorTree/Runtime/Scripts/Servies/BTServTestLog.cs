using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	[BTAssetRoute(typeof(BTServTestLogAsset))]
	public class BTServTestLog : BTService<BTServTestLogAsset>
	{
		protected override EBTNodeState OnTick()
		{
			MyAct.DebugTool.Log($"serv {asset.Name} tick {asset.des}");
			return base.OnTick();
		}
	}

	[BTAssetRoute(typeof(BTServTest2Asset))]
	public class BTServTest2 : BTService<BTServTest2Asset>
	{
		protected override EBTNodeState OnTick()
		{
			MyAct.DebugTool.Log($"serv {asset.Name} tick {asset.ttt}");
			return base.OnTick();
		}
	}
}
