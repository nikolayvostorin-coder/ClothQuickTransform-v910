using System;

namespace ToolBox
{
	// Token: 0x0200000B RID: 11
	public class WeakReference<T> : WeakReference
	{
		// Token: 0x0600003A RID: 58 RVA: 0x000029F4 File Offset: 0x00000BF4
		public WeakReference(T reference)
			: base(reference)
		{
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002A02 File Offset: 0x00000C02
		public new T Target
		{
			get
			{
				return (T)((object)base.Target);
			}
		}
	}
}
