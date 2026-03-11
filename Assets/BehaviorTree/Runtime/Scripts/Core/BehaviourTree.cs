
using MyAct;
using RR.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	/// <summary>
	/// 暂时用unity的函数初始化 start awake
	/// 后续为了确定性需要改由逻辑帧内初始化
	/// </summary>
	public partial class BehaviourTree : MonoBehaviour
	{
		public BTRoot root;
		public uint driveInterval;
		BTMachine machine;

		private uint treeID;
		public uint ListDictKey { get => treeID; set => treeID = value; }

		bool needInitByEntity;
		private void Start()
		{
			Init();
		}

		public void Init(bool treeDirectStart = true)
		{
			var asset = root?.Asset;
			if (asset == null) return;

			treeID = BehaviorTreeManager.Instance.CreateID();

			root.RootInit(root.Asset, gameObject);
			root.Drive.TickInterval = driveInterval;
			//machine = new BTMachine();
			//machine.AddRoot(root);
			//machine.ChangeBT();

			if (treeDirectStart) BehaviorTreeManager.Instance.AddTree(this);
		}

		private void OnEnable()
		{
			if (treeID == 0) return;
			BehaviorTreeManager.Instance.AddTree(this);
		}

		private void OnDisable()
		{
			BehaviorTreeManager.Instance.RemoveTree(this);
		}

		public void LogicUpdate()
		{
			if (root == null) return;
			var delta = (uint)(Time.deltaTime * 1000);
			root.Drive.Update(delta);
		}

	}

	public partial class BehaviourTree : IListDictObj<uint>
	{
		public void RefreshLDO(IListDictObj<uint> newobj)
		{
		}

		public void ApplyAddLDO()
		{
		}

		public void ApplyRemoveLDO()
		{
		}

		public void OnIdxChange(int newIdx)
		{
		}
	}

	public class BehaviorTreeManager : SingletonBase<BehaviorTreeManager>, IGameMod
	{

		IDComp idCreator = new IDComp();
		ListDict<uint, BehaviourTree> trees;

		public BehaviorTreeManager()
		{
			trees = new ListDict<uint, BehaviourTree>(64);
		}

		public uint CreateID()
		{
			return idCreator.CreateID();
		}
		public void AddTree(BehaviourTree tree)
		{
			if (tree == null) return;
			var treeId = idCreator.CreateID();
			if (trees.ContainsKey(treeId)) throw new Exception($"behaviour tree id {tree.ListDictKey} 重复");
			trees.AddObj(tree, out _);

			MyAct.DebugTool.Log($"add tree:{tree.gameObject.name}  cur count:{trees.Count}");
		}

		public void RemoveTree(BehaviourTree tree)
		{
			if (tree == null) return;
			trees.RemoveObj(tree.ListDictKey, out _);
			DebugTool.Log($"remove tree:{tree.gameObject.name}  cur count:{trees.Count}");
		}

		public void LogicUpdate()
		{
			for (int i = 0; i < trees.Count; i++)
			{
				trees[i].LogicUpdate();
			}
		}

		public void ResetState()
		{
			idCreator.Init();
			trees.Clear();
		}
	}

}
