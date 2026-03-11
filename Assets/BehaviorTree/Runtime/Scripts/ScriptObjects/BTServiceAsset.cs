using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	[Serializable]
	public abstract class BTServiceAsset : ScriptableObject, IBTData
	{
		//ms
		public uint TickInterval = 100;
		public string Name;
	}
}
