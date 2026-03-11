
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor.Experimental.GraphView;

namespace MyBT
{
	public class BTDecoratorSearchWindow : BTSearchWindowBase
	{
		protected override Func<Type, bool> ItemFilterPredicate => type =>
												typeof(BTDecoratorAsset).IsAssignableFrom(type)
												&& !type.IsAbstract
												//&& type != typeof(BTTaskBase)
												&& !type.IsGenericType;

		protected override string BuiltInItemNamePrefix => "BTDeco";

		protected override List<SearchTreeEntry> CreateSearchTreeTopLevelEntries(SearchWindowContext context)
		{
			return new List<SearchTreeEntry>()
			{
				new SearchTreeGroupEntry(new UnityEngine.GUIContent("Add Decorator")),
			};
		}
	}
}
