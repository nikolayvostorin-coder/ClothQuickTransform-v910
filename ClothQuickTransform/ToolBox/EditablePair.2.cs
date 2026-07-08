using System;

namespace ToolBox
{
	// Token: 0x02000005 RID: 5
	public struct EditablePair<T, TOriginal>
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000F RID: 15 RVA: 0x0000229F File Offset: 0x0000049F
		// (set) Token: 0x06000010 RID: 16 RVA: 0x000022A7 File Offset: 0x000004A7
		public TOriginal originalValue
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000022B7 File Offset: 0x000004B7
		public bool hasValue
		{
			get
			{
				return this._hasValue;
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000022BF File Offset: 0x000004BF
		public EditablePair(T currentValue, TOriginal originalValue)
		{
			this.currentValue = currentValue;
			this._originalValue = originalValue;
			this._hasValue = true;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000022D6 File Offset: 0x000004D6
		public void Reset()
		{
			this._hasValue = false;
		}

		// Token: 0x04000008 RID: 8
		private TOriginal _originalValue;

		// Token: 0x04000009 RID: 9
		private bool _hasValue;

		// Token: 0x0400000A RID: 10
		public T currentValue;
	}
}
