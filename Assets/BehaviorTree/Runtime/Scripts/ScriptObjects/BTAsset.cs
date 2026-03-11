
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	public interface IBTData
	{
	}

	[Serializable]
	public class BTGraphAssetData
	{
		[SerializeField]
		private string _name = string.Empty;

		[SerializeField]
		private Vector2 _position = Vector2.zero;

		[SerializeField]
		[TextArea]
		private string _description = string.Empty;

		public BTGraphAssetData(Vector2 position, string name, string description)
		{
			_position = position;
			_name = name;
			_description = description;
		}

		public string Name => _name;
		public Vector2 Position
		{
			get => _position;
			set => _position = value;
		}

		public string Description => _description;
	}
	[Serializable]
	public class BTAsset : ScriptableObject, IBTData
	{
		//public BTCompositeAsset _parent;
		public BTGraphAssetData _graphdata;
		public List<BTDecoratorAsset> _decorators;
		public List<BTServiceAsset> _services;
		public EObserverAborts _observerAborts;
		public bool DelAttacher(IBTData data)
		{
			if (data == null) return false;
			if (data is BTDecoratorAsset deco) { return _decorators.Remove(deco); }
			else if (data is BTServiceAsset serv) { return _services.Remove(serv); }
			return false;
		}

		public void AddAttacher(IBTData data)
		{
			if (data == null) return;
			if (data is BTDecoratorAsset deco) AddDeco(deco);
			else if (data is BTServiceAsset serv) AddServ(serv);
		}

		public void AddDeco(BTDecoratorAsset deco)
		{
			if (_decorators == null) _decorators = new List<BTDecoratorAsset>();
			_decorators.Add(deco);
		}
		public void AddServ(BTServiceAsset serv)
		{
			if (_services == null) _services = new List<BTServiceAsset>();
			_services.Add(serv);
		}
	}

	[Serializable]
	public class BTSerializableAttacher
	{
		public string name;
		public IBTData task;

		public BTSerializableAttacher(string name, IBTData decorator)
		{
			this.name = name;
			this.task = decorator;
		}
	}
}
