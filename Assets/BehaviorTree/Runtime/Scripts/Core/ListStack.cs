using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	public interface IListStack<T>
	{
		EnumeratorListNonGC<T> GetEnumerator();
		int Count { get; }
		void Push(T item);
		T Pop();
		T Peak();
		T First();
		bool Remove(T item);
		bool Contains(T item);
		bool RemoveAt(int index);
		void Clear();
	}
	public class ListStack<T> : IListStack<T>
	{
		List<T> list;
		int curIdx = -1;

		public ListStack()
		{
			list = new List<T>();
		}

		public T this[int idx]
		{
			get => list[idx];
		}

		public int Count => curIdx + 1;

		public void Clear()
		{
			while (Count > 0)
			{
				Pop();
			}
		}

		public T Peak()
		{
			if (curIdx >= 0) return list[curIdx];
			return default;
		}

		public T Pop()
		{
			if (curIdx < 0) return default;
			var result = list[curIdx];
			list[curIdx] = default;
			curIdx--;
			return result;
		}

		public void Push(T item)
		{
			if (list.Count <= Count)
			{
				list.Add(item);
				++curIdx;
				return;
			}
			list[++curIdx] = item;
		}

		public bool Remove(T item)
		{
			var result = list.Remove(item);
			if (result) --curIdx;
			return result;
		}

		public EnumeratorListNonGC<T> GetEnumerator() => new EnumeratorListNonGC<T>(list);

		public bool Contains(T item)
		{
			return list.Contains(item);
		}

		public bool RemoveAt(int index)
		{
			if (index < 0 || index >= Count) return false;
			list.RemoveAt(index);
			--curIdx;
			return true;
		}

		public T First()
		{
			if (curIdx >= 0) return list[0];
			return default;
		}
	}


	// ------------------------------------------------------------------------------------------------------------------
	// 1. 作为底层容器，只支持"增删"功能，不支持"改查"功能
	// 2. "增删"功能用于遍历，"改查"功能属于上层业务，且对象的InnerIndex和业务没有具体的对应关系，因此不提供"改查"接口
	// 3. 备注：Index的存储为什么使用Stack，而不使用Queue？回答：都可以，使用Stack感觉Index分配更紧凑而已。
	// 4. 调整了入Stack的顺序，倒序入栈。最终会导致在获取的时候是正序的，从而使得MemoryDetect更加清晰。
	// 5. 侵入式设计改为了抽象函数，即abstract的SetInnerIndex和GetInnerIndex接口。当继承类指定T类型时，就可以自行绑定字段或属性访问器
	// ------------------------------------------------------------------------------------------------------------------

	//IIndexContainer接口，提供容器的增删改查操作
	public interface IIndexContainer<T>
	{
		EnumeratorNonGC<T> GetEnumerator();
		//添加一个对象
		void Add(T t);

		//移除一个对象
		void Remove(T t);

		//获取容器中的对象数量
		int Count { get; }
	}

	//0gc迭代器
	public struct EnumeratorNonGC<T> : IEnumerator<T>
	{
		private T[] _array;
		private int _index;
		public EnumeratorNonGC(T[] array)
		{
			_array = array;
			_index = -1;
		}

		public T Current
		{
			get
			{
				while (_index < _array.Length)
				{
					if (_array[_index] != null)
						return _array[_index];
					MoveNext(); // 跳过 null
				}
				return default;
			}
		}

		object System.Collections.IEnumerator.Current => Current;

		public bool MoveNext()
		{
			_index++;
			while (_index < _array.Length && _array[_index] == null)
			{
				_index++;
			}
			return _index < _array.Length;
		}

		public void Reset() => _index = -1;

		public void Dispose() { }
	}
	public struct EnumeratorListNonGC<T> : IEnumerator<T>
	{
		private List<T> _array;
		private int _index;
		public EnumeratorListNonGC(List<T> array)
		{
			_array = array;
			_index = -1;
		}

		public T Current
		{
			get
			{
				while (_index < _array.Count)
				{
					if (_array[_index] != null)
						return _array[_index];
					MoveNext(); // 跳过 null
				}
				return default;
			}
		}

		object System.Collections.IEnumerator.Current => Current;

		public bool MoveNext()
		{
			_index++;
			while (_index < _array.Count && _array[_index] == null)
			{
				_index++;
			}
			return _index < _array.Count;
		}

		public void Reset() => _index = -1;

		public void Dispose() { }
	}

	/// <summary>
	/// 此容器是无序的
	/// </summary>
	/// <typeparam name="T"></typeparam>
	public abstract class IndexContainer<T> : IIndexContainer<T>
	{
		private int m_curCapacity;
		private T[] m_array;
		private Stack<int> m_stack = new Stack<int>();
		private int m_count = 0;
		public int Count { get { return m_count; } }

		//必须实现SetInnerIndex
		public abstract void SetInnerIndex(T obj, int index);
		public abstract int GetInnerIndex(T obj);

		//构造函数
		public IndexContainer(int _capacity = 32)
		{
			m_curCapacity = _capacity;
			m_array = new T[m_curCapacity];
			for (int i = m_curCapacity - 1; i >= 0; --i)
			{
				m_stack.Push(i);
			}
		}

		public EnumeratorNonGC<T> GetEnumerator() => new EnumeratorNonGC<T>(m_array);

		//添加GameObject
		public virtual void Add(T t)
		{
			//扩容
			if (m_stack.Count == 0)
			{
				Expand();
			}

			//得到空闲位置
			int index = m_stack.Pop();

			//在空闲位置插入
			m_array[index] = t;

			//记录空闲位置到对象的InnerIndex
			SetInnerIndex(t, index);

			//计数器加1
			++m_count;
		}

		//删除GameObject
		public virtual void Remove(T t)
		{
			int index = GetInnerIndex(t);

			//对应Index置空，断掉引用
			m_array[index] = default(T);

			//空闲位置记录
			m_stack.Push(index);

			//计数器减1
			--m_count;
		}

		//扩容
		private void Expand()
		{
			//Debug.LogFormat("{0} Expand, Now Capacity : {1}", this.GetType().Name, m_curCapacity * 2);
			T[] tempArr = new T[m_curCapacity * 2];
			for (int i = 0; i < m_curCapacity; ++i)
			{
				tempArr[i] = m_array[i];
			}
			for (int i = m_curCapacity - 1; i >= 0; --i)
			{
				m_stack.Push(i + m_curCapacity);
			}
			m_array = tempArr;
			m_curCapacity = m_curCapacity * 2;
		}
	}

	public abstract class IdxContainerController<TItem, TContainer>
		where TContainer : IndexContainer<TItem>, new()
	{
		//Update容器
		private List<TItem> preContainer;
		protected TContainer processContainer;

		public IdxContainerController()
		{
			preContainer = new List<TItem>();
			processContainer = new TContainer();
		}

		public void Add(TItem obj)
		{
			preContainer.Add(obj);
		}

		public void Remove(TItem obj)
		{
			//针对于已经进入IndexContainer的对象，直接通过innerIndex删除就OK
			//针对于没有进入IndexContainer的对象，在preContainer的Clear函数进行删除
			if (processContainer.GetInnerIndex(obj) != -1)
			{
				processContainer.Remove(obj);
				processContainer.SetInnerIndex(obj, -1);
			}
		}

		public void Process()
		{
			//同步到IndexContainer容器\
			SyncPreContainer();

			//执行Update帧
			ProcessForeach();
		}

		protected void SyncPreContainer()
		{
			for (int i = 0; i < preContainer.Count; i++)
			{
				var item = preContainer[i];
				if (item != null)
				{
					processContainer.Add(item);
				}
			}
			if (preContainer.Count > 0) { preContainer.Clear(); }
		}

		protected void ProcessForeach()
		{
			foreach (var item in processContainer)
			{
				ItemProcess(item);
			}
		}

		protected abstract void ItemProcess(TItem item);
	}

}
