using System;
using BepInEx;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ToolBox
{
	// Token: 0x02000007 RID: 7
	public abstract class GenericPlugin : BaseUnityPlugin
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000020 RID: 32 RVA: 0x0000246B File Offset: 0x0000066B
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002473 File Offset: 0x00000673
		public Binary binary { get; private set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000022 RID: 34 RVA: 0x0000247C File Offset: 0x0000067C
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002484 File Offset: 0x00000684
		public int level { get; private set; } = -1;

		// Token: 0x06000024 RID: 36 RVA: 0x00002490 File Offset: 0x00000690
		protected virtual void Awake()
		{
			SceneManager.sceneLoaded += this.LevelLoaded;
			string productName = Application.productName;
			if (productName == "HoneySelect2")
			{
				this.binary = Binary.Game;
				return;
			}
			if (!(productName == "StudioNEOV2"))
			{
				return;
			}
			this.binary = Binary.Studio;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000024DF File Offset: 0x000006DF
		protected virtual void OnDestroy()
		{
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000024E1 File Offset: 0x000006E1
		protected virtual void LevelLoaded(int l)
		{
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000024E3 File Offset: 0x000006E3
		protected virtual void LevelLoaded(Scene scene, LoadSceneMode mode)
		{
			if (mode == LoadSceneMode.Single)
			{
				this.level = scene.buildIndex;
				this.LevelLoaded(scene.buildIndex);
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002502 File Offset: 0x00000702
		protected virtual void Update()
		{
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002504 File Offset: 0x00000704
		protected virtual void LateUpdate()
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002506 File Offset: 0x00000706
		protected virtual void FixedUpdate()
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002508 File Offset: 0x00000708
		protected virtual void OnGUI()
		{
		}
	}
}
