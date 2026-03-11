using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	[BTAssetRoute(typeof(BTLogAsset))]
	public class BTLog : BTLeafNode<BTLogAsset>
	{
		protected override EBTNodeState OnTick()
		{
			MyAct.DebugTool.Log($"{asset.name}:{asset.log}");
			return EBTNodeState.Success;
		}
	}
}
