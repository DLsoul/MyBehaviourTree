using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	[BTAssetRoute(typeof(BTDecoBBObjectAsset))]
	public class BTDecoBBObjectCondition : BTDecoBBBase<UnityEngine.Object, BTDecoBBObjectAsset>
	{
		protected override void OnEnter()
		{
			//Debug.Log($"OnEnter parent ObserverAborts:{Parent.ObserverAborts}");
			base.OnEnter();
		}

		public override void OnOutDecoRange()
		{
			//Debug.Log("OnOutDecoRange");
			base.OnOutDecoRange();
		}
		protected override bool HasMetCondition(UnityEngine.Object target)
		{
			var objValued = target != null;
			return asset.checkTarValid ? objValued : !objValued;
		}

		protected override bool Equal(UnityEngine.Object a, UnityEngine.Object b)
		{
			return a == b;
		}
	}
}
