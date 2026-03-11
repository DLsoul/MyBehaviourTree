using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{

	[BTGraphNodeAssetRoute(typeof(BTParallerAsset))]
	public class BTGraphParallel : IBTGraphNodeInfo
	{
		public string Name => "Parallel";

		public BTNodeType NodeType => BTNodeType.Parallel;

		public (BTPortCapacity In, BTPortCapacity Out) Capacity => (BTPortCapacity.Single, BTPortCapacity.Multi);
	}
}
