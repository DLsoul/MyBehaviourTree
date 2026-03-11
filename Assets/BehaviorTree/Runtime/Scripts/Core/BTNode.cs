using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	public enum BTNodeType
	{
		Root,
		Sequencer,
		Selector,
		Leaf,
		Parallel,
	}
	public enum EBTNodeState
	{
		None,
		Success,
		Failure,
		Running,
		Abort,
	}
	public enum EObserverAborts
	{
		None = 0b00,
		Self = 0b01,
		LowerPriority = 0b10,
		Both = 0b11,
	}

	public interface IBTDFSTime
	{
		//用于高效判定子树关系
		int DFSInTime { get; }
		int DFSOutTime { get; }
	}
	public interface IBTCommon
	{
		bool IsActive { get; set; }
		IBTRoot Root { get; set; }
		IBTData Asset { get; set; }
		void Init(BTRuntimeContext context);
		void Enter();
		EBTNodeState Tick();
		void Abort();
		void Exit();
		void Reset();

	}
	public interface IBTNode : IBTDFSTime, IBTCommon
	{
		int LocalIdx { get; }
		uint CacheDecoResultBitCode { get; set; }
		EObserverAborts ObserverAborts { get; }
		bool CacheHasCondition { get; }
		EBTNodeState State { get; set; }
		IBTCompositeNode Parent { get; }
		IList<IBTDecorator> Decorators { get; }
		IList<IBTService> Services { get; }

		EBTNodeState ServiceUpdate();
		void InitDecoAbortTriggered(Action<IBTNode> onAbortTriigered);

		IBTNode Transport(EBTNodeState childState);
		void OutDecoRange();
	}
	public interface IBTLeafNode : IBTNode { }

	public interface IBTCompositeNode : IBTNode
	{
		List<IBTNode> Children { get; set; }
		int CurRunIdx { get; set; }
	}


	public interface IBTDecorator : IBTCommon
	{
		IBTNode Parent { get; set; }
		BTDecoratorAsset DecoratorAsset { get; set; }
		bool CacheHasCondition { get; }
		int LocalIdx { get; set; }

		System.Action<IBTNode> AbortTriggered { get; set; }
		bool Evaluate();
		void OnOutDecoRange();
	}

	public interface IBTService : IBTCommon
	{
		IBTNode Parent { get; set; }
		BTServiceAsset ServiceAsset { get; set; }
		uint Interval { get; set; }
	}


	public abstract class BTCommon : IBTCommon
	{
		public abstract IBTData Asset { get; set; }
		public virtual bool IsActive { get; set; }
		public virtual IBTRoot Root { get; set; }
		public abstract void Init(BTRuntimeContext context);

		public abstract EBTNodeState Tick();
		public virtual void Abort()
		{
			OnAbort();
			Exit();
		}

		public virtual void Enter()
		{
			IsActive = true;
			OnEnter();
		}

		public virtual void Exit()
		{
			IsActive = false;
			OnExit();
		}
		public virtual void Reset() { }

		protected virtual void OnInit(BTRuntimeContext context) { }
		protected virtual void OnAbort() { }
		protected virtual void OnStart() { }
		protected virtual void OnEnter() { }
		protected virtual EBTNodeState RouteTick() { return OnTick(); }
		protected virtual EBTNodeState OnTick() { return EBTNodeState.Success; }
		protected virtual void OnExit() { }

	}


	public abstract class BTNode : BTCommon, IBTNode
	{
		public IBTCompositeNode Parent { get; set; }
		public int DFSOutTime { get; set; }
		public int DFSInTime { get; set; }
		public int LocalIdx { get; set; }
		public EBTNodeState State { get; set; }
		private List<IBTDecorator> decorators;
		private List<IBTService> services;
		public virtual IList<IBTDecorator> Decorators { get => decorators; }

		public virtual IList<IBTService> Services { get => services; }

		protected BTAbortRegion AbortRegion => Root.Drive.abortRegion;

		public uint CacheDecoResultBitCode { get; set; }

		public bool CacheHasCondition => (decorators == null || decorators.Count == 0) ? true : (CacheDecoResultBitCode == 0xFFFFFFFF >> (32 - decorators.Count));

		public abstract EObserverAborts ObserverAborts { get; }

		public virtual IBTNode Transport(EBTNodeState childState)
		{
			return Parent.Transport(State);
		}
		public override void Init(BTRuntimeContext context)
		{
			if (Decorators != null)
			{
				foreach (var deco in Decorators)
				{
					deco.Init(context);
				}
			}
			if (Services != null)
			{
				foreach (var serv in Services)
				{
					serv.Init(context);
				}
			}
			OnInit(context);
			OnStart();
		}

		protected virtual void InitDeco(IList<BTDecoratorAsset> decoAssets)
		{
			if (decorators == null) decorators = new List<IBTDecorator>();
			else decorators.Clear();
			if (decoAssets == null) return;
			for (int i = 0; i < decoAssets.Count(); i++)
			{
				var item = decoAssets[i];
				var deco = BTFactory.CreateDeco(item);
				deco.Parent = this;
				deco.LocalIdx = i;
				decorators.Add(deco);
			}
		}
		protected virtual void InitService(IList<BTServiceAsset> servicesAsset)
		{
			if (services == null) services = new List<IBTService>();
			else services.Clear();
			if (servicesAsset == null) return;

			for (int i = 0; i < servicesAsset.Count(); i++)
			{
				var item = servicesAsset[i];

				var serv = BTFactory.CreateService(item);
				serv.Parent = this;
				services.Add(serv);
			}
			//foreach (var item in servicesAsset)
			//{
			//	var serv = BTFactory.CreateService(item);
			//	serv.Parent = this;
			//	services.Add(serv);
			//}
		}


		public override void Abort()
		{
			State = EBTNodeState.Abort;
			base.Abort();
		}

		public void AddDecorators(IBTDecorator deco)
		{
			if (deco == null) return;
			if (decorators == null) decorators = new List<IBTDecorator>();
			deco.Parent = this;
			decorators.Add(deco);
		}

		public bool DelDecorators(IBTDecorator deco)
		{
			if (deco == null || decorators == null) return false;

			var result = decorators.Remove(deco);
			if (result) deco.Parent = null;
			return result;
		}
		public void AddServices(IBTService sev)
		{
			if (sev == null) return;
			if (services == null) services = new List<IBTService>();
			sev.Parent = this;
			services.Add(sev);
		}

		public bool DelServices(IBTService sev)
		{
			if (sev == null || services == null) return false;
			var result = services.Remove(sev);
			if (result) sev.Parent = null;
			return result;
		}


		public override EBTNodeState Tick()
		{
			if (IsActive) { return RouteTick(); }
			OutDecoRange();
			var decorators = Decorators;
			if (decorators != null)
			{
				for (int i = 0; i < decorators.Count; i++)
				{
					var deco = decorators[i];
					var decoState = deco.Tick();
					if (decoState == EBTNodeState.Success) continue;

					State = EBTNodeState.Failure;
					return State;
				}
			}

			//在激活的时候执行一次service
			//if (!IsActive)
			{
				var servState = RunService();
				if (servState == EBTNodeState.Abort) { State = EBTNodeState.Abort; return servState; }
			}

			return RouteTick();
		}

		public virtual EBTNodeState RunService()
		{
			if (services != null && services.Count > 0)
			{
				for (int i = 0; i < services.Count; i++)
				{
					var item = services[i];
					item.Tick();
					if (CheckAbort()) return EBTNodeState.Abort;
				}
			}
			return EBTNodeState.None;
		}

		public virtual EBTNodeState ServiceUpdate()
		{
			if (!IsActive) return EBTNodeState.Failure;
			return RunService();
		}

		public virtual void InitDecoAbortTriggered(Action<IBTNode> onAbortTriigered)
		{
			if (decorators == null) return;
			foreach (var item in decorators)
			{
				item.AbortTriggered = onAbortTriigered;
			}
		}
		protected virtual bool CheckAbort()
		{
			var abortHandler = AbortRegion.RangeAbortHandler;
			if (!abortHandler.IsResolved)
			{
				var canAbort = BTUtility.CheckAbort(abortHandler.TriggerNode, this);
				if (canAbort) { Abort(); abortHandler.Resolve(); return true; }
				else abortHandler.Resolve();
			}
			return false;
		}

		public override void Enter()
		{
			base.Enter();
			//if (decorators != null) foreach (var item in decorators) { item.Enter(); }
			if (services != null)
			{
				for (int i = 0; i < services.Count; i++) services[i].Enter();
			}
		}

		public override void Exit()
		{
			if (decorators != null)
			{
				for (int i = 0; i < decorators.Count; i++) decorators[i].Exit();
			}
			if (services != null)
			{
				for (int i = 0; i < services.Count; i++) services[i].Exit();
			}
			base.Exit();
		}

		public virtual void OutDecoRange()
		{
			if (decorators != null)
			{
				for (int i = 0; i < decorators.Count; ++i) decorators[i].OnOutDecoRange();
			}
		}
	}
	public abstract class BTLeafNode<TAsset> : BTNode, IBTLeafNode where TAsset : BTAsset
	{
		protected TAsset asset;
		public override IBTData Asset { get => asset; set => SetAsset(value as TAsset); }
		public override EObserverAborts ObserverAborts => asset._observerAborts;
		public virtual void SetAsset(TAsset data)
		{
			asset = data;
			InitDeco(asset._decorators);
			InitService(asset._services);
		}

		protected override EBTNodeState RouteTick()
		{
			return LeafTick();
		}

		EBTNodeState LeafTick()
		{
			if (!IsActive) Enter();
			var state = OnTick();
			State = state;
			if (CheckAbort()) return EBTNodeState.Abort;
			if (state == EBTNodeState.Running) Root.Drive.nextRunNode.Push(this);
			else Exit();
			return state;
		}
	}
	public abstract class BTCompositeNode<TAsset> : BTNode, IBTCompositeNode where TAsset : BTCompositeAsset
	{
		protected TAsset compositeAsset;
		public override IBTData Asset { get => compositeAsset; set => SetAsset(value as TAsset); }
		public virtual List<IBTNode> Children { get; set; }

		public int CurRunIdx { get; set; }

		public override EObserverAborts ObserverAborts => compositeAsset._observerAborts;
		protected override void OnInit(BTRuntimeContext context)
		{
			foreach (var item in Children)
			{
				item.Init(context);
			}
		}

		public virtual void SetAsset(TAsset data)
		{
			compositeAsset = data;
			InitDeco(compositeAsset._decorators);
			InitService(compositeAsset._services);
		}
		protected override EBTNodeState RouteTick()
		{
			return CompositeTick();
		}

		public override void Reset()
		{
			CurRunIdx = -1;
		}

		protected override EBTNodeState OnTick()
		{
			State = EBTNodeState.Running;
			return State;
		}

		protected virtual EBTNodeState CompositeTick()
		{
			if (!IsActive) Enter();
			Reset();
			OnTick();
			if (CheckAbort()) return EBTNodeState.Abort;
			return State;
		}
		public override EBTNodeState ServiceUpdate()
		{
			if (!IsActive) return EBTNodeState.Failure;
			var self = RunService();
			if (self == EBTNodeState.Abort) return EBTNodeState.Abort;
			if (CurRunIdx == -1) return EBTNodeState.Failure;
			return Children[CurRunIdx].ServiceUpdate();
		}

		public override void InitDecoAbortTriggered(Action<IBTNode> onAbortTriigered)
		{
			base.InitDecoAbortTriggered(onAbortTriigered);
			for (int i = 0; i < Children.Count; i++)
			{
				var node = Children[i];
				node.InitDecoAbortTriggered(onAbortTriigered);
			}
		}

		public override void Exit()
		{
			if (Children != null)
			{
				for (int i = 0; i < Children.Count; ++i)
				{
					var child = Children[i];
					child.OutDecoRange();
				}
			}
			base.Exit();
		}
	}

	public class BTDecorator<TAsset> : BTCommon, IBTDecorator where TAsset : BTDecoratorAsset
	{
		protected TAsset asset;
		public EObserverAborts ObserverAborts { get; set; }
		public Action<IBTNode> AbortTriggered { get; set; }
		public virtual BTDecoratorAsset DecoratorAsset { get => asset; set => SetAsset(value as TAsset); }

		public override IBTData Asset { get => asset; set => SetAsset(value as TAsset); }

		public virtual IBTNode Parent { get; set; }

		public virtual bool CacheHasCondition
		{
			get => (Parent.CacheDecoResultBitCode & 1U << LocalIdx) != 0;
			set
			{
				if (value) Parent.CacheDecoResultBitCode |= 1U << LocalIdx;
				else Parent.CacheDecoResultBitCode &= ~(1U << LocalIdx);
			}
		}

		public int LocalIdx { get; set; }
		protected override EBTNodeState OnTick()
		{
			return Evaluate() ? EBTNodeState.Success : EBTNodeState.Failure;
		}
		public bool Evaluate()
		{
			var result = OnEvaluate();
			CacheHasCondition = result;
			return result;
		}
		protected virtual bool OnEvaluate()
		{
			return true;
		}

		public virtual void SetAsset(TAsset data)
		{
			asset = data;
		}

		public override void Init(BTRuntimeContext context)
		{
			OnInit(context);
			OnStart();
		}

		public override EBTNodeState Tick()
		{
			return RouteTick();
		}

		public virtual void OnOutDecoRange()
		{

		}
	}

	public class BTService<TAsset> : BTCommon, IBTService where TAsset : BTServiceAsset
	{
		protected TAsset asset;
		public BTServiceAsset ServiceAsset { get => asset; set => SetAsset(value as TAsset); }
		public uint Interval { get; set; }

		public override IBTData Asset { get => asset; set => SetAsset(value as TAsset); }
		public virtual IBTNode Parent { get; set; }

		uint cacheTickTime;

		protected override void OnExit()
		{
		}

		protected override EBTNodeState RouteTick()
		{
			if (Interval == 0) { return OnTick(); }
			var deltaTime = cacheTickTime + Root.Drive.TickInterval;
			while (deltaTime >= Interval)
			{
				deltaTime -= Interval;
				OnTick();
			}
			cacheTickTime = deltaTime;
			return EBTNodeState.Success;
		}

		protected override void OnAbort()
		{
		}

		public virtual void SetAsset(TAsset data)
		{
			asset = data;
			Interval = asset.TickInterval;
		}

		public override void Init(BTRuntimeContext context)
		{
			OnInit(context);
			OnStart();
		}

		public override EBTNodeState Tick()
		{
			return RouteTick();
		}
	}

}
