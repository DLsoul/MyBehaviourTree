using MyBT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	[Serializable]
	public class BTParallerAsset : BTCompositeAsset
	{
		public EBTParallerReturn sucReturn;
		public EBTParallerReturn failReturn;
		public int sucTriggerCount;
		public int failTriggerCount;
	}
}
