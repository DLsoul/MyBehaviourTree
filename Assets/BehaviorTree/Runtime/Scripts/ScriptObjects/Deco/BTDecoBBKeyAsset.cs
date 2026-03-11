using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	[Serializable]
	public abstract class BTDecoBBKeyAsset<T> : BTDecoratorAsset
	{
		public BBKeySelector<T> keySelector;
		public T value;
	}
}
