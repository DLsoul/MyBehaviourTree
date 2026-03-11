using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	[Serializable]
	public class BTCompositeAsset : BTAsset
	{
		public List<BTAsset> _children;
	}
}
