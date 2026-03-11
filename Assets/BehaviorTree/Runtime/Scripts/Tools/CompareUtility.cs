using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	public enum ECompare
	{
		Equal,
		Bigger,
		Smaller,
		NotEqual,
	}

	public static class CompareUtility
	{
		public static bool Compare<T>(T a, T b, ECompare comp) where T : IComparable<T>
		{
			int compareVal = a.CompareTo(b);
			return comp switch
			{
				ECompare.NotEqual => compareVal != 0,
				ECompare.Equal => compareVal == 0,
				ECompare.Bigger => compareVal > 0,
				_ => compareVal < 0,
			};
		}
		public static bool CompareBy<T>(this T a, T b, ECompare comp) where T : IComparable<T>
		{
			return Compare(a, b, comp);
		}

		public static int SortFunc(BTAsset a, BTAsset b)
		{
			return a._graphdata.Position.y.CompareTo(b._graphdata.Position.y);
		}
	}
}
