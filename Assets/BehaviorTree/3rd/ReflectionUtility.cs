using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MyBT
{
	public static class ReflectionUtility
	{
#if !NETFX_CORE
		private const BindingFlags flagsEverything = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
#endif

		///Assemblies
		private static List<Assembly> _loadedAssemblies;

		private static List<Assembly> loadedAssemblies
		{
			get
			{
				if (_loadedAssemblies == null)
				{
#if NETFX_CORE
				    _loadedAssemblies = new List<Assembly>();
		 		    var folder = Windows.ApplicationModel.Package.Current.InstalledLocation;
				    var folderFilesAsync = folder.GetFilesAsync();
				    folderFilesAsync.AsTask().Wait();

				    foreach (var file in folderFilesAsync.GetResults()){
				        if (file.FileType == ".dll" || file.FileType == ".exe"){
				            try
				            {
				                var filename = file.Name.Substring(0, file.Name.Length - file.FileType.Length);
				                AssemblyName name = new AssemblyName { Name = filename };
				                Assembly asm = Assembly.Load(name);
				                _loadedAssemblies.Add(asm);
				            }
				            catch { continue; }
				        }
				    }

#else

					_loadedAssemblies = AppDomain.CurrentDomain.GetAssemblies().ToList();

#endif
				}

				return _loadedAssemblies;
			}
		}

		public static T RTGetAttribute<T>(this Type type, bool inherited) where T : Attribute
		{
#if NETFX_CORE
			return (T)type.GetTypeInfo().GetCustomAttributes(typeof(T), inherited).FirstOrDefault();
#else
			return (T)type.GetCustomAttributes(typeof(T), inherited).FirstOrDefault();
#endif
		}


		private static readonly Dictionary<Type, Type[]> subTypesMap = new Dictionary<Type, Type[]>();

		/// <summary>
		/// 获取类型所有子类型
		/// </summary>
		/// <param name="type"></param>
		/// <returns></returns>
		public static Type[] GetImplementationsOf(Type type, Func<Type, bool> check = null)
		{
			if (subTypesMap.TryGetValue(type, out var result))
			{
				return result;
			}

			var temp = new List<Type>();
			foreach (var asm in loadedAssemblies)
			{
				try
				{
					temp.AddRange(asm.RTGetExportedTypes().Where(t => type.RTIsAssignableFrom(t) && !t.RTIsAbstract() && (check?.Invoke(t) ?? true)));
				}
				catch
				{
					continue;
				}
			}

			return subTypesMap[type] = temp.ToArray();
		}

		private static Type[] RTGetExportedTypes(this Assembly asm)
		{
#if NETFX_CORE
			return asm.ExportedTypes.ToArray();
#else
			return asm.GetExportedTypes();
#endif
		}


		///----------------------------------------------------------------------------------------------

		///----------------------------------------------------------------------------------------------
		///
		///<summary>Given a root object and a relative member path, returns the object that contains the leaf member</summary>
		public static object GetRelativeMemberParent(object root, string path)
		{
			if (root == null || string.IsNullOrEmpty(path)) { return null; }
			var parts = path.Split('.');
			if (parts.Length == 1) { return root; }
			var member = root.GetType().RTGetFieldOrProp(parts[0]);
			if (member == null) { return null; }
			root = member.RTGetFieldOrPropValue(root);
			return GetRelativeMemberParent(root, string.Join(".", parts, 1, parts.Length - 1));
		}
		public static MemberInfo RTGetFieldOrProp(this Type type, string name)
		{
			MemberInfo result = type.RTGetField(name);
			if (result == null) { result = type.RTGetProperty(name); }
			return result;
		}


		//Is property static?
		public static bool RTIsStatic(this PropertyInfo propertyInfo)
		{
			return ((propertyInfo.CanRead && propertyInfo.RTGetGetMethod().IsStatic) || (propertyInfo.CanWrite && propertyInfo.RTGetSetMethod().IsStatic));
		}

		public static bool RTIsAbstract(this Type type)
		{
#if NETFX_CORE
			return type.GetTypeInfo().IsAbstract;
#else
			return type.IsAbstract;
#endif
		}

		public static bool RTIsSubclassOf(this Type type, Type other)
		{
#if NETFX_CORE
			return type.GetTypeInfo().IsSubclassOf(other);
#else
			return type.IsSubclassOf(other);
#endif
		}

		public static bool RTIsAssignableFrom(this Type type, Type second)
		{
#if NETFX_CORE
			return type.GetTypeInfo().IsAssignableFrom(second.GetTypeInfo());
#else
			return type.IsAssignableFrom(second);
#endif
		}

		public static FieldInfo RTGetField(this Type type, string name)
		{
#if NETFX_CORE
			return type.GetRuntimeFields().FirstOrDefault(f => f.Name == name);
#else
			return type.GetField(name, flagsEverything);
#endif
		}

		public static PropertyInfo RTGetProperty(this Type type, string name)
		{
#if NETFX_CORE
			return type.GetRuntimeProperties().FirstOrDefault(p => p.Name == name);
#else
			return type.GetProperty(name, flagsEverything);
#endif
		}

		public static MethodInfo RTGetMethod(this Type type, string name)
		{
#if NETFX_CORE
			return type.GetRuntimeMethods().FirstOrDefault(m => m.Name == name);
#else
			return type.GetMethod(name, flagsEverything);
#endif
		}

		public static FieldInfo[] RTGetFields(this Type type)
		{
#if NETFX_CORE
			return type.GetRuntimeFields().ToArray();
#else
			return type.GetFields(flagsEverything);
#endif
		}

		public static PropertyInfo[] RTGetProperties(this Type type)
		{
#if NETFX_CORE
			return type.GetRuntimeProperties().ToArray();
#else
			return type.GetProperties(flagsEverything);
#endif
		}

		public static MethodInfo RTGetGetMethod(this PropertyInfo prop)
		{
#if NETFX_CORE
			return prop.GetMethod;
#else
			return prop.GetGetMethod();
#endif
		}

		public static MethodInfo RTGetSetMethod(this PropertyInfo prop)
		{
#if NETFX_CORE
			return prop.SetMethod;
#else
			return prop.GetSetMethod();
#endif
		}

		public static Type RTReflectedType(this Type type)
		{
#if NETFX_CORE
			return type.GetTypeInfo().DeclaringType; //no way to get ReflectedType here that I know of...
#else
			return type.ReflectedType;
#endif
		}

		public static Type RTReflectedType(this MemberInfo member)
		{
#if NETFX_CORE
			return member.DeclaringType; //no way to get ReflectedType here that I know of...
#else
			return member.ReflectedType;
#endif
		}

		public static T RTGetAttribute<T>(this MemberInfo member, bool inherited) where T : Attribute
		{
#if NETFX_CORE
			return (T)member.GetCustomAttributes(typeof(T), inherited).FirstOrDefault();
#else
			return (T)member.GetCustomAttributes(typeof(T), inherited).FirstOrDefault();
#endif
		}

		public static bool RTIsDefined<T>(this MemberInfo member, bool inherited) where T : Attribute
		{
#if NETFX_CORE
			return member.IsDefined(typeof(T), inherited);
#else
			return member.IsDefined(typeof(T), inherited);
#endif
		}

		///<summary>Creates a delegate out of Method for target instance</summary>
		public static T RTCreateDelegate<T>(this MethodInfo method, object instance)
		{
#if NETFX_CORE
			return (T)(object)method.CreateDelegate(typeof(T), instance);
#else
			return (T)(object)Delegate.CreateDelegate(typeof(T), instance, method);
#endif
		}

		public static object RTGetFieldOrPropValue(this MemberInfo member, object instance, int index = -1)
		{
			if (member is FieldInfo) { return (member as FieldInfo).GetValue(instance); }
			if (member is PropertyInfo) { return (member as PropertyInfo).GetValue(instance, index == -1 ? null : new object[] { index }); }
			return null;
		}

	}
}
