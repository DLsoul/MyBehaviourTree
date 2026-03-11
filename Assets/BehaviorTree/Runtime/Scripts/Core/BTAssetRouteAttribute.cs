using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	public class BTAssetRouteAttribute : Attribute
	{
		public Type assetType;
		public BTAssetRouteAttribute(Type assetType) { this.assetType = assetType; }
	}

	public class BTGraphNodeAssetRouteAttribute : Attribute
	{
		public Type assetType;
		public BTGraphNodeAssetRouteAttribute(Type assetType)
		{
			this.assetType = assetType;
		}
	}
}
