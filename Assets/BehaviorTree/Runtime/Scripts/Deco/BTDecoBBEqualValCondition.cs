
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	public class BTDecoBBEqualValCondition<TVal, TAsset> : BTDecoBBBase<TVal, TAsset>
		where TVal : IEquatable<TVal>
		where TAsset : BTDecoBBKeyAsset<TVal>
	{
		protected override bool Equal(TVal a, TVal b)
		{
			return a.Equals(b);
		}

		protected override bool HasMetCondition(TVal target)
		{
			return target.Equals(asset.value);
		}
	}
	[BTAssetRoute(typeof(BTDecoBBBoolAsset))]
	public class BTDecoBoolCondition : BTDecoBBEqualValCondition<bool, BTDecoBBBoolAsset> { }

	[BTAssetRoute(typeof(BTDecoBBVector3Asset))]
	public class BTDecoBBVector3Condition : BTDecoBBEqualValCondition<Vector3, BTDecoBBVector3Asset> { }

	[BTAssetRoute(typeof(BTDecoBBVector2Asset))]
	public class BTDecoBBVector2Condition : BTDecoBBEqualValCondition<Vector2, BTDecoBBVector2Asset> { }
}
