
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MyBT
{
	public class BTVisualDebugger
	{
		private BTDrive _scheduler;
		//private List<BTGraphDebugNode> _debugNodes;

		private int _lastIdx, _returnIdx;
		private bool _isFirstCapturedTick, _isInitFrame; // Starts exec logic on the 2nd frame

		private bool _shouldOnlyCaptureOneFrame = false;
		private bool _hasCaptured;

		Dictionary<int, BTGraphDebugNode> _runtimenodeToDebugDic;
		int dfsIn = 0;
		public BTVisualDebugger(BTDrive scheduler, BTGraphNodeBase mainNode)
		{
			_scheduler = scheduler;
			//_debugNodes = graphNodes.ConvertAll(node => new BTGraphDebugNode(node));
			_runtimenodeToDebugDic = new Dictionary<int, BTGraphDebugNode>();
			InitDebugNode(mainNode);
			_lastIdx = -1;
			_returnIdx = -1;
			_isInitFrame = true;
			_isFirstCapturedTick = true;
			_hasCaptured = false;
			RegisterCallbacks();
		}

		void InitDebugNode(BTGraphNodeBase mainNode)
		{
			var stack = new Stack<BTGraphDebugNode>();
			var mainDebugNode = new BTGraphDebugNode(mainNode);
			stack.Push(mainDebugNode);
			while (stack.Count > 0)
			{
				var debugNode = stack.Pop();
				debugNode.dfsIn = dfsIn;
				_runtimenodeToDebugDic[dfsIn] = debugNode;
				dfsIn++;
				var childs = debugNode._decoratee.ChildNodes;
				for (int i = childs.Count - 1; i >= 0; i--)
				{
					var c = childs[i];
					var debugC = new BTGraphDebugNode(c as BTGraphNodeBase);
					stack.Push(debugC);
				}
			}

		}


		private void RegisterCallbacks()
		{
			_scheduler.TreeEval += OnTreeEval;
			_scheduler.NodeTick += OnNodeTick;
			_scheduler.NodeReturn += OnNodeReturn;
			_scheduler.NodeAbort += OnNodeAbort;
		}

		private void UnregisterCallbacks()
		{
			_scheduler.TreeEval -= OnTreeEval;
			_scheduler.NodeTick -= OnNodeTick;
			_scheduler.NodeReturn -= OnNodeReturn;
			_scheduler.NodeAbort -= OnNodeAbort;
		}

		private void OnTreeEval()
		{
			// Debug.Log("OnTreeEval");

			if (_shouldOnlyCaptureOneFrame)
			{
				if (!_hasCaptured)
				{
					_hasCaptured = true;
					return;
				}

				UnregisterCallbacks();
			}

			ResetAllNodes();
		}
		public void CleanUp()
		{
			UnregisterCallbacks();

			ResetAllNodes();
		}

		private void ResetAllNodes()
		{
			foreach (var node in _runtimenodeToDebugDic.Values)
			{
				node.Reset();
			}
		}

		private void OnNodeTick(int nodeIdx)
		{
			// UnityEngine.Debug.Log($"OnNodeTick: {nodeIdx}");
			if (_isInitFrame || _isFirstCapturedTick)
			{
				if (_isInitFrame)
				{
					_isInitFrame = false;
					return;
				}


				var debugNode = _runtimenodeToDebugDic[nodeIdx];
				var parent = debugNode.ParentDebugNode;

				while (parent != null)
				{
					parent.Tick();
					parent = parent.ParentDebugNode;
				}

				debugNode.Tick();
				_isFirstCapturedTick = false;
			}

			if (_lastIdx == nodeIdx)
			{
				return;
			}

			if (_lastIdx != -1 && _returnIdx != -1)
			{
				ResetInactiveNodes(nodeIdx);
				_returnIdx = -1;
			}

			_lastIdx = nodeIdx;

			_runtimenodeToDebugDic[nodeIdx].Tick();
		}

		private void ResetInactiveNodes(int activeNodeIdx)
		{
			bool found = false;
			int curIdx = _lastIdx;
			var curNode = _runtimenodeToDebugDic[curIdx];
			var activeNode = _runtimenodeToDebugDic[activeNodeIdx];
			do
			{
				curNode.Reset();
				var parentNode = curNode.ParentDebugNode;

				if (parentNode == null)
				{
					break;
				}

				//found = parentNode.IsChildIdx(activeNodeIdx);
				found = parentNode._decoratee.ChildNodes.Contains(activeNode._decoratee);
				curNode = parentNode;
			} while (!found);
		}

		private void OnNodeReturn(int nodeIdx)
		{
			//UnityEngine.Debug.Log($"OnNodeReturn: {nodeIdx}");

			_returnIdx = nodeIdx;
		}

		private void OnNodeAbort(int abortedIdx, int triggeredIdx)
		{
			UnityEngine.Debug.Log($"OnNodeAbort: {abortedIdx}  trigger:{triggeredIdx}");
			ResetAllNodes();
			GenDebugVisualUpTo(triggeredIdx);
		}

		private void GenDebugVisualUpTo(int nodeIdx)
		{
			int nextIdx = nodeIdx;
			while (nextIdx >= 0)
			{
				BTGraphDebugNode curNode = _runtimenodeToDebugDic[nextIdx];
				curNode.Tick();
				nextIdx = curNode.ParentDebugNode?.dfsIn ?? -1;
			}
		}
	}
}
