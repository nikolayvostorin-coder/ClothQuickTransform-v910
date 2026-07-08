using System;
using System.Collections.Generic;

namespace ToolBox.Extensions
{
	// Token: 0x02000017 RID: 23
	public class LambdaComparer<T> : IEqualityComparer<T>
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x00005065 File Offset: 0x00003265
		public LambdaComparer(Func<T, T, bool> compareFunc)
		{
			this._compareFunc = compareFunc;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00005074 File Offset: 0x00003274
		public bool Equals(T x, T y)
		{
			return this._compareFunc(x, y);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00005083 File Offset: 0x00003283
		public int GetHashCode(T obj)
		{
			return EqualityComparer<T>.Default.GetHashCode(obj);
		}

		// Token: 0x0400002F RID: 47
		private readonly Func<T, T, bool> _compareFunc;
	}
}
