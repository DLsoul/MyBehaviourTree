
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MyAct
{

	public enum EWaitForReady : uint
	{
		None = 0,
		InLoading = 1u << 1,
		WaitNetSync = 1u << 2,
	}
	public class MySceneManager : SingletonMonoBase<MySceneManager>, IInit
	{
		Coroutine loadSceneCoroutine;
		static EWaitForReady waitMask;
		bool inloading
		{
			get => GetWaitMask(EWaitForReady.InLoading);
			set => SetWaitMask(EWaitForReady.InLoading, value);
		}
		public static bool NotReady
		{
			get => waitMask != EWaitForReady.None;
		}

		event Action<string> OnSceneLoadEv;
		event Action<string> OnSceneUnLoadEv;

		Action asyncOnSceneLoadedAc, asyncGameInitedAc;

		public static void RegisterOnSceneLoadEv(Action<string> ac) { Instance.OnSceneLoadEv += ac; }
		public static void UnRegisterOnSceneLoadEv(Action<string> ac) { var ins = GetIns(); if (ins == null || ins.IsDestroyed()) return; ins.OnSceneLoadEv -= ac; }
		public static void RegisterOnSceneUnLoadEv(Action<string> ac) { Instance.OnSceneUnLoadEv += ac; }
		public static void UnRegisterOnSceneUnLoadEv(Action<string> ac) { var ins = GetIns(); if (ins == null || ins.IsDestroyed()) return; ins.OnSceneUnLoadEv -= ac; }

		public void Init()
		{
			UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
			UnityEngine.SceneManagement.SceneManager.sceneUnloaded += OnSceneUnloaded;
		}

		private void OnDestroy()
		{
			UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
			UnityEngine.SceneManagement.SceneManager.sceneUnloaded -= OnSceneUnloaded;

			OnSceneLoadEv = null;
			OnSceneUnLoadEv = null;
			asyncOnSceneLoadedAc = null;
			asyncGameInitedAc = null;
		}

		public bool GetWaitMask(EWaitForReady m)
		{
			return (waitMask & m) != 0;
		}

		public void SetWaitMask(EWaitForReady m, bool active, bool controlLoadingUI = false)
		{
			if (active) waitMask |= m;
			else waitMask &= ~m;
			if (!controlLoadingUI) return;
		}

		void OnSceneUnloaded(Scene scene)
		{
			OnSceneUnLoadEv?.Invoke(scene.name);
		}
		void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			inloading = false;
			DebugTool.Log($"OnSceneLoaded {scene.name}  mode:{mode}");
			asyncOnSceneLoadedAc?.Invoke();
			OnSceneLoadEv?.Invoke(scene.name);

			if (NotReady) return;
		}

		public void OnGameInited()
		{
			asyncGameInitedAc?.Invoke();
			if (NotReady) return;
		}


		public void LoadSceneAsync(string name, Action beforeChange = null, Action onSceneLoaded = null, Action onGameInited = null)
		{
			if (loadSceneCoroutine != null) StopCoroutine(loadSceneCoroutine);
			inloading = true;
			loadSceneCoroutine = StartCoroutine(LoadScene(name, beforeChange, onSceneLoaded, onGameInited));
		}

		IEnumerator LoadScene(string name, Action beforeChange = null, Action onSceneLoaded = null, Action onGameInited = null)
		{
			asyncOnSceneLoadedAc = onSceneLoaded;
			asyncGameInitedAc = onGameInited;
			DebugTool.Log($"before LoadSceneAsync {name}");
			var asyncOp = SceneManager.LoadSceneAsync(name);
			//yield return null;
			beforeChange?.Invoke();
			while (asyncOp.progress < 0.9f)
			{
				//LoadingPanel.SetProgress(asyncOp.progress);
				yield return null;
			}
			//yield return new WaitForSeconds(0.3f);
			DebugTool.Log("asyncop progress over 0.9f");
			asyncOp.allowSceneActivation = true;
		}

	}
}
