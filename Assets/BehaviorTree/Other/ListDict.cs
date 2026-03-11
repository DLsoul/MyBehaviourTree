using MyAct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyAct
{

	public interface IListDictObj<TKey>
	{
		TKey ListDictKey { get; }
		void RefreshLDO(IListDictObj<TKey> newobj);
		void ApplyAddLDO();
		void ApplyRemoveLDO();
		void OnIdxChange(int newIdx);
		//int GetListDictIndex();
		//void SetListDictIndex(int tarIdx);
	}

	/// <summary>
	/// 以list存对象，dic只存索引
	/// 目的是当需要遍历时可以直接遍历数组
	/// 避免遍历dic产生gc
	/// </summary>
	/// <typeparam name="TKey"></typeparam>
	/// <typeparam name="TObj"></typeparam>
	public class ListDict<TKey, TObj> where TObj : IListDictObj<TKey>
	{
		private List<TObj> _objs;
		// 用 Dict 存TKey → 在 List 中的位置
		private Dictionary<TKey, int> _indices;
		public TObj this[int idx]
		{
			get
			{
#if UNITY_EDITOR
				if (idx < 0 || idx >= _objs.Count)
				{
					throw new IndexOutOfRangeException($"invalid idx:{idx} _objs count:{_objs.Count}");
				}
#endif

				return _objs[idx];
			}
		}
		public ListDict(int capacity)
		{
			_objs = new List<TObj>(capacity);
			_indices = new Dictionary<TKey, int>();
		}
		public List<TObj> RawList => _objs;
		public int Count => _objs.Count;
		public bool ContainsKey(TKey key) => _indices.ContainsKey(key);
		public bool ContainObj(TObj obj) => _objs.Contains(obj);

		public int GetIndices(TKey key)
		{
			_indices.TryGetValue(key, out var idx);
			return idx;
		}

		public bool TryGetObj(TKey type, out TObj result)
		{
			if (!_indices.TryGetValue(type, out var idx)) { result = default; return false; }
#if UNITY_EDITOR
			if (idx < 0 || idx >= _objs.Count)
			{
				throw new Exception($"idx {idx} 越界  count:{_objs.Count}  _indices count:{_indices.Count}  key:{type}");
			}
#endif

			result = _objs[idx];
			return true;
		}
		public bool TryGetObj(TKey type, out TObj result, out int idx)
		{
			if (!_indices.TryGetValue(type, out idx)) { result = default; return false; }

#if UNITY_EDITOR
			if (idx < 0 || idx >= _objs.Count)
			{
				throw new Exception($"idx {idx} 越界  count:{_objs.Count}  _indices count:{_indices.Count}  key:{type}");
			}
#endif

			result = _objs[idx];
			return true;
		}

		public TObj GetObj(TKey type)
		{
			if (!_indices.TryGetValue(type, out var idx)) return default;
#if UNITY_EDITOR
			if (idx < 0 || idx >= _objs.Count)
			{
				throw new Exception($"idx {idx} 越界  count:{_objs.Count}   _indices count:{_indices.Count}   key:{type}");
			}
#endif

			return _objs[idx];
		}


		public void AddObj(TObj newObj, out int outIdx)
		{
			InternelAddObj(newObj, out outIdx);
		}

		public void Swap(int idxa, int idxb)
		{
			var obja = _objs[idxa];
			var objb = _objs[idxb];
			_objs[idxa] = objb;
			_objs[idxb] = obja;
			obja.OnIdxChange(idxb);
			objb.OnIdxChange(idxa);
			_indices[obja.ListDictKey] = idxb;
			_indices[objb.ListDictKey] = idxa;
		}
		void InternelAddObj(TObj newObj, out int outIdx)
		{
			if (newObj == null) { outIdx = -1; return; }
			//DebugTool.Log($"before InternelAddObj id:{newObj.ListDictKey}  cur all:{_objs.GetString(it => it.ListDictKey.ToString())}");
			// 如果已存在 refresh
			if (_indices.TryGetValue(newObj.ListDictKey, out outIdx))
			{
				_objs[outIdx].RefreshLDO(newObj);
			}
			else
			{
				// append 到末尾
				outIdx = _objs.Count;
				_objs.Add(newObj);
				_indices[newObj.ListDictKey] = outIdx;
				newObj.OnIdxChange(outIdx);
				newObj.ApplyAddLDO();
			}
			//DebugTool.Log($"after InternelAddObj id:{newObj.ListDictKey}  cur all:{_objs.GetString(it => it.ListDictKey.ToString())}");
			//if (newBuff.Type == EBuffType.TimeScale && (newBuff.Parent as IEntity).gameObject.name == "Player") { UnityEngine.Debug.Log($"AddBuff {newBuff.Type}  nowTimeScale:{(_buffs[idx].Parent as ITimeScale).TimeScale}"); }
		}

		public void RemoveObj(TKey type, out int idx)
		{
			if (!_indices.TryGetValue(type, out idx)) return;
#if UNITY_EDITOR
			if (idx < 0 || idx >= _objs.Count)
			{
				throw new Exception($"idx {idx} 越界  count:{_objs.Count}   _indices count:{_indices.Count}   key:{type}");
			}
#endif

			RemoveIdx(idx);
		}

		public void RemoveIdx(int idx)
		{
			var item = _objs[idx];
			var type = item.ListDictKey;
			item.ApplyRemoveLDO();

			//DebugTool.Log($"before RemoveIdx idx:{idx} id:{type}  cur all:{_objs.GetString(it => it.ListDictKey.ToString())}");
			int last = _objs.Count - 1;
			if (idx != last)
			{
				// 把最后一个交换到要删的位置
				var tailItem = _objs[last];
				_objs[idx] = tailItem;
				_indices[tailItem.ListDictKey] = idx;
				tailItem.OnIdxChange(idx);
			}

			// 去掉末尾
			_objs.RemoveAt(last);
			_indices.Remove(type);

			//DebugTool.Log($"after RemoveIdx idx:{idx} id:{type}  cur all:{_objs.GetString(it => it.ListDictKey.ToString())}");
			if (_objs.Count != _indices.Count)
			{
				throw new Exception($"listDict 异常 数量不匹配 obj count:{_objs.Count}   _indices count:{_indices.Count}   key:{type}  to remove idx:{idx}");
			}
		}

		public void Clear()
		{
			_objs.Clear();
			_indices.Clear();
		}

		public void ReBuildIdxDic()
		{
			_indices.Clear();
			for (int i = 0; i < _objs.Count; i++)
			{
				var obj = _objs[i];
				_indices[obj.ListDictKey] = i;
			}
		}

		//public IEnumerator<TObj> GetEnumerator()
		//{
		//	return _objs.GetEnumerator();
		//}

		//IEnumerator IEnumerable.GetEnumerator()
		//{
		//	return GetEnumerator();
		//}

		public MyNonGCEnumarator<TObj> GetEnumerator()
		{
			return new MyNonGCEnumarator<TObj>(_objs);
		}
	}
	public struct MyNonGCEnumarator<T>
	{
		private readonly List<T> slots;
		private int index;
		public T Current => slots[index];
		public MyNonGCEnumarator(List<T> slots)
		{
			this.slots = slots;
			index = -1;
		}

		public bool MoveNext()
		{
			return ++index < slots.Count;
		}
	}

	public interface ISlot
	{
		int SlotIdx { get; set; }
		bool IsFree { get; set; }

		void OnIdxChange(int oldIdx, int newIdx);
	}
	public interface ISlot<T> : ISlot
	{
		T Item { get; set; }
	}
	public interface ISlotContainer<TSlot> where TSlot : ISlot
	{
		TSlot[] Slots { get; }

		/// <summary>
		/// 有值槽数量
		/// </summary>
		int ValidCount { get; }

		TSlot GetEmptySlot();
		void FreeSlot(TSlot slot);
		void FreeSlot(int idx);
		void Clear();
	}

	public interface IFilter<T>
	{
		bool Pass(T slot);
	}

	public struct SlotFilter<T> : IFilter<T> where T : ISlot
	{
		public bool Pass(T slot)
		{
			return !slot.IsFree;
		}
	}
	public struct MyNonGCEnumarator<T, TFilter> where TFilter : struct, IFilter<T>
	{
		private readonly T[] slots;
		private int index;
		TFilter filter;
		public T Current => slots[index];
		public MyNonGCEnumarator(T[] slots, TFilter _filter)
		{
			this.slots = slots;
			index = -1;
			filter = _filter;
		}

		public bool MoveNext()
		{
			while (++index < slots.Length)
			{
				var slot = slots[index];
				if (filter.Pass(slot)) return true;
			}
			return false;
		}
	}


	public class SlotContainer<TSlot> : ISlotContainer<TSlot> where TSlot : ISlot, new()
	{
		TSlot[] slots;
		Stack<int> emptySlotIdxStack = new Stack<int>();
		int limit;
		public TSlot[] Slots => slots;

		public int ValidCount => limit - emptySlotIdxStack.Count;
		public int Limit => limit;

		public SlotContainer(int capcity, int limit = 0)
		{
			if (limit > capcity)
			{
				DebugTool.LogError($"SlotContainer 创建失败，limit 大于 capcity limit={limit} capcity={capcity}");
				return;
			}
			if (limit == 0) limit = capcity;
			slots = new TSlot[capcity];
			this.limit = limit;
			for (int i = 0; i < capcity; i++)
			{
				var slot = new TSlot();
				slot.SlotIdx = i;
				slot.IsFree = true;
				slots[i] = slot;
				if (limit > 0 && i >= limit) continue;
				emptySlotIdxStack.Push(i);
			}
		}

		public void Clear()
		{
			for (int i = 0; i < slots.Length; i++)
			{
				FreeSlot(slots[i]);
			}
		}

		public void FreeSlot(TSlot slot)
		{
			if (slot.IsFree) return;
			slot.IsFree = true;
			emptySlotIdxStack.Push(slot.SlotIdx);
		}

		public void FreeSlot(int idx)
		{
			var slot = slots[idx];
			FreeSlot(slot);
		}

		public TSlot GetEmptySlot()
		{
			if (emptySlotIdxStack.Count == 0) return default;
			var slot = slots[emptySlotIdxStack.Pop()];
			slot.IsFree = false;
			return slot;
		}

		public MyNonGCEnumarator<TSlot, SlotFilter<TSlot>> GetEnumerator()
		{
			return new MyNonGCEnumarator<TSlot, SlotFilter<TSlot>>(slots, new SlotFilter<TSlot>());
		}

		public void SetLimit(int newLimit)
		{
			if (newLimit > slots.Length)
			{
				DebugTool.LogError($"SlotContainer 设置 limit 失败，超过 capcity newLimit={newLimit} capcity={slots.Length}");
				return;
			}
			if (newLimit < ValidCount)
			{
				DebugTool.LogError($"SlotContainer 设置 limit 失败，低于已有有效槽数量 newLimit={newLimit} ValidCount={ValidCount}");
				return;
			}
			if (newLimit == limit) return;
			emptySlotIdxStack.Clear();
			for (int i = 0; i < slots.Length; ++i)
			{
				var item = slots[i];
				if (i < newLimit)
				{
					if (item.IsFree) emptySlotIdxStack.Push(item.SlotIdx);
				}
				else
				{
					if (item.IsFree) continue;
					var eptIdx = emptySlotIdxStack.Pop();
					slots[i] = slots[eptIdx];
					slots[eptIdx] = item;

					slots[eptIdx].SlotIdx = eptIdx;
					slots[eptIdx].IsFree = false;
					slots[eptIdx].OnIdxChange(i, eptIdx);
					slots[i].SlotIdx = i;
					slots[i].IsFree = true;
					slots[i].OnIdxChange(eptIdx, i);
				}
			}
			limit = newLimit;
		}

	}

}
