using System;

namespace ToolBox
{
	// Token: 0x0200000C RID: 12
	public class HashedWeakReference<T> : WeakReference<T>
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00002A0F File Offset: 0x00000C0F
		public HashedWeakReference(T reference)
			: base(reference)
		{
			this._hashCode = reference.GetHashCode();
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002A2B File Offset: 0x00000C2B
		public override int GetHashCode()
		{
			return this._hashCode;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002A33 File Offset: 0x00000C33
		public override bool Equals(object obj)
		{
			return obj != null && this._hashCode == obj.GetHashCode();
		}

		// Token: 0x0400001D RID: 29
		private readonly int _hashCode;
	}
}
