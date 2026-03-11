using Codice.CM.SEIDInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace MyBT
{
	public static class BTGraphNodeFactory
	{
		private static Dictionary<Type, Type> _nodeInfoToGraphNodeMap = new Dictionary<Type, Type>();

		public static Node CreateDefaultGraphNode(
			Type graphInfoType
			, GraphBlackboard blackboard
			, Vector2 pos
			, Func<Type, IBTData> TaskCtor
			, BTGraphView graphView)
		{
			var isTaskNode = !typeof(BTCompositeAsset).IsAssignableFrom(graphInfoType);
			var asset = TaskCtor(graphInfoType) as BTAsset;
			asset._graphdata = new BTGraphAssetData(pos, graphInfoType.Name, "");
			var initP = isTaskNode
				? new BTGraphInitParamsNodeLeaf(asset, pos, blackboard)
				: new BTGraphInitParamsNode() { task = asset, name = asset._graphdata.Name, pos = pos, blackboard = blackboard, icon = BTGlobalSettings.Instance.GetIcon(graphInfoType) };
			initP.OpenServiceSearchWindow = graphView.OpenServiceSearchWnd;
			initP.OpenDecoSearchWindow = graphView.OpenDecoSearchWnd;

			var ctorParams = new object[] { initP };

			if (!_nodeInfoToGraphNodeMap.TryGetValue(graphInfoType, out var graphNodeType))
			{
				Debug.Log($"graphInfoType:{graphInfoType}  is null？{graphInfoType == null}");
				graphNodeType = isTaskNode
					? typeof(BTGraphNodeLeaf<>).MakeGenericType(graphInfoType)
					: typeof(BTGraphNodeComposite<>).MakeGenericType(graphInfoType);
				_nodeInfoToGraphNodeMap.Add(graphInfoType, graphNodeType);
			}

			var node = Activator.CreateInstance(graphNodeType, ctorParams);
			return node as Node;
		}

		public static BTGraphNodeBase CreateGraphNode(BTNodeType nodeType, BTGraphInitParamsNode initParams)
		{
			switch (nodeType)
			{
				case BTNodeType.Root:
					return new BTGraphNode<BTGraphRoot>(initParams);
				case BTNodeType.Sequencer:
					return new BTGraphNode<BTGraphSequencer>(initParams);
				case BTNodeType.Selector:
					return new BTGraphNode<BTGraphSelector>(initParams);
				case BTNodeType.Parallel:
					return new BTGraphNode<BTGraphParallel>(initParams);
				default:
					return new BTGraphNode<BTGraphRoot>(initParams);
			}
		}

		public static BTGraphNodeBase CreateGraphNodeLeaf(BTGraphInitParamsNodeLeaf initParams)
		{
			var graphNodeleafType = typeof(BTGraphNodeLeaf<>).MakeGenericType(initParams.task.GetType());
			return Activator.CreateInstance(graphNodeleafType, new object[] { initParams }) as BTGraphNodeBase;
		}

		public static IBTGraphNodeInfo CreateNodeInfo<T>() where T : BTCompositeAsset
		{
			var type = typeof(T);
			if (type == typeof(BTSelectAsset)) return new BTGraphSelector();
			if (type == typeof(BTSequencerAsset)) return new BTGraphSequencer();
			if (type == typeof(BTParallerAsset)) return new BTGraphParallel();
			return new BTGraphRoot();
		}
	}
}
