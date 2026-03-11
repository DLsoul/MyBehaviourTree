using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using System;

namespace MyBT
{
	public static class BBPropFieldFactory
	{
		public static BaseField<int> Create(int value, Action<int, int> onValueChange) => Create(new IntegerField(), value, onValueChange);

		public static BaseField<float> Create(float value, Action<float, float> onValueChange) => Create(new FloatField(), value, onValueChange);
		public static BaseField<long> Create(long value, Action<long, long> onValueChange) => Create(new LongField(), value, onValueChange);

		public static BaseField<bool> Create(bool value, Action<bool, bool> onValueChange) => Create(new Toggle(), value, onValueChange);

		public static BaseField<string> Create(string value, Action<string, string> onValueChange) => Create(new TextField(), value, onValueChange);

		public static BaseField<Vector2> Create(Vector2 value, Action<Vector2, Vector2> onValueChange) => Create(new Vector2Field(), value, onValueChange);

		public static BaseField<Vector3> Create(Vector3 value, Action<Vector3, Vector3> onValueChange) => Create(new Vector3Field(), value, onValueChange);

		public static BaseField<UnityEngine.Object> Create(UnityEngine.Object value, Action<UnityEngine.Object, UnityEngine.Object> onValueChange) => Create(new ObjectField() { objectType = typeof(UnityEngine.Object) }, value, onValueChange);

		public static ObjectField Create<T>(T value) where T : UnityEngine.Object => new ObjectField() { objectType = typeof(T), value = value };

		public static VisualElement Create(IBBValueBase valueContainer, RuntimeBlackboard runtimeBlackBoard, string key)
		{
			System.Type valueType = valueContainer.ValueType;

			// VisualElement x = valueType switch
			// {
			//     var type when type == typeof(int) => Create((int)valueContainer.ValueAsObject),
			//     var type when type == typeof(float) => Create((float)valueContainer.ValueAsObject),
			//     var type when type == typeof(bool) => Create((bool)valueContainer.ValueAsObject),
			//     var type when type == typeof(string) => Create((string)valueContainer.ValueAsObject),
			//     var type when type == typeof(Vector2) => Create((Vector2)valueContainer.ValueAsObject),
			//     var type when type == typeof(Vector3) => Create((Vector3)valueContainer.ValueAsObject),
			//     var type when type == typeof(Object) => Create((Object)valueContainer.ValueAsObject),
			//     _ => null
			// };

			switch (valueType)
			{
				case var type when type == typeof(int):
					return Create(GetVal<int>(valueContainer, runtimeBlackBoard, key), (a, b) => OnValueChange(a, b, runtimeBlackBoard, key));
				case var type when type == typeof(float):
					return Create(GetVal<float>(valueContainer, runtimeBlackBoard, key), (a, b) => OnValueChange(a, b, runtimeBlackBoard, key));
				case var type when type == typeof(long):
					return Create(GetVal<long>(valueContainer, runtimeBlackBoard, key), (a, b) => OnValueChange(a, b, runtimeBlackBoard, key));
				case var type when type == typeof(bool):
					return Create(GetVal<bool>(valueContainer, runtimeBlackBoard, key), (a, b) => OnValueChange(a, b, runtimeBlackBoard, key));
				case var type when type == typeof(string):
					return Create(GetVal<string>(valueContainer, runtimeBlackBoard, key), (a, b) => OnValueChange(a, b, runtimeBlackBoard, key));
				case var type when type == typeof(Vector2):
					return Create(GetVal<Vector2>(valueContainer, runtimeBlackBoard, key), (a, b) => OnValueChange(a, b, runtimeBlackBoard, key));
				case var type when type == typeof(Vector3):
					return Create(GetVal<Vector3>(valueContainer, runtimeBlackBoard, key), (a, b) => OnValueChange(a, b, runtimeBlackBoard, key));
				case var type when type == typeof(UnityEngine.Object):
					return Create(GetVal<UnityEngine.Object>(valueContainer, runtimeBlackBoard, key), (a, b) => OnValueChange(a, b, runtimeBlackBoard, key));
				default:
					return null;
			}
		}

		static void OnValueChange<T>(T oldVal, T newVal, RuntimeBlackboard runtimeBlackBoard, string key)
		{
			//Debug.Log($"{key} prev: {oldVal}   cur:{newVal}");
			//blackboard.UpdateVal(key, newVal);
			if (!oldVal.Equals(newVal))
			{
				//Debug.Log("Call RuntimeBlackboard change");
				runtimeBlackBoard?.UpdateEntry<T>(key, newVal);
			}
		}

		static T GetVal<T>(IBBValueBase valueContainer, RuntimeBlackboard runtimeBlackBoard, string key)
		{
			if (runtimeBlackBoard == null) return (T)valueContainer.ValueAsObject;
			return runtimeBlackBoard.GetValue<T>(key);
		}

		private static BaseField<T> Create<T>(BaseField<T> field, T value, Action<T, T> onValueChange)
		{
			field.value = value;
			field.RegisterValueChangedCallback(ev =>
			{
				onValueChange?.Invoke(ev.previousValue, ev.newValue);
			});

			return field;
		}
	}
}
