using RR.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace MyBT
{
	public class BTMachine
	{
		Dictionary<int, IBTRoot> dic = new Dictionary<int, IBTRoot>();

		public IBTRoot CurBT;
		int curCode;


		public bool ChangeBT(int code)
		{
			if (!dic.TryGetValue(code, out var result)) return false;

			CurBT?.Reset();
			CurBT = result;
			curCode = code;
			return true;
		}

		public void ChangeBT(string btAssetPath)
		{
			var code = MyTool.StringToHashUtility.StringToHash(btAssetPath);
			if (ChangeBT(code)) return;

			var asset = MyAct.ResUtility.GetPrefab<BTRootAsset>(btAssetPath);
			var root = new BTRoot();
			root.RootInit(asset);
			dic[code] = root;

			CurBT?.Reset();
			CurBT = root;
			curCode = code;
		}

		public void Update()
		{
			var delta = (uint)(Time.deltaTime * 1000);
			CurBT.Drive.Update(delta);
		}
	}


}
