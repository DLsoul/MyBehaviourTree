using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static UnityEngine.GraphicsBuffer;
using UnityEditor;
using UnityEngine;

namespace MyBT
{
	[CustomEditor(typeof(BTRootAsset))]
	public class BTGraphInspector : Editor
	{
		public override void OnInspectorGUI()
		{
			GUILayout.Space(5);
			if (GUILayout.Button("EDIT IN EDITOR"))
			{
				if (target is BTRootAsset bt)
					BTEditorWindow.Init(bt);
			}
			GUILayout.Space(5);
			base.OnInspectorGUI();
		}
	}
}
