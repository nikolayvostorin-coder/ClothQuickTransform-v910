using System;

namespace ToolBox.Extensions
{
	// Token: 0x02000016 RID: 22
	public class HashedPair<T, T2>
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x00004FC4 File Offset: 0x000031C4
		public HashedPair(T key, T2 value)
		{
			this.key = key;
			this.value = value;
			int hash = 17;
			hash = hash * 31 + ((this.key != null) ? this.key.GetHashCode() : 0);
			this._hashCode = hash * 31 + ((this.value != null) ? this.value.GetHashCode() : 0);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000503B File Offset: 0x0000323B
		public override int GetHashCode()
		{
			return this._hashCode;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00005043 File Offset: 0x00003243
		public override string ToString()
		{
			return string.Format("key: {0}, value: {1}", this.key, this.value);
		}

		// Token: 0x0400002C RID: 44
		public readonly T key;

		// Token: 0x0400002D RID: 45
		public readonly T2 value;

		// Token: 0x0400002E RID: 46
		private readonly int _hashCode;
	}
}
