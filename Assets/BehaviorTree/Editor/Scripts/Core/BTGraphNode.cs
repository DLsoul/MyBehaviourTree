
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor.Experimental.GraphView;
using UnityEditor;
using UnityEngine.UIElements;
using UnityEngine;
using System.Collections.Specialized;
using MyTool;

namespace MyBT
{
	public class BTGraphNode<T> : BTGraphNodeBase where T : IBTGraphNodeInfo, new()
	{
		private static Vector2 DEFAULT_NODE_SIZE = new Vector2(800f, 400f);

		private readonly BTGraphNodeContent _mainContent;
		protected T _nodeAction;
		protected string _description;

		protected override bool AreAttachersAllowed => _nodeAction.NodeType != BTNodeType.Root;

		protected override string MainContentStyleClassName => "composite";

		public override string NodeName => _mainContent.Title;

		public BTGraphNode(BTGraphInitParamsNode initParams) : base()
		{
			styleSheets.Add(StylesheetUtils.Load("BTGraphNode"));
			AddToClassList("bold-text");
			mainContainer.style.minWidth = 100;

			_nodeAction = new T();
			_description = initParams.desc;
			//_guid = string.IsNullOrEmpty(initParams.guid) ? System.Guid.NewGuid().ToString() : initParams.guid;
			asset = initParams.task;
			CreatePorts(inputContainer, outputContainer, _nodeAction.Capacity.In, _nodeAction.Capacity.Out);

			titleContainer.Clear();
			titleContainer.styleSheets.Add(StylesheetUtils.Load("BTGraphNodeContainer"));
			_mainContent = new BTGraphNodeContent(string.IsNullOrEmpty(initParams.name) ? _nodeAction.Name : initParams.name, initParams.icon, MainContentStyleClassName);
			titleContainer.Add(_mainContent);

			var pos = initParams.pos;
			SetPosition(new Rect(pos, DEFAULT_NODE_SIZE));
			x = Mathf.FloorToInt(pos.x);
			y = Mathf.FloorToInt(pos.y);

			OpenDecoSearchWnd = initParams.OpenDecoSearchWindow;
			OpenServiceSearchWnd = initParams.OpenServiceSearchWindow;

			if (_nodeAction.NodeType == BTNodeType.Root)
			{
				capabilities &= ~Capabilities.Movable;
				capabilities &= ~Capabilities.Deletable;
			}
		}


		public override void OnSelected()
		{
			BTGraphView.OnNewElementSelected?.Invoke(new ElementSelectParams()
			{
				target = this,
				Name = NodeName,
				Desc = _description,
				Task = Asset
			});
			base.OnSelected();
		}

		public override void OnUnselected()
		{
			BTGraphNodeAttacher.OnNodeUnselected(this);
			base.OnUnselected();
		}

		private void CreatePorts(
			VisualElement inputContainer, VisualElement outputContainer,
			BTPortCapacity inCapacity, BTPortCapacity outCapacity)
		{
			if (inCapacity != BTPortCapacity.None)
			{
				CreateInputPort(inputContainer, string.Empty);
			}

			if (outCapacity != BTPortCapacity.None)
			{
				CreateOutputPort(outputContainer, string.Empty,
					outCapacity == BTPortCapacity.Single ? Port.Capacity.Single : Port.Capacity.Multi);
			}
		}

		private Port CreateInputPort(VisualElement inputContainer, string name = "In")
		{
			var port = CreatePort(Direction.Input);
			port.portName = name;
			inputContainer.Add(port);

			RefreshExpandedState();
			RefreshPorts();

			return port;
		}

		private Port CreateOutputPort(VisualElement outputContainer, string name = "Out", Port.Capacity capacity = Port.Capacity.Single)
		{
			var port = CreatePort(Direction.Output, capacity);
			port.portName = name;
			outputContainer.Add(port);

			RefreshExpandedState();
			RefreshPorts();

			return port;
		}

		private Port CreatePort(Direction direction, Port.Capacity capacity = Port.Capacity.Single)
		{
			return InstantiatePort(Orientation.Horizontal, direction, capacity, typeof(float));
		}

		public override void OnCreate(BTRootAsset graphDesign, Vector2 position)
		{
			asset._graphdata.Position = position;
			var parent = GetParentNode(inputContainer);
			if (parent == null)
			{
				graphDesign._unlinkAsset.Add(asset);
				return;
			}
			int tarIdx = CollectionUtility.FindInsertIdxFromSortedList(parent.ChildNodes, this, (a, b) => a.Asset._graphdata.Position.y.CompareTo(b.Asset._graphdata.Position.y));
			if (tarIdx >= parent.ChildNodes.Count) { parent.ChildNodes.Add(this); }
			else { parent.ChildNodes.Insert(tarIdx, this); }
			Parent = parent;
			var parentAsset = parent.Asset as BTCompositeAsset;
			if (parentAsset == null) { graphDesign._mainAsset = asset; return; }
			if (tarIdx >= parentAsset._children.Count) { parentAsset._children.Add(asset); }
			else { parentAsset._children.Insert(tarIdx, asset); }
			//asset._parent = parentAsset;
		}

		protected IBTGraphNode GetParentNode(VisualElement inputContainer)
		{
			if (inputContainer.childCount == 0)
			{
				return null;
			}

			var inputPort = inputContainer[0] as Port;

			if (!inputPort.connected)
			{
				return null;
			}

			var parentNode = inputPort.connections.First(edge => edge.output != inputPort).output.node;
			return (parentNode as IBTGraphNode);
		}

		public override void OnDelete(BTRootAsset designContainer)
		{
			if (Parent != null)
			{
				Parent.ChildNodes.Remove(this);
				if (Parent.Asset == null) { designContainer._mainAsset = null; }
				else (Parent.Asset as BTCompositeAsset)._children.Remove(asset);
			}
			if (unlink) designContainer._unlinkAsset.Remove(Asset);

			if (Asset is BTCompositeAsset composite && composite._children != null)
			{
				foreach (var child in composite._children) designContainer._unlinkAsset.Add(child);
			}
			Debug.Log($"delete node:{asset.name}");
			UnityEditor.AssetDatabase.RemoveObjectFromAsset(Asset);

		}

		public override void OnMove(BTRootAsset designContainer, Vector2 moveDelta)
		{
			//Debug.Log($"{asset._graphdata.Name} last pos:{asset._graphdata.Position}  cur pos:{GetPosition().position}");
			var tarPos = GetPosition().position;
			int compVal = asset._graphdata.Position.y.CompareTo(tarPos.y);
			asset._graphdata.Position = tarPos;
			if (Parent == null || Parent.Asset == null) return;
			if (compVal == 0) return;
			Func<IBTGraphNode, IBTGraphNode, bool> check = (a, b) => a.Asset._graphdata.Position.y <= b.Asset._graphdata.Position.y;
			var list = Parent.ChildNodes;
			CollectionUtility.ReinsertItemtToSortedList(list, this, compVal, check);

			Func<BTAsset, BTAsset, bool> checkAsset = (a, b) => a._graphdata.Position.y <= b._graphdata.Position.y;
			var listAsset = (Parent.Asset as BTCompositeAsset)._children;
			CollectionUtility.ReinsertItemtToSortedList(listAsset, this.asset, compVal, checkAsset);
		}

		public override void OnConnect(BTRootAsset designContainer, IBTGraphNode parent)
		{
			if (Parent != null)
			{
				Parent.ChildNodes.Remove(this);
				if (Parent.Asset == null) { designContainer._mainAsset = null; }
				else (Parent.Asset as BTCompositeAsset)?._children.Remove(asset);
			}
			if (unlink) { designContainer._unlinkAsset.Remove(asset); }
			Parent = parent;
			int tarIdx = CollectionUtility.FindInsertIdxFromSortedList(parent.ChildNodes, this, (a, b) => a.Asset._graphdata.Position.y.CompareTo(b.Asset._graphdata.Position.y));
			if (tarIdx >= parent.ChildNodes.Count) { parent.ChildNodes.Add(this); }
			else { parent.ChildNodes.Insert(tarIdx, this); }
			if (Parent.Asset == null) { designContainer._mainAsset = asset; return; }

			var composite = Parent.Asset as BTCompositeAsset;
			if (composite._children == null) composite._children = new List<BTAsset>();
			if (tarIdx >= composite._children.Count) { composite._children.Add(asset); }
			else { composite._children.Insert(tarIdx, asset); }
		}

		public override void Rename(string name)
		{
			_mainContent.Rename(name);
		}
	}

	public static class EditorCommon
	{
		public static void ForceUpdate(SerializedObject seria)
		{
			seria.Update();
			//EditorUtility.SetDirty(seria.targetObject);
			//AssetDatabase.SaveAssetIfDirty(seria.targetObject);
			//AssetDatabase.Refresh();
		}
	}
}
