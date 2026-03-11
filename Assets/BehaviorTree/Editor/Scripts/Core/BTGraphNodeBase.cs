
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.UIElements;
using UnityEngine;
using UnityEditor.Experimental.GraphView;
using UnityEditor;

namespace MyBT
{
	public abstract class BTGraphNodeBase : Node, IBTGraphNode, IBTOrderable, IInteractable
	{
		protected BTAsset asset;
		private List<BTGraphNodeAttacher> _attachers;
		protected List<BTGraphNodeAttacher> Attachers
		{
			get
			{
				if (_attachers == null)
				{
					_attachers = new List<BTGraphNodeAttacher>();
				}

				return _attachers;
			}
		}
		private BTGraphNodeAttacher _hoveredAttacher;

		protected abstract string MainContentStyleClassName { get; }

		public BTAsset Asset { get => asset; set => asset = value; }
		public virtual IBTGraphNode Parent { get; set; }
		public virtual List<IBTGraphNode> ChildNodes { get; set; } = new List<IBTGraphNode>();
		public abstract string NodeName { get; }
		public int OrderValue { get; set; }

		public int x { get; protected set; }
		public int y { get; protected set; }
		public bool unlink { get; set; }
		public static Action<BTGraphNodeAttacher, Action> AttacherDeleted { get; set; }

		protected Action<IBTGraphNode, Vector2, Action<BTGraphInitParamsAttacher>> OpenDecoSearchWnd;
		protected Action<IBTGraphNode, Vector2, Action<BTGraphInitParamsAttacher>> OpenServiceSearchWnd;

		//public Action MoveStarted { get; set; }
		//public Action MoveEnded { get; set; }
		public Action Selected { get; set; }

		protected BTGraphNodeBase()
		{
			//RegisterCallback<MouseDownEvent>(OnMouseDown);
			//RegisterCallback<MouseMoveEvent>(OnMouseMove);
			//RegisterCallback<MouseUpEvent>(OnMouseUp, TrickleDown.TrickleDown);
		}

		public abstract void OnConnect(BTRootAsset graphDesign, IBTGraphNode parent);
		public abstract void OnCreate(BTRootAsset graphDesign, Vector2 position);
		public abstract void OnDelete(BTRootAsset graphDesign);
		public abstract void OnMove(BTRootAsset graphDesign, Vector2 moveDelta);

		//public void InitAttachers(List<BTSerializableAttacher> serializedAttachers)
		//{
		//	_attachers = new List<BTGraphNodeAttacher>(serializedAttachers.Count);

		//	foreach (var serializedAttacher in serializedAttachers)
		//	{
		//		bool isDecorator = typeof(BTDecoratorAsset).IsAssignableFrom(serializedAttacher.task.GetType());
		//		BTGraphInitParamsAttacher initParams = ToGraphInitParams(serializedAttacher);
		//		var graphAttacher = isDecorator ? AttachNewDecorator(initParams) : AttachNewService(initParams);
		//	}
		//}

		public void InitAttacher(BTAsset asset)
		{
			if (asset == null) return;
			if (asset._decorators != null)
			{
				foreach (var item in asset._decorators)
				{
					var sa = new BTSerializableAttacher(item.Name, item);
					var graphSa = ToGraphInitParams(sa);
					AttachNewDecorator(graphSa);
				}
			}
			if (asset._services != null)
			{
				foreach (var item in asset._services)
				{
					var sa = new BTSerializableAttacher(item.Name, item);
					var graphSa = ToGraphInitParams(sa);
					AttachNewService(graphSa);
				}
			}
		}

		private BTGraphInitParamsAttacher ToGraphInitParams(BTSerializableAttacher serializedAttacher)
		{
			var icon = BTGlobalSettings.Instance.GetIcon(serializedAttacher.task.GetType());
			var initParams = new BTGraphInitParamsAttacher()
			{
				name = serializedAttacher.name,
				icon = icon,
				task = serializedAttacher.task,
				parentNode = this,
			};

			return initParams;
		}

		public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
		{
			if (_hoveredAttacher != null)
			{
				BuildContextualMenuAttacher(evt, _hoveredAttacher);
				return;
			}

			BuildContextualMenuNode(evt);
		}

		private void BuildContextualMenuNode(ContextualMenuPopulateEvent evt)
		{
			base.BuildContextualMenu(evt);

			if (!AreAttachersAllowed)
			{
				return;
			}

			evt.menu.InsertAction(1, "Add Decorator", action =>
			{
				//var rect = GetPosition();
				//var mousePos = rect.position + new Vector2(rect.width, 0f);
				var mousePos = this.worldTransform.GetPosition();
				Debug.Log($"OpenDecoSearchWnd is null? {OpenDecoSearchWnd == null}");
				OpenDecoSearchWnd(this, mousePos, initParams => AttachNewDecorator(initParams));
			});

			evt.menu.InsertAction(2, "Add Service", action =>
			{
				//var rect = GetPosition();
				//var mousePos = rect.position + new Vector2(rect.width, 0f);
				var mousePos = this.worldTransform.GetPosition();
				OpenServiceSearchWnd(this, mousePos, initParams => AttachNewService(initParams));
			});

			evt.menu.InsertSeparator("/", 1);
		}

		private void BuildContextualMenuAttacher(ContextualMenuPopulateEvent evt, BTGraphNodeAttacher hoveredAttacher)
		{
			evt.menu.InsertAction(0, "Delete Attacher", action =>
			{
				// Hovered attacher somehow becomes null here so it must be passed as arg
				AttacherDeleted?.Invoke(hoveredAttacher, () =>
				{
					Attachers.Remove(hoveredAttacher);
					extensionContainer.Remove(hoveredAttacher);
					hoveredAttacher.OnRemove();

					if (Attachers.Count != 0)
					{
						return;
					}

					RefreshExpandedState();
				});
			});
		}

		protected abstract bool AreAttachersAllowed { get; }

		private BTGraphNodeAttacher AttachNewService(BTGraphInitParamsAttacher initParams)
			=> AddNewAttacher(initParams, BTGraphNodeAttacher.CreateService);

		private BTGraphNodeAttacher AttachNewDecorator(BTGraphInitParamsAttacher initParams)
			=> AddNewAttacher(initParams, BTGraphNodeAttacher.CreateDecorator);

		private BTGraphNodeAttacher AddNewAttacher(BTGraphInitParamsAttacher initParams, Func<BTGraphInitParamsAttacher, BTGraphNodeAttacher> ctor)
		{
			BTGraphNodeAttacher attacher = ctor(initParams);
			extensionContainer.styleSheets.Add(StylesheetUtils.Load("BTGraphNodeContainer"));
			extensionContainer.Add(attacher);
			Attachers.Add(attacher);
			RefreshExpandedState();

			attacher.MouseEntered += OnAttacherMouseEnter;
			attacher.MouseExited += OnAttacherMouseExit;

			return attacher;
		}

		private void OnAttacherMouseEnter(BTGraphNodeAttacher attacher)
		{
			//Debug.Log("OnAttacherMouseEnter");
			_hoveredAttacher = attacher;
			var evtPtrLeave = PointerLeaveEvent.GetPooled();
			evtPtrLeave.target = this;
			this.SendEvent(evtPtrLeave);
		}

		private void OnAttacherMouseExit(BTGraphNodeAttacher attacher)
		{
			//Debug.Log("OnAttacherMouseExit");
			_hoveredAttacher = null;
			var evtPtrEnter = PointerEnterEvent.GetPooled();
			evtPtrEnter.target = this;
			this.SendEvent(evtPtrEnter);
		}

		public BTGraphNodeAttacher FindAttacher(IBTData task)
		{
			return _attachers.Find(attacher => attacher._task == task);
		}

		public abstract void Rename(string name);

		protected Label CreateTitleLabel(string title)
		{
			var titleLabel = new Label(title);
			titleLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
			titleLabel.style.fontSize = 14;
			titleLabel.style.color = Color.white;
			return titleLabel;
		}

		//private void OnMouseMove(MouseMoveEvent evt) // No idea why this callback is invoked on mouse up
		//{
		//	//Debug.Log("OnMouseMove");
		//}

		//private void OnMouseDown(MouseDownEvent evt)
		//{
		//	MoveStarted?.Invoke();
		//	Debug.Log("OnMouseDown");
		//}
		//private void OnMouseUp(MouseUpEvent evt)
		//{
		//	MoveEnded?.Invoke();
		//	Debug.Log("OnMouseUp");
		//	//Parent.ChildNodes.Sort(SortFunc);
		//	//(Parent.Asset as BTCompositeAsset)._children.Sort(SortFunc);
		//}



		public override void OnSelected()
		{
			base.OnSelected();
			Selected?.Invoke();
		}


	}
	public class BTGraphInitParamsAttacher
	{
		public BTGraphNodeBase parentNode;
		public string nodeID, name;
		public Texture2D icon;
		public IBTData task;
	}
}
