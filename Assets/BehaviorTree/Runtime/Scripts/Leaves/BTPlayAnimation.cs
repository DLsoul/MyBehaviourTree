
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	[BTAssetRoute(typeof(BTPlayAnimationAsset))]
	public class BTPlayAnimation : BTLeafNode<BTPlayAnimationAsset>
	{
		private Animator _animator;
		GameObject _actor => Root.Context.Actor;
		protected override void OnStart()
		{
			_animator = _actor.GetComponent<Animator>();
		}
		protected override void OnEnter()
		{
			_animator.Play(asset._animationStatePicker.StateName, asset._animationStatePicker.Layer, asset._startTime);
		}

		protected override EBTNodeState OnTick()
		{
			if (asset._nonBlocking)
			{
				return EBTNodeState.Success;
			}

			AnimatorStateInfo animStateInfo = _animator.GetCurrentAnimatorStateInfo(asset._animationStatePicker.Layer);
			return IsAnimPlaying(animStateInfo, asset._animationStatePicker.StateName) ? EBTNodeState.Success : EBTNodeState.Running;
		}

		private bool IsAnimPlaying(AnimatorStateInfo animStateInfo, string name)
		{
			return animStateInfo.IsName(name) && animStateInfo.normalizedTime >= 1.0f;
		}
	}
}
