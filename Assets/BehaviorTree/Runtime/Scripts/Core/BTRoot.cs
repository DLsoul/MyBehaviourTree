using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyBT
{
	public interface IBTRoot
	{
		BTRootAsset Asset { get; }
		IBTNode MainNode { get; }

		//ms
		uint RunTime { get; }

		BTDrive Drive { get; }
		RuntimeBlackboard Blackboard { get; }
		BTRuntimeContext Context { get; set; }
		void Reset();
	}

	[Serializable]
	public class BTRoot : IBTRoot
	{
		uint deltaTime;
		public IBTNode MainNode { get; set; }
		public uint RunTime { get => deltaTime; set => deltaTime = value; }

		[SerializeField]
		private BTRootAsset m_asset;
		public BTRootAsset Asset { get => m_asset; set { m_asset = value; DealAsset(); } }

		private BTDrive m_drive;
		public BTDrive Drive { get => m_drive; set => m_drive = value; }

		public RuntimeBlackboard Blackboard { get => Context.Blackboard; }
		public BTRuntimeContext Context { get; set; }

		//记录深度遍历顺序
		int _dfstime = 0;
		int _dfsOut = 0;
		public void DealAsset()
		{
			var mainAsset = m_asset._mainAsset;
			_dfstime = 0; _dfsOut = 0;
			MainNode = InitNodeAsset(mainAsset);
		}

		BTNode InitNodeAsset(BTAsset asset)
		{
			var node = BTFactory.CreateBT(asset);
			node.SetRoot(this);
			node.DFSInTime = _dfstime++;
			//Debug.Log($"node:{asset._graphdata.Name}  dfsIn:{node.DFSInTime}");
			if (!(node is IBTCompositeNode composite)) return NodeOutDFS(node);

			composite.Children = new List<IBTNode>();
			var childrenAsset = (asset as BTCompositeAsset)?._children ?? null;
			if (childrenAsset == null) return NodeOutDFS(node);

			//bool isParaller = node is IBTParallerNode;
			for (int i = 0; i < childrenAsset.Count; i++)
			{
				BTNode itemNode = InitNodeAsset(childrenAsset[i]);
				itemNode.Parent = composite;
				itemNode.LocalIdx = i;
				composite.Children.Add(itemNode);
			}

			return NodeOutDFS(node);
		}

		BTNode NodeOutDFS(BTNode node)
		{
			node.DFSOutTime = _dfsOut++;
			return node;
		}

		public void RuntimeInit(BTDrive drive, BTRuntimeContext context)
		{
			Context = context;
			if (MainNode == null) return;
			Drive = drive;
			MainNode.Init(context);
		}

		public void Reset()
		{
			RunTime = 0;
			m_drive.Reset();
		}
	}
}
