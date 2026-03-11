using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	public static class BTFactory
	{
		static Dictionary<Type, Type> assetTypeDic;

		static void InitAssetType()
		{
			assetTypeDic = new Dictionary<Type, Type>();
			var all = ReflectionUtility.GetImplementationsOf(typeof(BTCommon));
			foreach (var type in all)
			{
				var arrs = type.GetCustomAttributes(typeof(BTAssetRouteAttribute), true);
				foreach (var attr in arrs)
				{
					var c = attr as BTAssetRouteAttribute;
					if (c == null) continue;
					var bindT = c.assetType;
					if (!assetTypeDic.ContainsKey(bindT))
					{
						assetTypeDic[bindT] = type;
					}
					else
					{
						var old = assetTypeDic[bindT];
						//如果是旧的子类就更新
						if (type.IsSubclassOf(old))
						{
							assetTypeDic[bindT] = type;
						}
					}
				}
			}
		}

		public static T NewBT<T>(Type assetType) where T : IBTCommon
		{
			if (assetTypeDic == null) InitAssetType();
			if (!assetTypeDic.TryGetValue(assetType, out var btType)) throw new Exception($"不存在绑定{assetType.Name}的BTCommon");

			var result = Activator.CreateInstance(btType);
			return (T)result;
		}

		public static BTNode CreateBT(Type assetType, BTRuntimeContext context)
		{
			var result = NewBT<BTNode>(assetType);
			result.Init(context);
			return result;
		}

		public static BTNode CreateBT(BTAsset asset)
		{
			var type = asset.GetType();
			var result = NewBT<BTNode>(type);
			result.Asset = asset;
			return result;
		}

		public static TResult CreateBT<TResult, TAsset>(TAsset asset)
			where TResult : BTNode, new()
			where TAsset : BTAsset
		{
			var result = new TResult();
			result.Asset = asset;
			return result;
		}

		public static BTNode CreateBT(BTAsset asset, BTRuntimeContext context)
		{
			var result = CreateBT(asset);
			result.Init(context);
			return result;
		}

		public static IBTDecorator CreateDeco(BTDecoratorAsset asset)
		{
			var type = asset.GetType();
			var result = NewBT<IBTDecorator>(type);
			result.Asset = asset;
			return result;
		}

		public static IBTService CreateService(BTServiceAsset asset)
		{
			var type = asset.GetType();
			var result = NewBT<IBTService>(type);
			result.Asset = asset;
			return result;
		}

		public static T RuntimeCreateBT<T>(BTRuntimeContext context) where T : BTNode, new()
		{
			var result = new T();
			result.Init(context);
			return result;
		}
	}
}
