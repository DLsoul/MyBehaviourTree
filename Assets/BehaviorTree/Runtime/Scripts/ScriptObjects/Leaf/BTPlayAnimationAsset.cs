using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	[Serializable]
	public class AnimationStatePicker
	{
		[SerializeField]
		private string _stateName = string.Empty;

		[SerializeField]
		private int _layer = 0;

		public string StateName => _stateName;
		public int Layer => _layer;
	}
	public class BTPlayAnimationAsset : BTAsset
	{
		[SerializeField]
		public AnimationStatePicker _animationStatePicker;

		[SerializeField]
		public bool _nonBlocking = false;

		[SerializeField]
		public float _startTime = 0.0f;
	}
}
