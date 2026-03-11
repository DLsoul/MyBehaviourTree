using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace MyBT
{
	public static class BTUtility
	{
		//判断trigger能否打断running节点
		public static bool CheckAbort(IBTNode trigger, IBTNode running)
		{
			EObserverAborts observerAborts = trigger.ObserverAborts;
			if (observerAborts == EObserverAborts.None) return false;
			var hasMetCondition = trigger.CacheHasCondition;
			bool isRunSubTree = running.BelongSubTree(trigger);
			if (isRunSubTree) return observerAborts.HasFlag(EObserverAborts.Self) && !hasMetCondition;
			bool isParentSubTree = running.BelongSubTree(trigger.Parent);
			return isParentSubTree &&
				hasMetCondition &&
				trigger.Parent is not IBTParallerNode &&
				observerAborts.HasFlag(EObserverAborts.LowerPriority) &&
				trigger.DFSInTime < running.DFSInTime;
		}

		//判断trigger能否打断running节点
		public static bool CheckAbort(IBTNode trigger, IBTNode running, bool checkSelfAbort, bool checkLowerAbort)
		{
			bool isRunSubTree = running.BelongSubTree(trigger);
			if (isRunSubTree) return checkSelfAbort;
			bool isParentSubTree = running.BelongSubTree(trigger.Parent);
			return isParentSubTree &&
				checkLowerAbort &&
				trigger.Parent is not IBTParallerNode &&
				trigger.DFSInTime < running.DFSInTime;
		}

		//a是否属于b子树
		public static bool BelongSubTree(this IBTNode a, IBTNode b)
		{
			bool result = (b.DFSInTime <= a.DFSInTime) && (b.DFSOutTime >= a.DFSOutTime);
			return result;
		}

		//赋值root
		public static void SetRoot(this IBTNode node, IBTRoot root)
		{
			node.Root = root;
			if (node.Decorators != null)
			{
				for (int i = 0; i < node.Decorators.Count; i++) node.Decorators[i].Root = root;
			}

			if (node.Services != null)
			{
				for (int i = 0; i < node.Services.Count; i++) node.Services[i].Root = root;
			}
		}
	}
}
