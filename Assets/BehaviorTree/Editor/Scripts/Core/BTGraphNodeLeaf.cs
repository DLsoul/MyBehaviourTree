using Codice.CM.Common.Tree;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	public class BTGraphLeaf<T> : IBTGraphNodeInfo where T : BTAsset
	{
		public BTAsset _task;

		public string Name => _task.name;

		public BTNodeType NodeType => BTNodeType.Leaf;

		public (BTPortCapacity In, BTPortCapacity Out) Capacity => (BTPortCapacity.Single, BTPortCapacity.None);

		public BTGraphLeaf()
		{ }
	}
	public class BTGraphNodeLeaf<T> : BTGraphNode<BTGraphLeaf<T>> where T : BTAsset
	{
		
		// Invoked by BTGraphNodeFactory using Reflection
		public BTGraphNodeLeaf(BTGraphInitParamsNodeLeaf initParams) : base(initParams)
		{
			_nodeAction._task = initParams.task;
		}

		protected override string MainContentStyleClassName => "task";
	}
}
