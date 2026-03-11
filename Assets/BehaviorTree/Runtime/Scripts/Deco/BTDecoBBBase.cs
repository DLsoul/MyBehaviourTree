
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	public abstract class BTDecoBBBase<TVal, TAsset> : BTDecorator<TAsset>
		where TAsset : BTDecoBBKeyAsset<TVal>
	{
		protected EObserverAborts _observerAborts => Parent?.ObserverAborts ?? EObserverAborts.None;
		Action<BBUpdateEntryEvent<TVal>> _OnBBEntryUpdatedAc;
		Action<BBUpdateEntryEvent<TVal>> OnBBEntryUpdatedAc
		{
			get
			{
				if (_OnBBEntryUpdatedAc == null) _OnBBEntryUpdatedAc = OnBBEntryUpdated;
				return _OnBBEntryUpdatedAc;
			}
		}

		public override void OnOutDecoRange()
		{
			if (_observerAborts == EObserverAborts.None) return;
			Root.Drive.EvtBroker.Unsubscribe<BBUpdateEntryEvent<TVal>>(OnBBEntryUpdatedAc);
		}

		protected override bool OnEvaluate()
		{
			var val = asset.keySelector.Value(Root.Blackboard);
			var result = HasMetCondition(val);
			TryObserveBlackboardEntry(result);
			//Debug.Log($"{val.GetType().Name}  bb:{val}  check:{asset.value} result:{result}");
			return result;
		}

		protected abstract bool HasMetCondition(TVal target);

		protected abstract bool Equal(TVal a, TVal b);

		protected virtual void OnBBEntryUpdated(BBUpdateEntryEvent<TVal> evt)
		{
			if (evt.key != asset.keySelector.Key)
			{
				return;
			}
			var newCondition = HasMetCondition(evt.newValue);
			if (CacheHasCondition == newCondition) return;
			CacheHasCondition = newCondition;
			//Debug.Log($"OnBBEntryUpdated: newValue = {evt.newValue}  oldValue:{evt.oldValue}    CacheHasCondition:{CacheHasCondition}  parent deco bit code:{Convert.ToString(Parent.CacheDecoResultBitCode, 2)}");
			AbortTriggered?.Invoke(Parent);
		}

		private bool TryObserveBlackboardEntry(bool hasMetCondition)
		{
			if (_observerAborts == EObserverAborts.Both
				|| (hasMetCondition && _observerAborts == EObserverAborts.Self)
				|| (!hasMetCondition && _observerAborts == EObserverAborts.LowerPriority))
			{
				SubScribeBlackboardEntryUpdateEvt();
				return true;
			}

			return false;
		}

		private void SubScribeBlackboardEntryUpdateEvt()
		{
			Root.Drive.EvtBroker.Subscribe<BBUpdateEntryEvent<TVal>>(OnBBEntryUpdatedAc);
		}
	}
}
