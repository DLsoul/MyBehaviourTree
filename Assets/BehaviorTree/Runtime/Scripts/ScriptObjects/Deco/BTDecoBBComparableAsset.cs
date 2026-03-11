using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	[Serializable]
	public abstract class BTDecoBBComparableAsset<T> : BTDecoBBKeyAsset<T> where T : IComparable<T>
	{
		public ECompare compare;
	}
}
