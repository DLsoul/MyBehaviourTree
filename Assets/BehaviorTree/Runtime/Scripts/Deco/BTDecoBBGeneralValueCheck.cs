
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	public class BTDecoBBGeneralValueCheck<TVal, TAsset> : BTDecoBBBase<TVal, TAsset>
		where TVal : IComparable<TVal>
		where TAsset : BTDecoBBComparableAsset<TVal>
	{
		protected override bool Equal(TVal a, TVal b)
		{
			return a.CompareTo(b) == 0;
		}

		protected override bool HasMetCondition(TVal target)
		{
			return CompareUtility.Compare(target, asset.value, asset.compare);
		}
	}

	[BTAssetRoute(typeof(BTDecoBBIntAsset))]
	public class BTDecoIntCondition : BTDecoBBGeneralValueCheck<int, BTDecoBBIntAsset> { }

	[BTAssetRoute(typeof(BTDecoBBLongAsset))]
	public class BTDecoLongCondition : BTDecoBBGeneralValueCheck<long, BTDecoBBLongAsset> { }

	[BTAssetRoute(typeof(BTDecoBBFloatAsset))]
	public class BTDecoFloatCondition : BTDecoBBGeneralValueCheck<float, BTDecoBBFloatAsset> { }
}
