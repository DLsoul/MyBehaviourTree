#if UNITY_EDITOR
#define BTEDITOR
#endif
using System;
using System.Linq;
using UnityEngine;


namespace MyBT
{
	public class BTDrive
	{
		public ListStack<IBTNode> runningNode;
		IIntervalDo intervalDo;

		//此处使用list而不是hashmap是因为同时运行的节点数量少
		//如果太多说明此行为树并行分支过多，应该考虑拆分成更小的树或者使用service替代
		public ListStack<IBTLeafNode> nextRunNode;

		public BTRoot root;

		public bool isRootNewTick;

		public BTAbortRegion abortRegion;

		public RR.Events.EventBroker EvtBroker;

#if BTEDITOR
		//用于editor的运行时行为树预览
		public Action TreeEval;
		public Action<int> NodeTick;
		public Action<int> NodeReturn;
		public Action<int> ServiceEval;
		public Action<int, int> NodeAbort;
#endif
		//tick间隔 (ms)
		public uint TickInterval
		{
			get => intervalDo.Interval;
			set
			{
				intervalDo.SetInterval(value);
			}
		}

#if UNITY_EDITOR
		public int UpdateCount;
		public int RootTickCount;
#endif
		Action<IBTNode> _OnAbortTriggerAc;
		Action<IBTNode> OnAbortTriggerAc
		{
			get
			{
				if (_OnAbortTriggerAc == null) _OnAbortTriggerAc = OnAbortTrigger;
				return _OnAbortTriggerAc;
			}
		}
		public BTDrive(BTRoot root, BTRuntimeContext context)
		{
			Init(root, context);
		}
		public void Init(BTRoot root, BTRuntimeContext context)
		{
			this.root = root;
			EvtBroker = context.Broker;
			root.MainNode.InitDecoAbortTriggered(OnAbortTriggerAc);
			runningNode = new ListStack<IBTNode>();
			nextRunNode = new ListStack<IBTLeafNode>();
			abortRegion = new BTAbortRegion();
			intervalDo = new IntervalDo(100, IntervalAction);
			intervalDo.Start();
		}
		public void Reset()
		{
#if UNITY_EDITOR
			UpdateCount = 0;
			RootTickCount = 0;
#endif
			runningNode.Clear();
			nextRunNode.Clear();
			abortRegion.Reset();
			intervalDo.ReStart();
		}
		//delta是毫秒
		public void Update(uint delta)
		{
#if UNITY_EDITOR
			UpdateCount++;
#endif
			root.RunTime += delta;
			if (root.MainNode == null) return;
			intervalDo.Update(delta);
		}

		void IntervalAction()
		{
			while (nextRunNode.Count > 0) runningNode.Push(nextRunNode.Pop());
			isRootNewTick = runningNode.Count == 0;
			if (isRootNewTick)
			{
#if UNITY_EDITOR
				RootTickCount++;
				//Debug.Log($"IntervalAction tick {RootTickCount}");
#endif
				runningNode.Push(root.MainNode);
			}
			else
			{
				root.MainNode.ServiceUpdate();
			}

			while (runningNode.Count > 0)
			{
				var node = runningNode.Pop();
				node.Tick();
#if BTEDITOR
				if (node.State != EBTNodeState.Failure) NodeTick?.Invoke(node.DFSInTime);
				if (node.State != EBTNodeState.Running) NodeReturn?.Invoke(node.DFSInTime);
#endif
				if (node.State == EBTNodeState.Abort) continue;
				var next = node.Transport(EBTNodeState.None);
				if (next == null) continue;
				runningNode.Push(next);
			}

			if (nextRunNode.Count == 0)
			{
				root.MainNode.OutDecoRange();

#if BTEDITOR
				TreeEval?.Invoke();
#endif
			}
		}

		private EBTNodeState OnObserverAbortsSelf(IBTNode triggerNode)
		{
			if (triggerNode.Parent != null) return triggerNode.Parent.Transport(EBTNodeState.Abort)?.Tick() ?? EBTNodeState.Abort;
			return EBTNodeState.Abort;
		}

		private EBTNodeState OnObserverAbortsLowerPriority(IBTNode triggerNode)
		{
			if (triggerNode.Parent != null) triggerNode.Parent.CurRunIdx = triggerNode.LocalIdx;
			return triggerNode.Tick();
		}

		private void OnAbortTrigger(IBTNode node)
		{
			var observerAborts = node.ObserverAborts;
			if (observerAborts == EObserverAborts.None) return;
			//Debug.Log($"OnAbortTrigger trigger:{(node.Asset as BTAsset)._graphdata.Name}  dfs in:{node.DFSInTime} out:{node.DFSOutTime}   hasMet:{node.CacheHasCondition}  code check:{Convert.ToString(0xFFFFFFFF >> (32 - (node as BTNode).Decorators.Count()), 2)}   bit code:{Convert.ToString(node.CacheDecoResultBitCode, 2)}");
			var hasMetCondition = node.CacheHasCondition;
			bool checkSelfAbort = observerAborts.HasFlag(EObserverAborts.Self) && !hasMetCondition;
			bool checkLowerAbort = observerAborts.HasFlag(EObserverAborts.LowerPriority) && hasMetCondition;
			RunningNodeAbort(node, checkSelfAbort, checkLowerAbort);
			if (checkSelfAbort)
			{
				abortRegion.RangeAbortHandler.Bind(node, OnObserverAbortsSelf);
				return;
			}
			if (checkLowerAbort)
			{
				abortRegion.RangeAbortHandler.Bind(node, OnObserverAbortsLowerPriority);
				return;
			}
		}

		public void TreePosAbort(IBTNode abortNode)
		{
			TreePosNode(nextRunNode, abortNode);
			TreePosNode(runningNode, abortNode);
		}
		void TreePosNode<T>(ListStack<T> stack, IBTNode abortNode) where T : IBTNode
		{
			int count = stack.Count;
			for (int i = count - 1; i >= 0; --i)
			{
				var item = stack[i];
				bool issub = item.BelongSubTree(abortNode);
				if (!issub) continue;
				item.Abort();
				stack.RemoveAt(i);
			}
		}


		bool RunningNodeAbort(IBTNode trigger, bool checkSelfAbort, bool checkLowerAbort)
		{
			bool anyAbort = false;
			anyAbort |= NodesAbort(nextRunNode, trigger, checkSelfAbort, checkLowerAbort);
			anyAbort |= NodesAbort(runningNode, trigger, checkSelfAbort, checkLowerAbort);
			return anyAbort;
		}

		bool NodesAbort<T>(ListStack<T> stack, IBTNode trigger, bool checkSelfAbort, bool checkLowerAbort) where T : IBTNode
		{
			bool anyAbort = false;
			int count = stack.Count;
			for (int i = count - 1; i >= 0; --i)
			{
				var item = stack[i];
				bool canAbort = BTUtility.CheckAbort(trigger, item, checkSelfAbort, checkLowerAbort);
				if (!canAbort) continue;
				item.Abort();
#if BTEDITOR
				NodeAbort?.Invoke(item.DFSInTime, trigger.DFSInTime);
#endif
				stack.RemoveAt(i);
				anyAbort = true;
			}
			return anyAbort;
		}
	}

	public class AbortHandler
	{
		private Func<IBTNode, EBTNodeState> _handler;
		public IBTNode TriggerNode;
		public bool IsResolved { get; private set; }

		public bool CheckAbort(IBTNode node)
		{
			if (IsResolved) return false;
			return BTUtility.CheckAbort(TriggerNode, node);
		}

		public AbortHandler()
		{
			IsResolved = true;
		}

		public void Bind(IBTNode node, Func<IBTNode, EBTNodeState> handler)
		{
			IsResolved = false;
			TriggerNode = node;
			_handler = handler;
		}

		public EBTNodeState Resolve()
		{
			IsResolved = true;
			var result = _handler(TriggerNode);
			_handler = null;

			//Debug.Log($"Abort Resolve  trigger:{(TriggerNode.Asset as BTAsset)._graphdata.Name}");
			return result;
		}

		public void Reset()
		{
			_handler = null;
			IsResolved = true;
			TriggerNode = null;
		}
	}
}
