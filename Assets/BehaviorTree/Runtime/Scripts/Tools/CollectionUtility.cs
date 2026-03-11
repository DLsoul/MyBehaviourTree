using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MyTool
{
	public enum ESort
	{
		ASC,
		DESC
	}
	public static class CollectionUtility
	{
		public static void ReinsertItemtToSortedList<T>(IList<T> list, T it, int compareVal, Func<T, T, bool> check)
		{
			if (compareVal == 0) return;
			int baseIdx = list.IndexOf(it);
			if (compareVal > 0)
			{
				for (int i = baseIdx - 1; i >= 0; i--)
				{
					var item = list[i];
					if (check(item, it)) return;

					list[i] = list[i + 1];
					list[i + 1] = item;
				}
				return;
			}
			for (int i = baseIdx + 1; i < list.Count; i++)
			{
				var item = list[i];
				if (!check(item, it)) return;

				list[i] = list[i - 1];
				list[i - 1] = item;
			}
		}
		public static int FindInsertIdxFromSortedList<T>(IList<T> list, T item, Func<T, T, int> compare, ESort eSort = ESort.ASC)
		{
			if (list.Count == 0) return 0;
			int left = 0;
			int right = list.Count - 1;
			int middle = (left + right) / 2;
			if (eSort == ESort.ASC)
			{
				while (left < right)
				{
					int cur = compare(list[middle], item);
					if (cur == 0) return middle;
					if (cur > 0) right = middle - 1;
					else left = middle + 1;
					middle = (left + right) / 2;
				}
				return compare(list[middle], item) > 0 ? middle : middle + 1;
			}

			while (left < right)
			{
				int cur = compare(list[middle], item);
				if (cur == 0) return middle;
				if (cur < 0) right = middle - 1;
				else left = middle + 1;
				middle = (left + right) / 2;
			}
			return compare(list[middle], item) > 0 ? middle + 1 : middle;
		}
	}
}
