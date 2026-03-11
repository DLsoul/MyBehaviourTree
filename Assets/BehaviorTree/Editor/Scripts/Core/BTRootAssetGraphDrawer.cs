using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace MyBT
{
	[CustomPropertyDrawer(typeof(BTRootAsset))]
	public class BTRootAssetGraphDrawer : PropertyDrawer
	{
		public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
		{
			EditorGUI.BeginProperty(position, label, property);

			EditorGUI.LabelField(position, label.text);
			property.objectReferenceValue = EditorGUI.ObjectField(position, label, property.objectReferenceValue, typeof(BTRootAsset), false);
			GUILayout.Space(5);
			if (GUILayout.Button("EDIT IN EDITOR"))
			{
				if (property.objectReferenceValue is BTRootAsset bt)
					BTEditorWindow.Init(bt);
			}
			
			GUILayout.Space(5);

			EditorGUI.EndProperty();
		}
	}
}
