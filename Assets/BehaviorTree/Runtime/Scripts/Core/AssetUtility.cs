using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace MyBT
{
	public class AssetsUtility
	{
		public static void SaveAssetIntoObject(Object childAsset, Object masterAsset)
		{
			if (childAsset == null || masterAsset == null)
				return;

			if ((masterAsset.hideFlags & HideFlags.DontSave) != 0)
			{
				childAsset.hideFlags |= HideFlags.DontSave;
			}
			else
			{
				childAsset.hideFlags |= HideFlags.HideInHierarchy;
#if UNITY_EDITOR
				if (!AssetDatabase.Contains(childAsset) && AssetDatabase.Contains(masterAsset))
					AssetDatabase.AddObjectToAsset(childAsset, masterAsset);
#endif
			}
		}
	}
}
