using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace ToolBox.Extensions
{
	// Token: 0x02000011 RID: 17
	internal static class ReflectionExtensions
	{
		// Token: 0x06000075 RID: 117 RVA: 0x00004050 File Offset: 0x00002250
		public static void SetPrivateExplicit<T>(this T self, string name, object value)
		{
			ReflectionExtensions.MemberKey key = new ReflectionExtensions.MemberKey(typeof(T), name);
			FieldInfo info;
			if (!ReflectionExtensions._fieldCache.TryGetValue(key, out info))
			{
				info = key.type.GetField(key.name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
				ReflectionExtensions._fieldCache.Add(key, info);
			}
			info.SetValue(self, value);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000040AC File Offset: 0x000022AC
		public static void SetPrivate(this object self, string name, object value)
		{
			ReflectionExtensions.MemberKey key = new ReflectionExtensions.MemberKey(self.GetType(), name);
			FieldInfo info;
			if (!ReflectionExtensions._fieldCache.TryGetValue(key, out info))
			{
				info = key.type.GetField(key.name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
				ReflectionExtensions._fieldCache.Add(key, info);
			}
			info.SetValue(self, value);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00004100 File Offset: 0x00002300
		public static object GetPrivateExplicit<T>(this T self, string name)
		{
			ReflectionExtensions.MemberKey key = new ReflectionExtensions.MemberKey(typeof(T), name);
			FieldInfo info;
			if (!ReflectionExtensions._fieldCache.TryGetValue(key, out info))
			{
				info = key.type.GetField(key.name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
				ReflectionExtensions._fieldCache.Add(key, info);
			}
			return info.GetValue(self);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000415C File Offset: 0x0000235C
		public static object GetPrivate(this object self, string name)
		{
			ReflectionExtensions.MemberKey key = new ReflectionExtensions.MemberKey(self.GetType(), name);
			FieldInfo info;
			if (!ReflectionExtensions._fieldCache.TryGetValue(key, out info))
			{
				info = key.type.GetField(key.name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
				ReflectionExtensions._fieldCache.Add(key, info);
			}
			return info.GetValue(self);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000041B0 File Offset: 0x000023B0
		public static void SetPrivateProperty(this object self, string name, object value)
		{
			ReflectionExtensions.MemberKey key = new ReflectionExtensions.MemberKey(self.GetType(), name);
			PropertyInfo info;
			if (!ReflectionExtensions._propertyCache.TryGetValue(key, out info))
			{
				info = key.type.GetProperty(key.name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
				ReflectionExtensions._propertyCache.Add(key, info);
			}
			info.SetValue(self, value, null);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00004204 File Offset: 0x00002404
		public static object GetPrivateProperty(this object self, string name)
		{
			ReflectionExtensions.MemberKey key = new ReflectionExtensions.MemberKey(self.GetType(), name);
			PropertyInfo info;
			if (!ReflectionExtensions._propertyCache.TryGetValue(key, out info))
			{
				info = key.type.GetProperty(key.name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
				ReflectionExtensions._propertyCache.Add(key, info);
			}
			return info.GetValue(self, null);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004258 File Offset: 0x00002458
		public static void SetPrivate(this Type self, string name, object value)
		{
			ReflectionExtensions.MemberKey key = new ReflectionExtensions.MemberKey(self, name);
			FieldInfo info;
			if (!ReflectionExtensions._fieldCache.TryGetValue(key, out info))
			{
				info = key.type.GetField(key.name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
				ReflectionExtensions._fieldCache.Add(key, info);
			}
			info.SetValue(null, value);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000042A8 File Offset: 0x000024A8
		public static object GetPrivate(this Type self, string name)
		{
			ReflectionExtensions.MemberKey key = new ReflectionExtensions.MemberKey(self, name);
			FieldInfo info;
			if (!ReflectionExtensions._fieldCache.TryGetValue(key, out info))
			{
				info = key.type.GetField(key.name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
				ReflectionExtensions._fieldCache.Add(key, info);
			}
			return info.GetValue(null);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000042F4 File Offset: 0x000024F4
		public static void SetPrivateProperty(this Type self, string name, object value)
		{
			ReflectionExtensions.MemberKey key = new ReflectionExtensions.MemberKey(self, name);
			PropertyInfo info;
			if (!ReflectionExtensions._propertyCache.TryGetValue(key, out info))
			{
				info = key.type.GetProperty(key.name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
				ReflectionExtensions._propertyCache.Add(key, info);
			}
			info.SetValue(null, value, null);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004344 File Offset: 0x00002544
		public static object GetPrivateProperty(this Type self, string name)
		{
			ReflectionExtensions.MemberKey key = new ReflectionExtensions.MemberKey(self, name);
			PropertyInfo info;
			if (!ReflectionExtensions._propertyCache.TryGetValue(key, out info))
			{
				info = key.type.GetProperty(key.name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
				ReflectionExtensions._propertyCache.Add(key, info);
			}
			return info.GetValue(null, null);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004391 File Offset: 0x00002591
		public static object CallPrivate(this object self, string name, params object[] p)
		{
			return self.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy).Invoke(self, p);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000043A8 File Offset: 0x000025A8
		public static object CallPrivate(this Type self, string name, params object[] p)
		{
			return self.GetMethod(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy).Invoke(null, p);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000043BC File Offset: 0x000025BC
		public static void LoadWith<T>(this T to, T from)
		{
			foreach (FieldInfo fi in typeof(T).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				if (fi.FieldType.IsArray)
				{
					Array arr = (Array)fi.GetValue(from);
					Array arr2 = Array.CreateInstance(fi.FieldType.GetElementType(), arr.Length);
					for (int i = 0; i < arr.Length; i++)
					{
						arr2.SetValue(arr.GetValue(i), i);
					}
				}
				else
				{
					fi.SetValue(to, fi.GetValue(from));
				}
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004468 File Offset: 0x00002668
		public static MethodInfo GetCoroutineMethod(this Type objectType, string name)
		{
			Type t = null;
			name = "+<" + name + ">";
			foreach (Type type in objectType.GetNestedTypes(BindingFlags.NonPublic))
			{
				if (type.FullName.Contains(name))
				{
					t = type;
					break;
				}
			}
			if (t != null)
			{
				return t.GetMethod("MoveNext", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			return null;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000044D0 File Offset: 0x000026D0
		public static byte[] GetResource(this Assembly a, string resourceName)
		{
			byte[] array;
			using (Stream stream = a.GetManifestResourceStream(resourceName))
			{
				byte[] arr = new byte[stream.Length];
				stream.Read(arr, 0, arr.Length);
				array = arr;
			}
			return array;
		}

		// Token: 0x04000026 RID: 38
		private static readonly Dictionary<ReflectionExtensions.MemberKey, FieldInfo> _fieldCache = new Dictionary<ReflectionExtensions.MemberKey, FieldInfo>();

		// Token: 0x04000027 RID: 39
		private static readonly Dictionary<ReflectionExtensions.MemberKey, PropertyInfo> _propertyCache = new Dictionary<ReflectionExtensions.MemberKey, PropertyInfo>();

		// Token: 0x02000026 RID: 38
		private struct MemberKey
		{
			// Token: 0x06000141 RID: 321 RVA: 0x00008EFF File Offset: 0x000070FF
			public MemberKey(Type inType, string inName)
			{
				this.type = inType;
				this.name = inName;
				this._hashCode = this.type.GetHashCode() ^ this.name.GetHashCode();
			}

			// Token: 0x06000142 RID: 322 RVA: 0x00008F2C File Offset: 0x0000712C
			public override int GetHashCode()
			{
				return this._hashCode;
			}

			// Token: 0x04000079 RID: 121
			public readonly Type type;

			// Token: 0x0400007A RID: 122
			public readonly string name;

			// Token: 0x0400007B RID: 123
			private readonly int _hashCode;
		}
	}
}
