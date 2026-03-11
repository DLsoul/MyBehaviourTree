using MyBT;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static UnityEngine.Rendering.STP;

namespace MyAct
{
	public enum EGameState : byte
	{
		None = 0,
		InInit = 1 << 0,
	}

	public class GameFramework : SingletonMonoBase<GameFramework>, IInit, IOnAwake
	{
		//此处提供的委托不应用于频繁注册注销的实体
		//若实在有需求请自行用列表实现
		//unity update
		event Action OnUpdate;
		event Action OnLateUpdate;
		event Action OnCameraLateUpdate;
		//unity fixUpdate
		event Action OnFixedUpdate;
		event Action OnLateFixedUpdate;

		//逻辑帧
		event Action OnLogicTickBefore;
		event Action OnLogicTick;
		event Action OnLogicTickAfter;
		event Action OnLogicTickAfterEnd;

		event Action OnDestroyEv;
		event Action OnResetEv;

		WaitForFixedUpdate mWaitForFixedUpdate = new WaitForFixedUpdate();
		Coroutine lateFixedCorotine;
		public uint fixTickCount { get; private set; }

		public static EGameState gameState { get; private set; }
		public static bool GameInited => gameState == EGameState.None;


		List<IGameMod> mods = new List<IGameMod>();
		#region Events
		public static void RegisterOnUpdate(Action ac) { Instance.OnUpdate += ac; }
		public static void UnRegisterOnUpdate(Action ac) { var ins = GetIns(); if (ins == null || ins.IsDestroyed()) return; ins.OnUpdate -= ac; }
		public static void RegisterOnLateUpdate(Action ac) { Instance.OnLateUpdate += ac; }
		public static void UnRegisterOnLateUpdate(Action ac) { var ins = GetIns(); if (ins == null || ins.IsDestroyed()) return; ins.OnLateUpdate -= ac; }
		public static void RegisterOnCameraLateUpdate(Action ac) { Instance.OnCameraLateUpdate += ac; }
		public static void UnRegisterOnCameraLateUpdate(Action ac) { var ins = GetIns(); if (ins == null || ins.IsDestroyed()) return; ins.OnCameraLateUpdate -= ac; }
		public static void RegisterOnFixedUpdate(Action ac) { Instance.OnFixedUpdate += ac; }
		public static void UnRegisterOnFixedUpdate(Action ac) { var ins = GetIns(); if (ins == null || ins.IsDestroyed()) return; ins.OnFixedUpdate -= ac; }
		public static void RegisterOnLateFixedUpdate(Action ac) { Instance.OnLateFixedUpdate += ac; }
		public static void UnRegisterOnLateFixedUpdate(Action ac) { var ins = GetIns(); if (ins == null || ins.IsDestroyed()) return; ins.OnLateFixedUpdate -= ac; }
		public static void RegisterOnLogicTickBefore(Action ac) { Instance.OnLogicTickBefore += ac; }
		public static void UnRegisterOnLogicTickBefore(Action ac) { var ins = GetIns(); if (ins == null || ins.IsDestroyed()) return; ins.OnLogicTickBefore -= ac; }
		public static void RegisterOnLogicTick(Action ac) { Instance.OnLogicTick += ac; }
		public static void UnRegisterOnLogicTick(Action ac) { var ins = GetIns(); if (ins == null || ins.IsDestroyed()) return; ins.OnLogicTick -= ac; }
		public static void RegisterOnLogicTickAfter(Action ac) { Instance.OnLogicTickAfter += ac; }
		public static void UnRegisterOnLogicTickAfter(Action ac) { var ins = GetIns(); if (ins == null || ins.IsDestroyed()) return; ins.OnLogicTickAfter -= ac; }
		public static void RegisterOnLogicTickAfterEnd(Action ac) { Instance.OnLogicTickAfterEnd += ac; }
		public static void UnRegisterOnLogicTickAfterEnd(Action ac) { var ins = GetIns(); if (ins == null || ins.IsDestroyed()) return; ins.OnLogicTickAfterEnd -= ac; }
		public static void RegisterOnDestroyEv(Action ac) { Instance.OnDestroyEv += ac; }
		public static void UnRegisterOnDestroyEv(Action ac) { var ins = GetIns(); if (ins == null || ins.IsDestroyed()) return; ins.OnDestroyEv -= ac; }
		public static void RegisterOnResetEv(Action ac) { Instance.OnResetEv += ac; }
		public static void UnRegisterOnResetEv(Action ac) { var ins = GetIns(); if (ins == null || ins.IsDestroyed()) return; ins.OnResetEv -= ac; }
		#endregion

		Coroutine initCoro;
		public void Init()
		{
			MyAct.DebugTool.Log("GameFramework Init");

			initCoro = StartCoroutine(InitCoro());
		}
		public void SetGameState(EGameState t, bool active)
		{
			if (active) gameState |= t;
			else gameState &= (~t);
		}
		IEnumerator InitCoro()
		{
			SetGameState(EGameState.InInit, true);
		
			_ = BehaviorTreeManager.Instance;

			yield return null;
			SetGameState(EGameState.InInit, false);
		}


		private void Start()
		{

		}

		public void OnAwake()
		{
			MyAct.DebugTool.Log("GameFramework OnAwake");
		}

		public void RegisterMod(IGameMod mod)
		{
			if (mod == null) return;
			if (!mods.Contains(mod))
			{
				mods.Add(mod);
			}
		}

		public void UnRegisterMod(IGameMod mod)
		{
			if (mod == null) return;
			mods.Remove(mod);
		}

		private void OnEnable()
		{
			MySceneManager.RegisterOnSceneLoadEv(OnSceneLoad);//.Instance.OnSceneLoadEv += OnSceneLoad;
			MySceneManager.RegisterOnSceneUnLoadEv(OnSceneUnLoad);//.Instance.OnSceneUnLoadEv += OnSceneUnLoad;
			lateFixedCorotine = StartCoroutine(OnLateFixedUpdateFunc());
		}
		private void OnDisable()
		{
			MySceneManager.UnRegisterOnSceneLoadEv(OnSceneLoad);//.Instance.OnSceneLoadEv += OnSceneLoad;
			MySceneManager.UnRegisterOnSceneUnLoadEv(OnSceneUnLoad);//.Instance.OnSceneUnLoadEv += OnSceneUnLoad;
			if (lateFixedCorotine != null) StopCoroutine(lateFixedCorotine);
		}
		private void Update()
		{
			if (!GameInited) return;
			OnUpdate?.Invoke();
		}

		private void LateUpdate()
		{
			if (!GameInited) return;
			OnLateUpdate?.Invoke();
			OnCameraLateUpdate?.Invoke();
		}

		private void FixedUpdate()
		{
			if (!GameInited) return;
			fixTickCount++;
			OnFixedUpdate?.Invoke();
		}

		IEnumerator OnLateFixedUpdateFunc()
		{
			while (true)
			{
				yield return mWaitForFixedUpdate;
				OnLateFixedUpdate?.Invoke();
			}
		}
		void OnSceneLoad(string scene)
		{
		}
		void OnSceneUnLoad(string scene)
		{
			StopCoroutine(lateFixedCorotine);
		}
		private void OnDestroy()
		{
			OnDestroyEv?.Invoke();
		}

		public void ResetState()
		{
			DebugTool.Log($"{this.GetType().Name} Reset");
			foreach (var mod in mods)
			{
				mod.ResetState();
			}

			OnResetEv?.Invoke();
		}
	}


	public class StepBudget
	{
		int budgetCapcity;
		int budget;
		public int CurBudget
		{
			get => budget;
		}
		public StepBudget(int capcity)
		{
			SetCapcity(capcity);
		}

		public bool RequireOneFrame()
		{
			if (budget <= 0) return false;
			budget--;
			return true;
		}

		public int Require(int expectedStep)
		{
			int step = expectedStep;
			if (expectedStep > budget)
			{
				step = budget;
			}
			budget -= step;
			return step;
		}


		public void SetCapcity(int capcity)
		{
			budgetCapcity = capcity;
		}

		public void Restore()
		{
			budget = budgetCapcity;
		}
	}

}
