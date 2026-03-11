using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	[Serializable]

	[CreateAssetMenu(fileName = "BT_Root", menuName = "Tool/BT/BTRoot")]
	public class BTRootAsset : ScriptableObject, IBTData
	{
		public BTAsset _mainAsset;

		//[HideInInspector]
		//public int _unicode;

		public List<BTAsset> _unlinkAsset;

		public Blackboard Blackboard;

		public void Save()
		{
			//==to do save

		}

		public void Cleanup()
		{

		}

#if UNITY_EDITOR
		public IBTData TaskCtor(System.Type taskType)
		{
			var task = CreateInstance(taskType) as IBTData;
			UnityEditor.AssetDatabase.AddObjectToAsset(task as ScriptableObject, this);
			UnityEditor.AssetDatabase.ImportAsset(UnityEditor.AssetDatabase.GetAssetPath(task as ScriptableObject));
			return task;
		}
#endif
		public bool DeleteAttacher(string nodeGuid, string attacherGuid)
		{
			return true;
			//if (!_attacherDict.TryGetValue(nodeGuid, out List<BTSerializableAttacher> attachers))
			//{
			//	Debug.LogWarning($"Invalid node: {nodeGuid}");
			//	return false;
			//}

			//BTSerializableAttacher attacherToDelete = null;
			//foreach (BTSerializableAttacher attacher in attachers)
			//{
			//	if (attacher.guid != attacherGuid)
			//	{
			//		continue;
			//	}

			//	attacherToDelete = attacher;
			//	break;
			//}

			//if (attacherToDelete == null)
			//{
			//	Debug.LogWarning($"Invalid attacher: {attacherGuid}");
			//	return false;
			//}

			//attachers.Remove(attacherToDelete);
			//return true;
		}
	}

}
