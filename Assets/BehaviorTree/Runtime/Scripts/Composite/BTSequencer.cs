
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	[BTAssetRoute(typeof(BTSequencerAsset))]
	public class BTSequencer : BTCompositeNode<BTSequencerAsset>
	{
		public override IBTNode Transport(EBTNodeState childState)
		{
			//Debug.Log($"sequencer  childState:{childState}  curRunIdx:{CurRunIdx}");
			if (childState == EBTNodeState.None && State == EBTNodeState.Failure) { return Parent?.Transport(EBTNodeState.Failure); }
			if (childState == EBTNodeState.Running) { State = childState; return Parent?.Transport(childState); }
			CurRunIdx++;
			if (CurRunIdx >= Children.Count)
			{
				State = EBTNodeState.Success;
				Reset();
				Exit();
				return Parent?.Transport(EBTNodeState.Success);
			}

			return Children[CurRunIdx];
		}
	}
}
