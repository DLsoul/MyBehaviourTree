using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;

namespace MyTool
{
	public static class StringToHashUtility
	{
		// FNV-1a 哈希参数：FNV offset 和 prime
		private const uint FNV_OFFSET_BASIS = 2166136261;
		private const uint FNV_PRIME = 16777619;

		public static int StringToHash(string name)
		{
			if (string.IsNullOrEmpty(name))
				return 0; // 避免空字符串返回不同哈希值

			uint hash = FNV_OFFSET_BASIS;

			for (int i = 0; i < name.Length; i++)
			{
				hash ^= name[i];      // XOR 当前字符
				hash *= FNV_PRIME;    // 乘以质数，增加分布性
			}

			return (int)hash; // Unity 的哈希返回的是 int 类型
		}
	}
}
