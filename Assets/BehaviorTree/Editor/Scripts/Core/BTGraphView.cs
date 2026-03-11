using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor.Experimental.GraphView;
using UnityEditor;
using UnityEngine.UIElements;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;
using Codice.CM.WorkspaceServer.DataStore;

namespace MyBT
{
	public class BTGraphView : BTAbstractGraphView
	{
		private readonly Vector2 DEFAULT_ROOT_SPAWN_POS = new Vector2(400f, 480f);
		private readonly Rect NODE_INFO_RECT = new Rect(10, 30, 320, 560);
		private readonly Rect BB_RECT = new Rect(10, 30 + 560 + 10, 320, 400);
		private readonly Rect SETTINGS_RECT = new Rect(10f, 30f, 400f, 400f);

		private SerializedObject _serializedGraphDesign;
		private readonly GraphBlackboard _blackboard;
		private readonly BTSubWndGraphDetails _nodeDetails;
		private BTSubWndGraphSettings _graphSettingsWnd;
		private readonly BTDecoratorSearchWindow _decoSearchWnd;
		private readonly BTServiceSearchWindow _serviceSearchWnd;
		private BTVisualDebugger _debugger;
		private BBVisualDebugger _BBDebugger;
		//private List<BTGraphNodeBase> _graphNodes;
		// public static Action<string> OnNodeSelected { get; set; }
		public static Action<ElementSelectParams> OnNewElementSelected { get; set; }
		// public Action OnNodeDeleted { get; set; }

		public BTRootAsset GraphDesign => _serializedGraphDesign.targetObject as BTRootAsset;

		public BTGraphNodeBase mainNode;
		public List<BTGraphNodeBase> unlinkNodes = new List<BTGraphNodeBase>();

		public BTGraphView(BTRootAsset designContainer) : base()
		{
			//this.GraphDesign = designContainer;
			Debug.Log($"{nameof(designContainer)} is null? {designContainer == null}");
			_blackboard = CreateBlackboard(this, designContainer.Blackboard, designContainer.Blackboard, "Shared Variables", BB_RECT);
			Add(_blackboard);
			_nodeDetails = new BTSubWndGraphDetails(NODE_INFO_RECT);
			Add(_nodeDetails);
			Init(designContainer);
			_decoSearchWnd = CreateAttacherSearchWindow<BTDecoratorSearchWindow>();
			_serviceSearchWnd = CreateAttacherSearchWindow<BTServiceSearchWindow>();

			graphViewChanged += OnGraphViewChanged;
			OnNewElementSelected += HandleNewElementSelected;

			BTEditorWindow.OnClose += () =>
			{
				OnNewElementSelected = null;
			};
		}

		public BTGraphNodeBase CreateGraphNode(BTAsset nodeData, bool isroot = false)
		{
			var type = GetNodeType(nodeData);
			if (isroot) type = BTNodeType.Root;
			var initParams = new BTGraphInitParamsNode()
			{
				pos = nodeData._graphdata.Position,
				blackboard = _blackboard,
				task = nodeData,
				name = nodeData._graphdata.Name,
				desc = nodeData._graphdata.Description,
				icon = BTGlobalSettings.Instance.GetIcon(GetCompositeGraphNodeType(type)),
				OpenDecoSearchWindow = OpenDecoSearchWnd,
				OpenServiceSearchWindow = OpenServiceSearchWnd
			};
			var node = BTGraphNodeFactory.CreateGraphNode(type, initParams);
			return node;
		}
		BTNodeType GetNodeType(IBTData data)
		{
			if (data is BTSelectAsset) return BTNodeType.Selector;
			if (data is BTSequencerAsset) return BTNodeType.Sequencer;
			if (data is BTParallerAsset) return BTNodeType.Parallel;
			return BTNodeType.Leaf;
		}
		public Type GetCompositeGraphNodeType(BTNodeType nodeType)
		{
			switch (nodeType)
			{
				case BTNodeType.Root:
					return typeof(BTGraphRoot);
				case BTNodeType.Selector:
					return typeof(BTGraphSelector);
				case BTNodeType.Sequencer:
					return typeof(BTGraphSequencer);
				case BTNodeType.Parallel:
					return typeof(BTGraphParallel);
				case BTNodeType.Leaf:
				default:
					return typeof(BTGraphRoot);
			}
		}

		public BTGraphNodeBase CreateGraphNodeLeaf(BTAsset taskData, bool isroot = false)
		{
			var initParams = new BTGraphInitParamsNodeLeaf()
			{
				task = taskData,
				pos = taskData._graphdata.Position,
				blackboard = _blackboard,
				name = taskData._graphdata.Name,
				desc = taskData._graphdata.Description,
				//guid = taskData._graphdata.Guid,
				icon = BTGlobalSettings.Instance.GetIcon(taskData.GetType()),
				OpenDecoSearchWindow = OpenDecoSearchWnd,
				OpenServiceSearchWindow = OpenServiceSearchWnd
			};

			var node = BTGraphNodeFactory.CreateGraphNodeLeaf(initParams);
			return node;
		}

		public BTGraphNodeBase CreateNode(BTAsset data, bool isroot = false)
		{
			bool isTaskNode = !(data is BTCompositeAsset);
			var result = isTaskNode
					? CreateGraphNodeLeaf(data)
					: CreateGraphNode(data, isroot);
			result.InitAttacher(data);
			return result;
		}

		public void Init(BTRootAsset designContainer)
		{
			_serializedGraphDesign = new SerializedObject(designContainer);

			if (designContainer._unlinkAsset == null) designContainer._unlinkAsset = new List<BTAsset>();

			var initParams = new BTGraphInitParamsNode() { pos = DEFAULT_ROOT_SPAWN_POS, blackboard = _blackboard };
			var root = BTGraphNodeFactory.CreateGraphNode(BTNodeType.Root, initParams);
			AddElement(root);

			if (designContainer._mainAsset != null)
			{
				mainNode = CreateNodeInherit(designContainer._mainAsset);
				var edge = (mainNode.inputContainer[0] as Port).ConnectTo(root.outputContainer[0] as Port);
				AddElement(edge);
			}

			foreach (var item in designContainer._unlinkAsset)
			{
				var node = CreateNodeInherit(item);
				unlinkNodes.Add(node);
				node.unlink = true;
			}

			BTGraphNodeBase.AttacherDeleted -= OnAttacherDelete;
			BTGraphNodeBase.AttacherDeleted += OnAttacherDelete;
		}

		BTGraphNodeBase CreateNodeInherit(BTAsset asset, bool isroot = false)
		{
			var nowNode = CreateNode(asset, isroot);
			AddElement(nowNode);
			var stack = new Stack<BTGraphNodeBase>();
			stack.Push(nowNode);
			while (stack.Count > 0)
			{
				var node = stack.Pop();
				var composite = node.Asset as BTCompositeAsset;
				if (composite == null || composite._children == null) continue;

				for (int i = 0; i < composite._children.Count; i++)
				{
					var item = composite._children[i];
					var childNode = CreateNode(item);
					AddElement(childNode);
					node.ChildNodes.Add(childNode);
					childNode.Parent = node;
					var edge = (childNode.inputContainer[0] as Port).ConnectTo(node.outputContainer[0] as Port);
					AddElement(edge);
					stack.Push(childNode);
				}
			}
			return nowNode;
		}

		private void OnAttacherDelete(BTGraphNodeAttacher attacher, Action onSuccessCallback)
		{
			Debug.Log($"OnAttacherDelete name:{attacher.Name}  parent name:{attacher.parentNode.NodeName}");
			attacher.parentNode.Asset.DelAttacher(attacher._task);
			onSuccessCallback();
			//_serializedGraphDesign.Update();
			EditorCommon.ForceUpdate(_serializedGraphDesign);
		}



		private T CreateAttacherSearchWindow<T>() where T : BTSearchWindowBase
		{
			var wnd = ScriptableObject.CreateInstance<T>();
			wnd.Init();
			return wnd;
		}

		public void OpenDecoSearchWnd(IBTGraphNode nodeFrom, Vector2 pos, Action<BTGraphInitParamsAttacher> onEntrySelectCb)
		{
			OpenAttacherSearchWnd(_decoSearchWnd, nodeFrom, pos, onEntrySelectCb);
		}

		public void OpenServiceSearchWnd(IBTGraphNode nodeFrom, Vector2 pos, Action<BTGraphInitParamsAttacher> onEntrySelectCb)
		{
			OpenAttacherSearchWnd(_serviceSearchWnd, nodeFrom, pos, onEntrySelectCb);
		}

		private void OpenAttacherSearchWnd<T>(
			T window,
			IBTGraphNode nodeFrom,
			Vector2 pos,
			Action<BTGraphInitParamsAttacher> onEntrySelectCb)
			where T : BTSearchWindowBase
		{
			window.OnEntrySelected = (type, pos) =>
			{
				IBTData attacherSO = GraphDesign.TaskCtor(type);
				var deco = attacherSO as BTDecoratorAsset;
				var serv = attacherSO as BTServiceAsset;
				var name = attacherSO.GetType().Name;
				if (deco != null) { deco.Name = name; }
				else if (serv != null) { serv.Name = name; }
				var initParams = new BTGraphInitParamsAttacher()
				{
					parentNode = nodeFrom as BTGraphNodeBase,
					icon = BTGlobalSettings.Instance.GetIcon(type),
					task = attacherSO,
					name = name,
				};

				onEntrySelectCb(initParams);

				//if (BTGlobalSettings.Instance.PlaygroundMode)
				//{
				//	return;
				//}

				var parentnode = nodeFrom as BTGraphNodeBase;
				if (deco != null) { parentnode.Asset.AddDeco(deco); }
				else if (serv != null) { parentnode.Asset.AddServ(serv); }
				EditorCommon.ForceUpdate(_serializedGraphDesign);
			};

			var directLocal = this.WorldToLocal(pos);
			var gridScale = contentViewContainer.transform.scale;
			var width = 100;
			var toPos = directLocal + width * Vector2.right * gridScale.x;
			SearchWindow.Open(new SearchWindowContext(toPos), window);
		}

		public void AttachVisualDebugger(BTDrive scheduler)
		{
			_debugger = new BTVisualDebugger(scheduler, mainNode);
			_BBDebugger = new BBVisualDebugger(scheduler, _blackboard);
		}


		private void HandleNewElementSelected(ElementSelectParams nodeSelectParams)
		{
			//Debug.Log(nodeSelectParams.target.GetType().Name);
			if (nodeSelectParams.target is BTGraphNodeAttacher attacher)
			{
				OnSelectedAttacher(nodeSelectParams, attacher);
				return;
			}

			OnSelectedNode(nodeSelectParams);
		}

		private void OnSelectedNode(ElementSelectParams elementSelectParams)
		{
			bool isMultiSelect = selection.Count > 1;
			if (isMultiSelect || typeof(BTAsset).IsAssignableFrom(selection[0].GetType()))
			{
				return;
			}

			BTGraphNodeBase selectedElement = selection[0] as BTGraphNodeBase;
			//var propName = FindPropNameAttacher(elementSelectParams.Task, at => at == elementSelectParams.Task, selectedElement.unlink, _serializedGraphDesign);
			if (selectedElement.Asset == null) { _nodeDetails.ShowNull(); return; }
			Debug.Log($"OnSelectedNode  asset type:{selectedElement.Asset.GetType().Name}");
			var serializedTask = new SerializedObject(selectedElement.Asset);
			var serializedGraphdata = serializedTask.FindProperty("_graphdata");
			var propName = serializedGraphdata.FindPropertyRelative("_name");
			if (propName == null)
			{
				return;
			}

			_nodeDetails.ShowNodeInfo(propName, newName => { selectedElement.Rename(newName); });
			//_nodeDetails.ShowNodeDes(serializedGraphdata.FindPropertyRelative("_description"), newDesc => { selectedElement.Rename(newDesc); });

			if (elementSelectParams.Task != null)
			{
				_nodeDetails.DrawTaskProp(serializedTask, _blackboard);
			}
			else
			{
				_nodeDetails.ClearTaskPropsContent();
			}
		}


		SerializedProperty FindPropNameAttacher(IBTData atData, Func<BTAsset, bool> checkAsset, bool isUnlink, SerializedObject graphDesign)
		{
			bool isDecorator = atData is BTDecoratorAsset;
			bool isService = atData is BTServiceAsset;
			if (isUnlink)
			{
				SerializedProperty unlinkAssetList = graphDesign.FindProperty("_unlinkAsset");
				foreach (SerializedProperty item in unlinkAssetList)
				{
					BTAsset at = item.objectReferenceValue as BTAsset;
					if (checkAsset(at)) return item.FindPropertyRelative("_graphdata").FindPropertyRelative("_name");
				}
				return null;
			}

			Stack<SerializedProperty> findStack = new Stack<SerializedProperty>();
			SerializedProperty mainAsset = graphDesign.FindProperty("_mainAsset");
			findStack.Push(mainAsset);
			while (findStack.Count > 0)
			{
				var prop = findStack.Pop();
				BTAsset asset = prop.objectReferenceValue as BTAsset;
				if (checkAsset(asset)) { return prop.FindPropertyRelative("_graphdata").FindPropertyRelative("_name"); }
				if (asset is BTCompositeAsset)
				{
					var childs = prop.FindPropertyRelative("_children");
					if (childs == null) continue;
					foreach (SerializedProperty item in childs) findStack.Push(item);
				}
			}
			return null;
		}

		private void OnSelectedAttacher(ElementSelectParams elementSelectParams, BTGraphNodeAttacher attacher)
		{
			Debug.Log("OnSelectedAttacher");
			//(SerializedProperty propName, string decorateeGuid) = FindPropNameAndDecorateeGuid(elementSelectParams.Guid, _serializedGraphDesign);
			//BTGraphNodeBase decorateeNode = _graphNodes.Find(node => node.Asset == decorateeGuid);
			//Debug.Log($"guid:{elementSelectParams?.Guid}  find fail:{decorateeNode == null}   decorateeGuid:{decorateeGuid}");
			//Debug.Log(string.Join("\n", _graphNodes.Select(it => $"{it.name}:{it.Guid}")));

			//bool isDecorator = attacher._task is BTDecoratorAsset;
			//bool isService = attacher._task is BTServiceAsset;
			//var serializedTask = new SerializedObject(attacher._task as ScriptableObject);
			//var propName = serializedTask.FindProperty("_graphdata").FindPropertyRelative("_name");
			//var propName = FindPropNameAttacher(attacher._task, asset =>
			//{
			//	if (isDecorator && asset._decorators.Contains(attacher._task)) return true;
			//	if (isService && asset._services.Contains(attacher._task)) return true;
			//	return false;
			//}, attacher.parentNode.unlink, _serializedGraphDesign);

			//BTGraphNodeBase decorateeNode = attacher.parentNode;
			//_nodeDetails.ShowNodeInfo(propName, newName => attacher.Rename(newName));

			var assetScriptObject = attacher._task as ScriptableObject;
			var serializedTask = new SerializedObject(assetScriptObject);
			var serializedName = serializedTask.FindProperty("Name");
			_nodeDetails.ShowNodeInfo(serializedName, newName => attacher.Rename(newName));
			_nodeDetails.DrawTaskProp(serializedTask, _blackboard);
		}

		private GraphBlackboard CreateBlackboard(
			BTGraphView graphView,
			Blackboard blackboard,
			ScriptableObject BBContainer,
			string title,
			Rect rect)
		{
			var graphBlackboard = new GraphBlackboard(blackboard, BBContainer, graphView) { title = title, scrollable = true };
			graphBlackboard.SetPosition(rect);
			return graphBlackboard;
		}

		private GraphViewChange OnGraphViewChanged(GraphViewChange graphViewChange)
		{
			Action<List<GraphElement>> OnElementsRemoved = elementsToRemove =>
			{
				if (elementsToRemove == null)
				{
					return;
				}

				foreach (var element in elementsToRemove)
				{
					if (element is BTGraphNodeBase node)
					{
						if (node.ChildNodes != null)
						{
							foreach (var child in node.ChildNodes)
							{
								var cn = child as BTGraphNodeBase;
								cn.unlink = true;
								unlinkNodes.Add(cn);
							}
						}
						node.OnDelete(GraphDesign);
						if (node.unlink) { unlinkNodes.Remove(node); node.unlink = false; }
						EditorCommon.ForceUpdate(_serializedGraphDesign);
					}
					else if (element is Edge edge)
					{
						var parent = edge.output.node as BTGraphNodeBase;
						var child = edge.input.node as BTGraphNodeBase;
						parent.ChildNodes.Remove(child);
						if (parent.Asset == null) { GraphDesign._mainAsset = null; }
						else (parent.Asset as BTCompositeAsset)._children.Remove(child.Asset);
						child.Parent = null;
						//child.Asset._parent = null;
						child.unlink = true;
						GraphDesign._unlinkAsset.Add(child.Asset);
						unlinkNodes.Add(child);
					}
				}
			};

			Action<List<GraphElement>> OnElementsMoved = movedElements =>
			{
				if (movedElements == null)
				{
					return;
				}

				for (int i = 0; i < movedElements.Count; i++)
				{
					GraphElement element = movedElements[i];

					if (element is Node)
					{
						var node = (element as IBTGraphNode);
						node.OnMove(GraphDesign, graphViewChange.moveDelta);
					}
				}
			};

			Action<List<Edge>> OnEdgesCreated = edgesToCreate =>
			{
				if (edgesToCreate == null)
				{
					return;
				}

				for (int i = 0; i < edgesToCreate.Count; i++)
				{
					var inputNode = edgesToCreate[i].output.node as BTGraphNodeBase;
					var outputNode = edgesToCreate[i].input.node as BTGraphNodeBase;
					outputNode.OnConnect(GraphDesign, inputNode);
					if (outputNode.unlink) { unlinkNodes.Remove(outputNode); outputNode.unlink = false; }
				}
			};

			OnElementsRemoved(graphViewChange.elementsToRemove);
			OnElementsMoved(graphViewChange.movedElements);
			OnEdgesCreated(graphViewChange.edgesToCreate);

			return graphViewChange;
		}

		public void AddNode(Node node, Vector2 pos)
		{
			AddElement(node);
			var convertedNode = node as BTGraphNodeBase;
			// var orderLb = new BTGraphOrderLabel(node as BTGraphNodeBase, 0);
			// AddElement(orderLb);
			// orderLb.visible = false;
			// var attacher = new Attacher(orderLb, node, SpriteAlignment.TopRight);
			// attacher.distance = -13.0f;
			// attacher.Reattach();

			//_graphNodes?.Add(convertedNode);
			if (convertedNode.Parent == null) { unlinkNodes.Add(convertedNode); convertedNode.unlink = true; }
			convertedNode.OnCreate(GraphDesign, pos);
			Debug.Log($"add node name:{convertedNode.NodeName}");
			//_serializedGraphDesign.Update();
			EditorCommon.ForceUpdate(_serializedGraphDesign);
		}

		public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
		{
			var compatiblePorts = new System.Collections.Generic.List<Port>();

			ports.ForEach(port =>
			{
				if (startPort.node != port.node && startPort != port)
				{
					compatiblePorts.Add(port);
				}
			});

			return compatiblePorts;
		}

		public override UnityEditor.Experimental.GraphView.Blackboard GetBlackboard() => _blackboard;

		public void OpenGraphSettingsWnd()
		{
			if (_graphSettingsWnd == null)
			{
				(float width, float height) = (SETTINGS_RECT.width, SETTINGS_RECT.height);
				(float x, float y) = (contentRect.width - width - SETTINGS_RECT.x, SETTINGS_RECT.y);

				_graphSettingsWnd = new BTSubWndGraphSettings(
					BTGlobalSettings.Instance.NodeIconSettingsAsset,
					() => RemoveElement(_graphSettingsWnd),
					new Rect(x, y, width, height));
			}

			_graphSettingsWnd.Open();
			Add(_graphSettingsWnd);
		}

		public void CleanUp()
		{
			BTGraphNodeBase.AttacherDeleted -= OnAttacherDelete;
			_debugger?.CleanUp();
			_BBDebugger?.CleanUp();
		}

		public void SetDetailsSubWndVisible(bool value) => _nodeDetails.visible = value;
	}



	public class BTGraphInitParamsNode
	{
		public BTAsset task;
		public Vector2 pos;
		public GraphBlackboard blackboard;
		public string name = "";
		public string desc = "";
		public string guid = "";
		public Texture2D icon = null;
		public Action<IBTGraphNode, Vector2, Action<BTGraphInitParamsAttacher>> OpenDecoSearchWindow;
		public Action<IBTGraphNode, Vector2, Action<BTGraphInitParamsAttacher>> OpenServiceSearchWindow;
	}

	public class BTGraphInitParamsNodeLeaf : BTGraphInitParamsNode
	{
		public BTGraphInitParamsNodeLeaf()
		{ }

		public BTGraphInitParamsNodeLeaf(BTAsset task, UnityEngine.Vector2 pos, GraphBlackboard blackboard)
		{
			this.task = task;
			this.pos = pos;
			this.blackboard = blackboard;
			this.name = task._graphdata.Name;
			this.icon = BTGlobalSettings.Instance.GetIcon(task.GetType());
		}
	}
}

