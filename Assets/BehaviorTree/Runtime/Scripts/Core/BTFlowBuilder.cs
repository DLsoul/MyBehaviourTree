using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	/// <summary>
	/// to do
	/// 函数式动态创建行为树
	/// </summary>
	public class BTFlowBuilder
	{
		IBTRoot root;

		public BTFlowBuilder Sequence()
		{
			return this;
		}

		public IBTRoot Build()
		{
			return root;
		}
	}
}
