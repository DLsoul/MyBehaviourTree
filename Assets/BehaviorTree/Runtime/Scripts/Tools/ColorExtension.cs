using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	public static class ColorExtension
	{
		public static UnityEngine.Color Create(float v) => new UnityEngine.Color(v / 255f, v / 255f, v / 255f);
	}
}
