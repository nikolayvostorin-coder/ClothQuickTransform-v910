using System;
using KKAPI;
using KKAPI.Chara;
using Studio;

namespace ClothQuickTransform
{
	// Token: 0x0200001A RID: 26
	public class ClothQuickTransformController : CharaCustomFunctionController
	{
		// Token: 0x0600010E RID: 270 RVA: 0x000089CF File Offset: 0x00006BCF
		protected override void OnCardBeingSaved(GameMode currentGameMode)
		{
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000089D1 File Offset: 0x00006BD1
		internal ClothQuickTransformMapData GetData()
		{
			return this.clothQuickTransformMapData;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000089D9 File Offset: 0x00006BD9
		internal ClothQuickTransformMapData CreateData(OCIChar _ociChar)
		{
			if (_ociChar != null)
			{
				if (this.clothQuickTransformMapData == null)
				{
					this.clothQuickTransformMapData = new ClothQuickTransformMapData();
				}
				this.clothQuickTransformMapData.ociChar = _ociChar;
			}
			return this.clothQuickTransformMapData;
		}

		// Token: 0x04000054 RID: 84
		private ClothQuickTransformMapData clothQuickTransformMapData;
	}
}
