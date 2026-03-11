using PlasticPipe.PlasticProtocol.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{

	public class BTGraphComposite<T> : IBTGraphNodeInfo where T : BTCompositeAsset
	{
		IBTGraphNodeInfo bind;
		public string Name => bind.Name;

		public BTNodeType NodeType => bind.NodeType;

		public (BTPortCapacity In, BTPortCapacity Out) Capacity => bind.Capacity;

		public BTGraphComposite()
		{
			bind = BTGraphNodeFactory.CreateNodeInfo<T>();
		}
	}

	public class BTGraphNodeComposite<T> : BTGraphNode<BTGraphComposite<T>> where T : BTCompositeAsset
	{
		public BTGraphNodeComposite(BTGraphInitParamsNode initParams) : base(initParams)
		{

		}
	}

	public class BTGraphRoot : IBTGraphNodeInfo
	{
		public string Name => "Root";

		public BTNodeType NodeType => BTNodeType.Root;

		public (BTPortCapacity In, BTPortCapacity Out) Capacity => (BTPortCapacity.None, BTPortCapacity.Single);
	}
}
