using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyAct
{
	public interface IOnAwake { void OnAwake(); }
	public interface IOnDestroy { void OnDestroy(); }

	public interface IGameMod
	{
		void ResetState();
	}

	public interface IGameCmd
	{
	}
	public interface IInit
	{
		void Init();
	}
	public interface IInit<T>
	{
		void Init(T p);
	}
	public interface IInit<T1, T2>
	{
		void Init(T1 p1, T2 p2);
	}
	public interface IInit<T1, T2, T3>
	{
		void Init(T1 p1, T2 p2, T3 p3);
	}
	public interface IInit<T1, T2, T3, T4>
	{
		void Init(T1 p1, T2 p2, T3 p3, T4 p4);
	}
	public interface IInit<T1, T2, T3, T4, T5>
	{
		void Init(T1 p1, T2 p2, T3 p3, T4 p4, T5 p5);
	}
	public interface IInit<T1, T2, T3, T4, T5, T6>
	{
		void Init(T1 p1, T2 p2, T3 p3, T4 p4, T5 p5, T6 p6);
	}
	public interface IEntityCmd : IGameCmd
	{
		void Excute(IEntity entity);
	}
	public interface IEntity { }

	public interface IUpdate
	{
		void Update();
	}

	public interface ILateUpdate
	{
		void LateUpdate();
	}

	public interface IFixedUpdate
	{
		void FixedUpdate();
	}
	public interface ILogicUpdate
	{
		void LogicUpdate();
	}
	public interface IBaseObject
	{
		void Destroy();
	}
	public class BaseObject : IBaseObject
	{
		public bool destroyed;
		public BaseObject()
		{
			Init();
		}
		void Init()
		{
			OnInit();
			FrameworkUpdateRegister();
		}
		protected virtual void FrameworkUpdateRegister()
		{
			var update = this as IUpdate;
			update?.RegisterToFramework();
			if (this is ILateUpdate lateUpdate) lateUpdate.RegisterToFramework();
		}
		protected virtual void FrameworkUpdateDeregister()
		{
			var update = this as IUpdate;
			update?.DeregisterToFramework();
			if (this is ILateUpdate lateUpdate) lateUpdate.DeregisterToFramework();
		}
		protected virtual void OnInit() { }
		public void Destroy()
		{
			if (destroyed) return;
			destroyed = true;
			OnDestery();
			FrameworkUpdateDeregister();
		}
		protected virtual void OnDestery() { }
		public void Release()
		{
			OnRelease();
			FrameworkUpdateDeregister();
		}
		protected virtual void OnRelease() { }
		public static void Destroy(BaseObject obj)
		{
			if (ReferenceEquals(obj, null)) { return; }
			obj.Destroy();
		}
	}

	public static class IFrameworkDelegateExtension
	{
		public static void RegisterToFramework(this IUpdate self, Action runtimeRegisterAction = null)
		{
			if (self == null) return;
#if UNITY_EDITOR
			if (!Application.isPlaying) return;
#endif
			if (runtimeRegisterAction == null) GameFramework.RegisterOnUpdate(self.Update);
			else runtimeRegisterAction();
		}
		public static void DeregisterToFramework(this IUpdate self, Action runtimeDeregisterAction = null)
		{
			if (self == null) return;
#if UNITY_EDITOR
			if (!Application.isPlaying) return;
#endif
			if (runtimeDeregisterAction != null) { runtimeDeregisterAction(); return; }
			GameFramework.UnRegisterOnUpdate(self.Update);
		}
		public static void RegisterToFramework(this ILateUpdate self, Action runtimeRegisterAction = null)
		{
			if (self == null) return;
#if UNITY_EDITOR
			if (!Application.isPlaying) return;
#endif
			if (runtimeRegisterAction == null) GameFramework.RegisterOnLateUpdate(self.LateUpdate);
			else runtimeRegisterAction();
		}
		public static void DeregisterToFramework(this ILateUpdate self, Action runtimeDeregisterAction = null)
		{
			if (self == null) return;
#if UNITY_EDITOR
			if (!Application.isPlaying) return;
#endif
			if (runtimeDeregisterAction != null) { runtimeDeregisterAction(); return; }
			GameFramework.UnRegisterOnLateUpdate(self.LateUpdate);
		}

		public static void RegisterToFramework(this IFixedUpdate self, Action runtimeRegisterAction = null)
		{
			if (self == null) return;
#if UNITY_EDITOR
			if (!Application.isPlaying) return;
#endif
			if (runtimeRegisterAction == null) GameFramework.RegisterOnFixedUpdate(self.FixedUpdate);
			else runtimeRegisterAction();

		}
		public static void DeregisterToFramework(this IFixedUpdate self, Action runtimeDeregisterAction = null)
		{
			if (self == null) return;
#if UNITY_EDITOR
			if (!Application.isPlaying) return;
#endif
			if (runtimeDeregisterAction != null) { runtimeDeregisterAction(); return; }
			GameFramework.UnRegisterOnFixedUpdate(self.FixedUpdate);
		}
	}

	public class IDComp
	{
		uint nextID;
		public IDComp(uint start = 0)
		{
			Init(start);
		}

		public void Init(uint start = 0)
		{
			nextID = start;
		}

		public uint CreateID()
		{
			nextID++;

			return nextID;
		}
	}
	public class IDCompLong
	{
		long nextID;
		public IDCompLong(long start = 0)
		{
			Init(start);
		}

		public void Init(long start = 0)
		{
			nextID = start;
		}

		public long CreateID()
		{
			nextID++;

			return nextID;
		}
	}
	public class SingletonBase<T> where T : class, new()
	{
		protected static T _instance;
		public static T Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new T();
					if (_instance is IGameMod mod) { GameFramework.Instance.RegisterMod(mod); }
					if (_instance is IInit it) { it.Init(); }
					if (_instance is IUpdate updatable) { GameFramework.RegisterOnUpdate(updatable.Update); }
				}
				return _instance;
			}
		}
		public static T GetIns() { return _instance; }
	}
	public class SingletonMonoBase<T> : MonoBehaviour where T : MonoBehaviour
	{
		private static T _instance;

		// 单例懒加载
		public static T Instance
		{
			get
			{
				// 如果没有实例，则尝试在场景中找到或创建一个新的实例
				if (_instance == null)
				{
					_instance = FindObjectOfType<T>();

					// 如果场景中仍然没有，则创建一个新的对象
					if (_instance == null)
					{
						GameObject singletonObject = new GameObject(typeof(T).Name);
						_instance = singletonObject.AddComponent<T>();
						DontDestroyOnLoad(singletonObject);
						if (_instance is IInit it) { it.Init(); }
					}
				}
				return _instance;
			}
		}

		public static T GetIns()
		{
			return _instance;
		}


		// 确保单例不会重复
		private void Awake()
		{
			if (_instance != null && _instance != this)
			{
				Destroy(gameObject);
			}
			else
			{
				_instance = this as T;
				DontDestroyOnLoad(gameObject);
				if (_instance is IInit it) { it.Init(); }
			}
			if (_instance is IOnAwake ak) { ak.OnAwake(); }
		}
	}
}
