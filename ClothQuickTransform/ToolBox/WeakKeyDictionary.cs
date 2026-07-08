using System;
using System.Collections;
using System.Collections.Generic;

namespace ToolBox
{
	// Token: 0x0200000D RID: 13
	public class WeakKeyDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		// Token: 0x0600003F RID: 63 RVA: 0x00002A48 File Offset: 0x00000C48
		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return new WeakKeyDictionary<TKey, TValue>.Enumerator(this);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002A50 File Offset: 0x00000C50
		public void Remove(object key)
		{
			this._dictionary.Remove(new HashedWeakReference<TKey>((TKey)((object)key)));
		}

		// Token: 0x1700000B RID: 11
		public object this[object key]
		{
			get
			{
				return this._dictionary[new HashedWeakReference<TKey>((TKey)((object)key))];
			}
			set
			{
				this._dictionary[new HashedWeakReference<TKey>((TKey)((object)key))] = (TValue)((object)value);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002AA4 File Offset: 0x00000CA4
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002AAC File Offset: 0x00000CAC
		public void Add(KeyValuePair<TKey, TValue> item)
		{
			this._dictionary.Add(new HashedWeakReference<TKey>(item.Key), item.Value);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002ACC File Offset: 0x00000CCC
		public bool Contains(object key)
		{
			return false;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002ACF File Offset: 0x00000CCF
		public void Add(object key, object value)
		{
			this._dictionary.Add(new HashedWeakReference<TKey>((TKey)((object)key)), (TValue)((object)value));
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002AED File Offset: 0x00000CED
		public void Clear()
		{
			this._dictionary.Clear();
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002AFA File Offset: 0x00000CFA
		public bool Contains(KeyValuePair<TKey, TValue> item)
		{
			return false;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002AFD File Offset: 0x00000CFD
		public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002AFF File Offset: 0x00000CFF
		public bool Remove(KeyValuePair<TKey, TValue> item)
		{
			return false;
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002B02 File Offset: 0x00000D02
		public int Count
		{
			get
			{
				return this._dictionary.Count;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002B0F File Offset: 0x00000D0F
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002B12 File Offset: 0x00000D12
		public bool ContainsKey(TKey key)
		{
			return this._dictionary.ContainsKey(new HashedWeakReference<TKey>(key));
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002B25 File Offset: 0x00000D25
		public void Add(TKey key, TValue value)
		{
			this._dictionary.Add(new HashedWeakReference<TKey>(key), value);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002B39 File Offset: 0x00000D39
		public bool Remove(TKey key)
		{
			return this._dictionary.Remove(new HashedWeakReference<TKey>(key));
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002B4C File Offset: 0x00000D4C
		public bool TryGetValue(TKey key, out TValue value)
		{
			return this._dictionary.TryGetValue(new HashedWeakReference<TKey>(key), out value);
		}

		// Token: 0x1700000E RID: 14
		public TValue this[TKey key]
		{
			get
			{
				return this._dictionary[new HashedWeakReference<TKey>(key)];
			}
			set
			{
				this._dictionary[new HashedWeakReference<TKey>(key)] = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002B87 File Offset: 0x00000D87
		public ICollection<TKey> Keys
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002B8A File Offset: 0x00000D8A
		public ICollection<TValue> Values
		{
			get
			{
				return this._dictionary.Values;
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002B98 File Offset: 0x00000D98
		public void Purge()
		{
			Dictionary<HashedWeakReference<TKey>, TValue> newDic = new Dictionary<HashedWeakReference<TKey>, TValue>();
			foreach (KeyValuePair<HashedWeakReference<TKey>, TValue> pair in this._dictionary)
			{
				if (pair.Key.IsAlive)
				{
					newDic.Add(pair.Key, pair.Value);
				}
			}
			this._dictionary = newDic;
		}

		// Token: 0x0400001E RID: 30
		private Dictionary<HashedWeakReference<TKey>, TValue> _dictionary = new Dictionary<HashedWeakReference<TKey>, TValue>();

		// Token: 0x0200001E RID: 30
		public class Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator
		{
			// Token: 0x06000115 RID: 277 RVA: 0x00008A8B File Offset: 0x00006C8B
			public Enumerator(WeakKeyDictionary<TKey, TValue> dictionary)
			{
				this._enumerator = dictionary._dictionary.GetEnumerator();
			}

			// Token: 0x06000116 RID: 278 RVA: 0x00008AA9 File Offset: 0x00006CA9
			public void Dispose()
			{
				this._enumerator.Dispose();
			}

			// Token: 0x06000117 RID: 279 RVA: 0x00008AB6 File Offset: 0x00006CB6
			public bool MoveNext()
			{
				return this._enumerator.MoveNext();
			}

			// Token: 0x06000118 RID: 280 RVA: 0x00008AC3 File Offset: 0x00006CC3
			public void Reset()
			{
				this._enumerator.Reset();
			}

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x06000119 RID: 281 RVA: 0x00008AD0 File Offset: 0x00006CD0
			public KeyValuePair<TKey, TValue> Current
			{
				get
				{
					KeyValuePair<HashedWeakReference<TKey>, TValue> p = this._enumerator.Current;
					return new KeyValuePair<TKey, TValue>(p.Key.Target, p.Value);
				}
			}

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x0600011A RID: 282 RVA: 0x00008B01 File Offset: 0x00006D01
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x04000060 RID: 96
			private readonly IEnumerator<KeyValuePair<HashedWeakReference<TKey>, TValue>> _enumerator;
		}
	}
}
