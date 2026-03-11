using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace MyAct
{

	public static class ResUtility
	{
		static Dictionary<int, object> prefabDic = new Dictionary<int, object>();
		public static T GetItem<T>(string name) where T : UnityEngine.Object
		{
			var prefab = TryGetPrefab<T>(name);
			var obj = UnityEngine.Object.Instantiate(prefab);
			return obj;
		}

		public static T GetItem<T>(string name, Transform parent, bool instantiateInWorldSpace) where T : UnityEngine.Object
		{
			var prefab = TryGetPrefab<T>(name);
			var obj = UnityEngine.Object.Instantiate(prefab, parent, instantiateInWorldSpace);
			return obj;
		}

		public static T GetPrefab<T>(string name) where T : UnityEngine.Object
		{
			var prefab = TryGetPrefab<T>(name);
			return prefab;
		}

		static T TryGetPrefab<T>(string name) where T : UnityEngine.Object
		{
			if (string.IsNullOrEmpty(name)) return null;
			int key = name.GetHashCode();
			if (!prefabDic.TryGetValue(key, out var prefab))
			{
#if UNITY_EDITOR
				prefab = AssetDatabase.LoadAssetAtPath<T>(name);
#else
					var task = Addressables.LoadAssetAsync<T>(name);
					task.WaitForCompletion();
					prefab = task.Result;
#endif
				if (prefab == null)
				{
					throw new Exception($"不存在 {typeof(T).Name} 资源路径：{name}");
				}
				prefabDic[key] = prefab;
			}
			return prefab as T;
		}
	}
}
