using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyAct
{

	public static class DebugTool
	{
		public static void Log(string message)
		{
#if UNITY_LOG
			Debug.Log(message);
#endif
		}

		public static void LogWarning(string msg)
		{
#if UNITY_LOG
			Debug.LogWarning(msg);
#endif
		}
		public static void LogError(string msg)
		{
#if UNITY_LOG
			Debug.LogError(msg);
#endif
		}

		public static void LogColor(string msg, Color color)
		{
#if UNITY_LOG

			Debug.Log($"<color=#{UnityEngine.ColorUtility.ToHtmlStringRGBA(color)}>{msg}</color>");
#endif
		}
	}
}
