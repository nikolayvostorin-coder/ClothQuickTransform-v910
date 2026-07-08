using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Studio;
using UnityEngine;

namespace ToolBox.Extensions
{
	// Token: 0x02000013 RID: 19
	internal static class VariousExtensions
	{
		// Token: 0x0600008E RID: 142 RVA: 0x00004868 File Offset: 0x00002A68
		public static void Resize<T>(this List<T> self, int newSize)
		{
			int diff = self.Count - newSize;
			if (diff < 0)
			{
				while (self.Count != newSize)
				{
					self.Add(default(T));
				}
				return;
			}
			if (diff > 0)
			{
				while (self.Count != newSize)
				{
					self.RemoveRange(newSize, diff);
				}
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000048B4 File Offset: 0x00002AB4
		public static int IndexOf<T>(this T[] self, T obj)
		{
			for (int i = 0; i < self.Length; i++)
			{
				if (self[i].Equals(obj))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000048F0 File Offset: 0x00002AF0
		public static void AddRange<T, T2>(this IDictionary<T, T2> self, IDictionary<T, T2> toAdd)
		{
			foreach (KeyValuePair<T, T2> pair in toAdd)
			{
				self.Add(pair.Key, pair.Value);
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004948 File Offset: 0x00002B48
		public static bool IsVisible(this TreeNodeObject self)
		{
			if (self.parent != null)
			{
				return self.visible && self.parent.IsVisible();
			}
			return self.visible;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004974 File Offset: 0x00002B74
		public static int LastIndexOf(this byte[] self, byte[] needle)
		{
			int limit = needle.Length - 1;
			for (int i = self.Length - 1; i > limit; i--)
			{
				int i2 = i;
				int j = needle.Length - 1;
				while (j >= 0 && self[i2] == needle[j])
				{
					i2--;
					j--;
				}
				if (j == -1)
				{
					return i2 + 1;
				}
			}
			return -1;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000049BE File Offset: 0x00002BBE
		public static Color GetContrastingColor(this Color self)
		{
			if (0.299f * self.r + 0.587f * self.g + 0.114f * self.b > 0.5f)
			{
				return Color.black;
			}
			return Color.white;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000049F8 File Offset: 0x00002BF8
		public static void InitTransforms(this DynamicBone self)
		{
			if (VariousExtensions._initTransforms == null)
			{
				VariousExtensions._initTransforms = self.GetType().GetMethod("InitTransforms", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			VariousExtensions._initTransforms.Invoke(self, null);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004A2B File Offset: 0x00002C2B
		public static void SetupParticles(this DynamicBone self)
		{
			if (VariousExtensions._setupParticles == null)
			{
				VariousExtensions._setupParticles = self.GetType().GetMethod("SetupParticles", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			VariousExtensions._setupParticles.Invoke(self, null);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004A60 File Offset: 0x00002C60
		public static string RemoveInvalidChars(this string self)
		{
			StringBuilder builder = new StringBuilder(self);
			foreach (char c in Path.GetInvalidFileNameChars())
			{
				builder = builder.Replace(c, '_');
			}
			return builder.ToString();
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004A9C File Offset: 0x00002C9C
		public static string RelativePath(string from, string to)
		{
			if (!from.EndsWith("/") && !from.EndsWith("\\"))
			{
				from += "\\";
			}
			Uri toUri = new Uri(to);
			return Uri.UnescapeDataString(new Uri(from).MakeRelativeUri(toUri).ToString().Replace('/', '\\'));
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004AF8 File Offset: 0x00002CF8
		public static string ToBase64(this byte[] array)
		{
			StringBuilder builder = new StringBuilder();
			int i = 0;
			while (i < array.Length)
			{
				byte b = array[i++];
				int index = b >> 2;
				builder.Append(VariousExtensions._b64[index]);
				if (i < array.Length)
				{
					byte b2 = array[i++];
					index = ((int)(b & 3) << 4) | (b2 >> 4);
					builder.Append(VariousExtensions._b64[index]);
					if (i < array.Length)
					{
						byte b3 = array[i++];
						index = ((int)(b2 & 15) << 2) | (b3 >> 6);
						builder.Append(VariousExtensions._b64[index]);
						index = (int)(b3 & 63);
						builder.Append(VariousExtensions._b64[index]);
					}
				}
			}
			return builder.ToString();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004BA4 File Offset: 0x00002DA4
		public static byte[] FromBase64(this string s)
		{
			List<byte> array = new List<byte>(s.Length * 3 / 4 + 4);
			int i = 0;
			while (i < s.Length)
			{
				int num = (int)VariousExtensions._revB64[s[i++]];
				byte i2 = VariousExtensions._revB64[s[i++]];
				byte b = (byte)((num << 2) | (i2 >> 4));
				array.Add(b);
				if (i < s.Length)
				{
					byte i3 = VariousExtensions._revB64[s[i++]];
					b = (byte)(((int)i2 << 4) | (i3 >> 2));
					array.Add(b);
					if (i < s.Length)
					{
						byte i4 = VariousExtensions._revB64[s[i++]];
						b = (byte)(((int)i3 << 6) | (int)i4);
						array.Add(b);
					}
				}
			}
			return array.ToArray();
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004C78 File Offset: 0x00002E78
		public static bool IsReadable(this Texture2D self)
		{
			try
			{
				self.GetPixel(0, 0);
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004CA8 File Offset: 0x00002EA8
		public static IEnumerable<TSource> Map<TSource>(this IEnumerable<TSource> source, Func<TSource, IEnumerable<TSource>> getChildrenFunction)
		{
			List<TSource> list = source.ToList<TSource>();
			IEnumerable<TSource> results = list.AsEnumerable<TSource>();
			foreach (TSource element in list)
			{
				results = results.Concat(getChildrenFunction(element).Map(getChildrenFunction));
			}
			return results;
		}

		// Token: 0x04000028 RID: 40
		private static MethodInfo _initTransforms = null;

		// Token: 0x04000029 RID: 41
		private static MethodInfo _setupParticles = null;

		// Token: 0x0400002A RID: 42
		private static readonly char[] _b64 = new char[]
		{
			'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J',
			'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T',
			'U', 'V', 'W', 'X', 'Y', 'Z', 'a', 'b', 'c', 'd',
			'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n',
			'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x',
			'y', 'z', '0', '1', '2', '3', '4', '5', '6', '7',
			'8', '9', '-', '_'
		};

		// Token: 0x0400002B RID: 43
		private static readonly Dictionary<char, byte> _revB64 = new Dictionary<char, byte>
		{
			{ 'A', 0 },
			{ 'B', 1 },
			{ 'C', 2 },
			{ 'D', 3 },
			{ 'E', 4 },
			{ 'F', 5 },
			{ 'G', 6 },
			{ 'H', 7 },
			{ 'I', 8 },
			{ 'J', 9 },
			{ 'K', 10 },
			{ 'L', 11 },
			{ 'M', 12 },
			{ 'N', 13 },
			{ 'O', 14 },
			{ 'P', 15 },
			{ 'Q', 16 },
			{ 'R', 17 },
			{ 'S', 18 },
			{ 'T', 19 },
			{ 'U', 20 },
			{ 'V', 21 },
			{ 'W', 22 },
			{ 'X', 23 },
			{ 'Y', 24 },
			{ 'Z', 25 },
			{ 'a', 26 },
			{ 'b', 27 },
			{ 'c', 28 },
			{ 'd', 29 },
			{ 'e', 30 },
			{ 'f', 31 },
			{ 'g', 32 },
			{ 'h', 33 },
			{ 'i', 34 },
			{ 'j', 35 },
			{ 'k', 36 },
			{ 'l', 37 },
			{ 'm', 38 },
			{ 'n', 39 },
			{ 'o', 40 },
			{ 'p', 41 },
			{ 'q', 42 },
			{ 'r', 43 },
			{ 's', 44 },
			{ 't', 45 },
			{ 'u', 46 },
			{ 'v', 47 },
			{ 'w', 48 },
			{ 'x', 49 },
			{ 'y', 50 },
			{ 'z', 51 },
			{ '0', 52 },
			{ '1', 53 },
			{ '2', 54 },
			{ '3', 55 },
			{ '4', 56 },
			{ '5', 57 },
			{ '6', 58 },
			{ '7', 59 },
			{ '8', 60 },
			{ '9', 61 },
			{ '-', 62 },
			{ '_', 63 }
		};
	}
}
