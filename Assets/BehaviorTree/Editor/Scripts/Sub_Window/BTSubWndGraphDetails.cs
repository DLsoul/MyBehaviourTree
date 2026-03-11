using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor.UIElements;
using UnityEditor;
using UnityEngine.UIElements;
using UnityEngine;
using System.Reflection;

namespace MyBT
{
	public class BTSubWndGraphDetails : BaseSubWindow
	{
		private TextField _nameField, _descField;
		private VisualElement _taskPropsContentContainer;

		private EventCallback<ChangeEvent<string>> _curNameValueChangeCallback, _curDescValueChangeCallback;

		public BTSubWndGraphDetails(UnityEngine.Rect rect)
		{
			style.backgroundColor = RR.Utils.ColorExtension.Create(96f);
			SetPosition(rect);

			var titleContainer = Title("Details");
			Add(titleContainer);

			var taskPropsContainer = CreateTaskPropsContainer();
			Add(taskPropsContainer);

			var generalContainer = CreateGeneralContainer();
			Add(generalContainer);
		}

		private VisualElement CreateContainerBase(string labelText, VisualElement content)
		{
			var container = new VisualElement();
			container.style.backgroundColor = RR.Utils.ColorExtension.Create(62f);

			var label = new Label(labelText);
			label.style.backgroundColor = RR.Utils.ColorExtension.Create(30f);
			label.style.unityFontStyleAndWeight = UnityEngine.FontStyle.Bold;
			label.style.paddingLeft = 5f;
			label.style.paddingTop = 2f;
			label.style.paddingBottom = 2f;

			content.style.paddingTop = 2f;
			content.style.paddingBottom = 2f;

			AddVerticalSpaceToFields(content);

			container.Add(label);
			container.Add(content);

			return container;
		}

		private void AddVerticalSpaceToFields(VisualElement container)
		{
			foreach (var child in container.Children())
			{
				child.style.paddingBottom = 2f;
				child.style.paddingTop = 2f;
			}
		}

		private VisualElement CreateGeneralContainer()
		{
			var container = new VisualElement();
			_nameField = new TextField("Name");
			_nameField.labelElement.style.marginRight = -70;
			//_descField = new TextField("Description") { multiline = true };
			//_descField.labelElement.style.marginRight = -70;
			//_descField.style.whiteSpace = WhiteSpace.Normal;

			container.Add(_nameField);
			//container.Add(_descField);

			return CreateContainerBase("General", container);
		}

		private VisualElement CreateTaskPropsContainer()
		{
			var container = new VisualElement();
			_taskPropsContentContainer = new VisualElement();
			_taskPropsContentContainer.style.paddingLeft = 2f;
			container.Add(_taskPropsContentContainer);
			return CreateContainerBase("Properties", container);
		}

		public void ShowNodeInfo(SerializedProperty propName, System.Action<string> nameChangeCallback)
		{
			_nameField.BindProperty(propName);
			if (_curNameValueChangeCallback != null) _nameField.UnregisterValueChangedCallback(_curNameValueChangeCallback);
			_curNameValueChangeCallback = evt => nameChangeCallback(evt.newValue);
			_nameField.RegisterValueChangedCallback(_curNameValueChangeCallback);
		}

		public void ShowNull()
		{
			_nameField.Unbind();
			if (_curNameValueChangeCallback != null) _nameField.UnregisterValueChangedCallback(_curNameValueChangeCallback);
			_nameField.SetValueWithoutNotify(string.Empty);
			ClearTaskPropsContent();
			//_descField.Unbind();
			//_descField.UnregisterValueChangedCallback(_curDescValueChangeCallback);
		}
		public void ClearTaskPropsContent() => _taskPropsContentContainer.Clear();

		public void DrawTaskProp(SerializedObject serializedTask, GraphBlackboard blackboard)
		{
			ClearTaskPropsContent();
			var container = new VisualElement();


			SerializedProperty scriptProp = serializedTask.FindProperty("m_Script");
			var scriptField = new PropertyField(scriptProp, scriptProp.displayName);
			scriptField.SetEnabled(false);
			scriptField.Bind(serializedTask);
			container.Add(scriptField);

			var taskIter = serializedTask.GetIterator();
			taskIter.NextVisible(true);
			while (taskIter.NextVisible(false))
			{
				var taskType = taskIter.type;
				bool isBBKeySelector = taskType.StartsWith("BBKeySelector");
				var UIField = isBBKeySelector ? CreateBBKeySelectorField(taskIter, blackboard) : new PropertyField(taskIter, taskIter.displayName);
				UIField.Bind(serializedTask);
				container.Add(UIField);
			}

			AddVerticalSpaceToFields(container);
			_taskPropsContentContainer.Add(container);
		}

		private VisualElement CreateBBKeySelectorField(SerializedProperty task, GraphBlackboard blackboard)
		{
			var container = new VisualElement();
			SerializedPropertyType propType = task.FindPropertyRelative("typeVar").propertyType;
			var typep = task.serializedObject.targetObject.GetType();
			System.Type valType = typep.GetNestedMemberType($"{task.propertyPath}.typeVar");
			//var typeConversionMap = new Dictionary<SerializedPropertyType, System.Type>()
			//{
			//	{ SerializedPropertyType.ObjectReference, typeof(UnityEngine.Object) },
			//	{ SerializedPropertyType.Boolean, typeof(bool) },
			//	{ SerializedPropertyType.Vector2, typeof(UnityEngine.Vector2) },
			//	{ SerializedPropertyType.Vector3, typeof(UnityEngine.Vector3) },
			//	{ SerializedPropertyType.Float, typeof(float) },
			//	{ SerializedPropertyType.Integer, typeof(int) }
			//};

			//System.Type valType = typeConversionMap[propType];
			List<string> BBKeys = blackboard.GetKeys(valType);

			if (BBKeys.Count == 0)
			{
				var label = new Label($"No value of type {valType}");
				label.style.whiteSpace = WhiteSpace.Normal;
				return label;
			}

			SerializedProperty propKey = task.FindPropertyRelative("_key");
			string savedValue = propKey.stringValue;
			bool isInvalidFieldVal = string.IsNullOrEmpty(savedValue) || BBKeys.Find(key => key == savedValue) == null;
			string fieldValToAssign = isInvalidFieldVal ? BBKeys[0] : savedValue;
			var fieldKey = new PopupField<string>(task.displayName, BBKeys, fieldValToAssign);
			fieldKey.BindProperty(propKey);
			container.Add(fieldKey);
			return container;
		}
	}

	public static class TypeExtension
	{
		/// <summary>
		/// 按“点分路径”获取嵌套字段或属性的最终类型。
		/// e.g. typeof(B).GetNestedMemberType("a.c") → typeof(int)
		/// </summary>
		public static Type GetNestedMemberType(this Type type,
											   string path,
											   BindingFlags flags = BindingFlags.Public | BindingFlags.Instance)
		{
			if (type == null) throw new ArgumentNullException(nameof(type));
			if (string.IsNullOrWhiteSpace(path)) throw new ArgumentNullException(nameof(path));

			Type current = type;
			foreach (var name in path.Split('.'))
			{
				// 先尝试做属性
				var prop = current.GetProperty(name, flags);
				if (prop != null)
				{
					current = prop.PropertyType;
					continue;
				}

				// 再尝试做字段
				var field = current.GetField(name, flags);
				if (field != null)
				{
					current = field.FieldType;
					continue;
				}

				throw new ArgumentException(
					$"Type {current.FullName} 上找不到名为 '{name}' 的字段或属性。", nameof(path));
			}

			return current;
		}
	}
}
