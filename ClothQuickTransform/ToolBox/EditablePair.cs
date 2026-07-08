using System;

namespace ToolBox
{
	// Token: 0x02000004 RID: 4
	public struct EditablePair<T>
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000A RID: 10 RVA: 0x0000225F File Offset: 0x0000045F
		// (set) Token: 0x0600000B RID: 11 RVA: 0x00002267 File Offset: 0x00000467
		public T originalValue
		{
			get
			{
				return this._originalValue;
			}
			set
			{
				this._originalValue = value;
				this._hasValue = true;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002277 File Offset: 0x00000477
		public bool hasValue
		{
			get
			{
				return this._hasValue;
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000227F File Offset: 0x0000047F
		public EditablePair(T currentValue, T originalValue)
		{
			this.currentValue = currentValue;
			this._originalValue = originalValue;
			this._hasValue = true;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002296 File Offset: 0x00000496
		public void Reset()
		{
			this._hasValue = false;
		}

		// Token: 0x04000005 RID: 5
		private T _originalValue;

		// Token: 0x04000006 RID: 6
		private bool _hasValue;

		// Token: 0x04000007 RID: 7
		public T currentValue;
	}
}
