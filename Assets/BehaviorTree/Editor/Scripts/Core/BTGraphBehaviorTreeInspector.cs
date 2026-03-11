using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace MyBT
{
	[CustomEditor(typeof(BehaviourTree))]
	public class BTGraphBehaviorTreeInspector : Editor
	{
		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();
			if (!Application.isPlaying) return;
			var behavior = target as BehaviourTree;
			GUILayout.Space(5);
			if (GUILayout.Button("Runtime Edit"))
			{
				BTEditorWindow.Init(behavior.root);
			}
			GUILayout.Space(5);
		}
	}
}
