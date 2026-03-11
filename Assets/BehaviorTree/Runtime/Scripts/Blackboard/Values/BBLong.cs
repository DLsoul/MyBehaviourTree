using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	[Serializable]
	public class BBLong : BBSerializableValue<long>
	{
		public override string ValueTypeString => "Long";
	}
}
