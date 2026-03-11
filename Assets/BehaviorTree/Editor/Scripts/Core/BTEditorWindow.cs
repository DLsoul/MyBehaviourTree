using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using UnityEngine;

namespace MyBT
{
	public class BTEditorWindow : GraphViewEditorWindow
	{
		//[SerializeField]
		//private GameObject _BTGameObj = null;
		//private BTRoot _inspectedBT;

		private BTGraphView _graphView;
		private BTNodeSearchWindow _searchWindow;
		private Toolbar _toolbar;
		private BTRootAsset _graphDesign;
		private BTDrive _bTScheduler;
		public RuntimeBlackboard _runBlackboard;
		public GameObject _BTGameObj;
		public bool isRuntimeState { get; private set; }

		public static System.Action OnClose { get; set; }
		private static BTEditorWindow window;
		public static BTEditorWindow Ins { get => window; }
		public static void Init(BTRoot behaviorTree)
		{
			Init(behaviorTree.Asset, behaviorTree.Blackboard, behaviorTree.Drive, null);
		}

		public static void Init(BTRootAsset design)
		{
			window?.Close();

			window = GetWindow<BTEditorWindow>("Behavior Tree");
			window._runBlackboard = null;
			window._BTGameObj = null;
			window._bTScheduler = null;
			window._graphDesign = design;
			window.isRuntimeState = false;
			window.OnCreateGUI();
		}

		public static void Init(BTRootAsset design, RuntimeBlackboard bb, BTDrive drive, GameObject obj)
		{
			window?.Close();

			window = GetWindow<BTEditorWindow>("Behavior Tree");
			window._BTGameObj = obj;
			window._graphDesign = design;
			window._bTScheduler = drive;
			window.isRuntimeState = true;
			window._runBlackboard = bb;
			window.OnCreateGUI();
		}


		private void CreateGUI()
		{
		}

		void OnCreateGUI()
		{
			//if (isRuntimeState)
			//{
			//	if (_BTGameObj == null)
			//	{
			//		return;
			//	}

			//	if (!_BTGameObj.TryGetComponent<BehaviorTree>(out _inspectedBT))
			//	{
			//		Debug.LogError($"No BehaviorTree script attached on GameObject {_BTGameObj.name}");
			//		return;
			//	}
			//}
			EditorApplication.playModeStateChanged += OnEditorPlaymodeChange;
			_graphView = CreateGraphView(_graphDesign, _bTScheduler);
			_searchWindow = CreateNodeSearchWindow(_graphView);
			_toolbar = CreateToolbar(_graphView);

			rootVisualElement.Add(_graphView);
			rootVisualElement.Add(_toolbar);

			Repaint();
		}

		private BTGraphView CreateGraphView(BTRootAsset designContainer, BTDrive scheduler)
		{
			var graphView = new BTGraphView(designContainer);

			if (isRuntimeState && EditorApplication.isPlaying && !EditorApplication.isPaused)
			{
				graphView.AttachVisualDebugger(scheduler);
			}

			graphView.StretchToParentSize();
			return graphView;
		}

		void OnEditorPlaymodeChange(PlayModeStateChange mode)
		{

		}
		private Toolbar CreateToolbar(BTGraphView graphView)
		{
			var toolbar = new Toolbar();

			var saveBtn = new Button(() =>
			{
				_graphDesign.Save();
			})
			{ text = "Save" };

			var cleanupBtn = new Button(() =>
			{
				_graphDesign.Cleanup();
			})
			{ text = "Cleanup" };

			var settingsBtn = new Button(() =>
			{
				_graphView.OpenGraphSettingsWnd();
			})
			{ text = "Settings" };

			var detailsToggle = new Toggle() { text = "Details", value = true };
			detailsToggle.RegisterValueChangedCallback(evt => graphView.SetDetailsSubWndVisible(evt.newValue));

			var blackboardToggle = new Toggle() { text = "Blackboard", value = true };
			blackboardToggle.RegisterValueChangedCallback(evt => graphView.GetBlackboard().visible = evt.newValue);

			var playgroundModeToggle = new Toggle() { text = "Playground Mode", value = BTGlobalSettings.Instance.PlaygroundMode };
			playgroundModeToggle.RegisterValueChangedCallback(evt => BTGlobalSettings.Instance.PlaygroundMode = evt.newValue);

			toolbar.Add(saveBtn);
			toolbar.Add(cleanupBtn);
			toolbar.Add(settingsBtn);
			toolbar.Add(detailsToggle);
			toolbar.Add(blackboardToggle);
			toolbar.Add(playgroundModeToggle);

			return toolbar;
		}

		private BTNodeSearchWindow CreateNodeSearchWindow(BTGraphView graphView)
		{
			var window = ScriptableObject.CreateInstance<BTNodeSearchWindow>();
			graphView.nodeCreationRequest += context => SearchWindow.Open(new SearchWindowContext(context.screenMousePosition), window);

			window.Init((nodeType, pos) =>
			{
				var gridTrans = graphView.contentViewContainer.transform;
				Vector2 gridOffset = gridTrans.position;
				Vector2 worldMousePos = (rootVisualElement.ChangeCoordinatesTo(rootVisualElement.parent, pos - position.position) - gridOffset) / gridTrans.scale.x;
				Vector2 localMousePos = graphView.WorldToLocal(worldMousePos);
				Node node = BTGraphNodeFactory.CreateDefaultGraphNode(
					nodeType,
					_graphView.GetBlackboard() as GraphBlackboard,
					localMousePos,
					graphView.GraphDesign.TaskCtor,
					graphView);

				graphView.AddNode(node, localMousePos);
			});

			return window;
		}

		private void OnDisable()
		{
			OnClose?.Invoke();

			if (OnClose != null)
			{
				foreach (var listener in OnClose.GetInvocationList())
				{
					OnClose -= (System.Action)listener;
				}
			}

			if (_graphView != null)
			{
				_graphView.CleanUp();
				rootVisualElement.Remove(_graphView);
			}

			if (_toolbar != null)
			{
				rootVisualElement.Remove(_toolbar);
			}

			_bTScheduler = null;
			_runBlackboard = null;
			_BTGameObj = null;
			isRuntimeState = false;
		}
	}
}
