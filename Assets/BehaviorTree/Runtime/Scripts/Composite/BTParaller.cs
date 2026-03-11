using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	public enum EBTParallerReturn
	{
		Any,
		Count,
		All,
	}
	public interface IBTParallerNode : IBTCompositeNode
	{
	}

	public interface IBTAbortRegion
	{
		IBTNode Node { get; set; }
		AbortHandler RangeAbortHandler { get; }
	}

	public class BTAbortRegion : IBTAbortRegion
	{
		public IBTNode Node { get; set; }

		public AbortHandler RangeAbortHandler { get; private set; }

		public BTAbortRegion()
		{
			RangeAbortHandler = new AbortHandler();
		}

		public void Reset()
		{
			Node = null;
			RangeAbortHandler.Reset();
		}
	}

	[BTAssetRoute(typeof(BTParallerAsset))]
	public class BTParaller : BTCompositeNode<BTParallerAsset>, IBTParallerNode
	{
		int cacheSucCount;
		int cacheFailCount;
		public override void Reset()
		{
			cacheSucCount = 0;
			cacheFailCount = 0;
			base.Reset();
		}

		bool DealPReturn(int count, EBTParallerReturn type, int triggerCount)
		{
			var result = (type == EBTParallerReturn.Any && count > 0)
						|| (type == EBTParallerReturn.Count && count >= triggerCount)
						|| (type == EBTParallerReturn.All && count >= Children.Count)
						;
			return result;
		}

		public override IBTNode Transport(EBTNodeState childState)
		{
			if (childState == EBTNodeState.None && State == EBTNodeState.Failure) { return Parent?.Transport(EBTNodeState.Failure); }
			if (childState == EBTNodeState.Success)
			{
				//var sucCount = Children.Count(it => it.State == EBTNodeState.Success);
				cacheSucCount++;
				if (DealPReturn(cacheSucCount, compositeAsset.sucReturn, compositeAsset.sucTriggerCount)) { State = EBTNodeState.Success; return NodeEnd(); }
			}
			else if (childState == EBTNodeState.Failure)
			{
				//var failCount = Children.Count(it => it.State == EBTNodeState.Failure);
				cacheFailCount++;
				if (DealPReturn(cacheFailCount, compositeAsset.failReturn, compositeAsset.failTriggerCount)) { State = EBTNodeState.Failure; return NodeEnd(); }
			}
			return null;
		}

		IBTNode NodeEnd()
		{
			var cacheState = State;
			Exit();
			Root.Drive.TreePosAbort(this);
			return Parent?.Transport(cacheState);
		}

		protected override void OnExit()
		{
			Reset();
		}

		public override EBTNodeState ServiceUpdate()
		{
			if (!IsActive) return EBTNodeState.Failure;
			EBTNodeState result = EBTNodeState.None;
			result = RunService();
			if (result == EBTNodeState.Abort) return result;
			foreach (var item in Children)
			{
				item.ServiceUpdate();
				if (CheckAbort()) return EBTNodeState.Abort;
			}
			return result;
		}

		protected override EBTNodeState OnTick()
		{
			for (int i = Children.Count - 1; i >= 0; i--) Root.Drive.runningNode.Push(Children[i]);
			State = EBTNodeState.Running;
			return State;
		}
	}
}
