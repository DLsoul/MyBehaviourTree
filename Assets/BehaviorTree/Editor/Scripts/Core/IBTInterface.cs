using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	public interface IBTOrderable
	{
		int x { get; }
		int y { get; }
	}
	public interface IInteractable
	{
		//Action MoveStarted { get; set; }
		//Action MoveEnded { get; set; }
		Action Selected { get; set; }
	}
	//public interface IBTIdentifiable
	//{
	//	string Guid { get; }
	//}
	public interface IBTGraphNode
	{
		IBTGraphNode Parent { get; }
		List<IBTGraphNode> ChildNodes { get; }
		BTAsset Asset { get; set; }
		void OnCreate(BTRootAsset designContainer, Vector2 position);
		void OnMove(BTRootAsset designContainer, Vector2 moveDelta);
		void OnConnect(BTRootAsset designContainer, IBTGraphNode parent);
		void OnDelete(BTRootAsset designContainer);
	}

	public interface IBTLifeCycleReceiver
	{
		string Name { get; }

		void Init(BTRuntimeContext context);
		EBTNodeState Tick();
		void TreeEval();
		void Abort();
	}
	public enum BTPortCapacity
	{
		None,
		Single,
		Multi
	}
	public interface IBTGraphNodeInfo
	{
		string Name { get; }
		BTNodeType NodeType { get; }
		(BTPortCapacity In, BTPortCapacity Out) Capacity { get; }
	}
}
