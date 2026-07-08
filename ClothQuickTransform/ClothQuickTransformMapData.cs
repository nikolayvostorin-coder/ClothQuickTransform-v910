using System;
using System.Collections.Generic;
using Studio;
using UnityEngine;

namespace ClothQuickTransform
{
	// Token: 0x0200001B RID: 27
	internal class ClothQuickTransformMapData
	{
		// Token: 0x04000055 RID: 85
		public OCIChar ociChar;

		// Token: 0x04000056 RID: 86
		public Dictionary<int, List<ClothQuickTransform.TransferEntry>> transferEntriesBySlot = new Dictionary<int, List<ClothQuickTransform.TransferEntry>>();

		// Token: 0x04000057 RID: 87
		public Dictionary<int, int> selectedTransferIndexBySlot = new Dictionary<int, int>();

		// Token: 0x04000058 RID: 88
		public Dictionary<int, Dictionary<string, ClothQuickTransform.SavedAdjustment>> savedAdjustmentsBySlot = new Dictionary<int, Dictionary<string, ClothQuickTransform.SavedAdjustment>>();

		// Token: 0x04000059 RID: 89
		public HashSet<int> pendingAutoRemapSlots = new HashSet<int>();

		// Token: 0x0400005A RID: 90
		public Dictionary<int, Vector2> transferScrollBySlot = new Dictionary<int, Vector2>();
	}
}
