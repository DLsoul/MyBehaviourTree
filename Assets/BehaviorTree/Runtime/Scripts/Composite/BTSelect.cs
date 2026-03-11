using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	[BTAssetRoute(typeof(BTSelectAsset))]
	public class BTSelect : BTCompositeNode<BTSelectAsset>
	{
		public override IBTNode Transport(EBTNodeState childState)
		{
			if (childState == EBTNodeState.None && State == EBTNodeState.Failure) {  return Parent?.Transport(EBTNodeState.Failure); }
			if (childState == EBTNodeState.Running) { State = childState; return Parent?.Transport(childState); }
			if (childState == EBTNodeState.Success) { State = childState; Exit(); return Parent?.Transport(childState); }
			CurRunIdx++;
			if (CurRunIdx >= Children.Count) { State = EBTNodeState.Success; Reset(); Exit(); return Parent?.Transport(EBTNodeState.Success); }
			return Children[CurRunIdx];
		}
	}
}
