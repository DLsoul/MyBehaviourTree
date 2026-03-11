using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	[BTGraphNodeAssetRoute(typeof(BTSequencerAsset))]
	public class BTGraphSequencer : IBTGraphNodeInfo
	{
		public string Name => "Sequencer";

		public BTNodeType NodeType => BTNodeType.Sequencer;

		public (BTPortCapacity In, BTPortCapacity Out) Capacity => (BTPortCapacity.Single, BTPortCapacity.Multi);
	}
}
