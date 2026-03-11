using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	[BTGraphNodeAssetRoute(typeof(BTSelectAsset))]
	public class BTGraphSelector : IBTGraphNodeInfo
	{
		public string Name => "Selector";

		public BTNodeType NodeType => BTNodeType.Selector;

		public (BTPortCapacity In, BTPortCapacity Out) Capacity => (BTPortCapacity.Single, BTPortCapacity.Multi);
	}
}
