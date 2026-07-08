using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace ToolBox.Extensions
{
	// Token: 0x02000012 RID: 18
	internal static class TransformExtensions
	{
		// Token: 0x06000085 RID: 133 RVA: 0x00004538 File Offset: 0x00002738
		public static string GetPathFrom(this Transform self, Transform root, bool includeRoot = false)
		{
			if (self == root)
			{
				return "";
			}
			StringBuilder path = new StringBuilder(self.name);
			Transform self2 = self.parent;
			while (self2 != null && self2 != root)
			{
				path.Insert(0, "/");
				path.Insert(0, self2.name);
				self2 = self2.parent;
			}
			if (self2 != null && includeRoot)
			{
				path.Insert(0, "/");
				path.Insert(0, root.name);
			}
			return path.ToString();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000045CB File Offset: 0x000027CB
		public static bool IsChildOf(this Transform self, string parent)
		{
			while (self != null)
			{
				if (self.name.Equals(parent))
				{
					return true;
				}
				self = self.parent;
			}
			return false;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000045F4 File Offset: 0x000027F4
		public static string GetPathFrom(this Transform self, string root, bool includeRoot = false)
		{
			if (self.name.Equals(root))
			{
				return "";
			}
			StringBuilder path = new StringBuilder(self.name);
			Transform self2 = self.parent;
			while (self2 != null && !self2.name.Equals(root))
			{
				path.Insert(0, "/");
				path.Insert(0, self2.name);
				self2 = self2.parent;
			}
			if (self2 != null && includeRoot)
			{
				path.Insert(0, "/");
				path.Insert(0, root);
			}
			return path.ToString();
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000468C File Offset: 0x0000288C
		public static List<int> GetListPathFrom(this Transform self, Transform root)
		{
			List<int> path = new List<int>();
			Transform self2 = self;
			while (self2 != root)
			{
				path.Add(self2.GetSiblingIndex());
				self2 = self2.parent;
			}
			path.Reverse();
			return path;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000046C8 File Offset: 0x000028C8
		public static Transform Find(this Transform self, List<int> path)
		{
			Transform self2 = self;
			for (int i = 0; i < path.Count; i++)
			{
				self2 = self2.GetChild(path[i]);
			}
			return self2;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000046F8 File Offset: 0x000028F8
		public static Transform FindDescendant(this Transform self, string name)
		{
			if (self.name.Equals(name))
			{
				return self;
			}
			foreach (object obj in self)
			{
				Transform res = ((Transform)obj).FindDescendant(name);
				if (res != null)
				{
					return res;
				}
			}
			return null;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000476C File Offset: 0x0000296C
		public static Transform GetFirstLeaf(this Transform self)
		{
			while (self.childCount != 0)
			{
				self = self.GetChild(0);
			}
			return self;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00004784 File Offset: 0x00002984
		public static Transform GetDeepestLeaf(this Transform self)
		{
			int d = -1;
			Transform res = null;
			foreach (object obj in self)
			{
				int resD;
				Transform resT = TransformExtensions.GetDeepestLeaf((Transform)obj, 0, out resD);
				if (resD > d)
				{
					d = resD;
					res = resT;
				}
			}
			return res;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000047EC File Offset: 0x000029EC
		private static Transform GetDeepestLeaf(Transform t, int depth, out int resultDepth)
		{
			if (t.childCount == 0)
			{
				resultDepth = depth;
				return t;
			}
			Transform res = null;
			int d = 0;
			foreach (object obj in t)
			{
				int resD;
				Transform resT = TransformExtensions.GetDeepestLeaf((Transform)obj, depth + 1, out resD);
				if (resD > d)
				{
					d = resD;
					res = resT;
				}
			}
			resultDepth = d;
			return res;
		}
	}
}
