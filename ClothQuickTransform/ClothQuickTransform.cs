using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using AIChara;
using BepInEx;
using BepInEx.Logging;
using ExtensibleSaveFormat;
using HarmonyLib;
using KKAPI.Chara;
using KKAPI.Studio;
using KKAPI.Studio.UI.Toolbars;
using KKAPI.Utilities;
using Studio;
using ToolBox;
using ToolBox.Extensions;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ClothQuickTransform
{
	// Token: 0x02000019 RID: 25
	[BepInPlugin("com.alton.illusionplugins.ClothQuickTransform", "ClothQuickTransform", "0.9.1.0")]
	[BepInProcess("StudioNEOV2")]
	[BepInDependency("com.bepis.bepinex.extendedsave", 1)]
	public class ClothQuickTransform : GenericPlugin
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00005677 File Offset: 0x00003877
		private GUIStyle RichLabel
		{
			get
			{
				if (this._richLabel == null)
				{
					this._richLabel = new GUIStyle(GUI.skin.label);
					this._richLabel.richText = true;
				}
				return this._richLabel;
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000056A8 File Offset: 0x000038A8
		private bool IsPaidOnlySlot(int slotIndex)
		{
			return slotIndex >= 2 && slotIndex <= 6;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000056B8 File Offset: 0x000038B8
		protected override void Awake()
		{
			base.Awake();
			ClothQuickTransform._self = this;
			ClothQuickTransform.Logger = base.Logger;
			ClothQuickTransform._assemblyLocation = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
			HarmonyExtensions.CreateInstance("com.alton.illusionplugins.ClothQuickTransform").PatchAll(Assembly.GetExecutingAssembly());
			ExtendedSave.SceneBeingLoaded += new ExtendedSave.SceneEventHandler(this.OnSceneLoad);
			ExtendedSave.SceneBeingImported += new ExtendedSave.SceneEventHandler(this.OnSceneImport);
			ExtendedSave.SceneBeingSaved += new ExtendedSave.SceneEventHandler(this.OnSceneSave);
			ClothQuickTransform._toolbarButton = new SimpleToolbarToggle("Open window", "Open ClothTransform window", () => TextureUtils.LoadTexture(ResourceUtils.GetEmbeddedResource("toolbar_icon.png", typeof(ClothQuickTransform).Assembly), TextureFormat.ARGB32, false), false, this, delegate(bool val)
			{
				this._ShowUI = val;
				if (val && this._currentOCIChar != null)
				{
					this.RefreshMappingsForSelection(this._currentOCIChar);
				}
			});
			ToolbarManager.AddLeftToolbarControl(ClothQuickTransform._toolbarButton);
			CharacterApi.RegisterExtraBehaviour<ClothQuickTransformController>("com.alton.illusionplugins.ClothQuickTransform");
			ClothQuickTransform.Logger.LogMessage("ClothQuickTransform 0.9.1.0.. by unbreakable dreamer");
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000579C File Offset: 0x0000399C
		protected override void LevelLoaded(Scene scene, LoadSceneMode mode)
		{
			base.LevelLoaded(scene, mode);
			if (mode == LoadSceneMode.Single && scene.buildIndex == 2)
			{
				this.Init();
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000057B9 File Offset: 0x000039B9
		private void Init()
		{
			this._loaded = true;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000057C2 File Offset: 0x000039C2
		private void SceneInit()
		{
			this._ShowUI = false;
			this._blockStudioCameraInput = false;
			this._boneFilterText = string.Empty;
			this._currentOCIChar = null;
			this._currentMapData = null;
			this.ClearSelectedBoneHighlight();
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000057F4 File Offset: 0x000039F4
		private OCIChar GetCurrentOCI()
		{
			if (Singleton<global::Studio.Studio>.Instance == null || Singleton<global::Studio.Studio>.Instance.treeNodeCtrl == null)
			{
				return null;
			}
			TreeNodeObject node = Singleton<global::Studio.Studio>.Instance.treeNodeCtrl.selectNodes.LastOrDefault<TreeNodeObject>();
			if (!(node != null))
			{
				return null;
			}
			return global::Studio.Studio.GetCtrlInfo(node) as OCIChar;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00005850 File Offset: 0x00003A50
		internal ClothQuickTransformController GetCurrentControl()
		{
			OCIChar ociChar = this.GetCurrentOCI();
			if (ociChar != null)
			{
				return StudioObjectExtensions.GetChaControl(ociChar).GetComponent<ClothQuickTransformController>();
			}
			return null;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00005874 File Offset: 0x00003A74
		private ClothQuickTransformMapData GetDataAndCreate(OCIChar ociChar)
		{
			if (ociChar == null || StudioObjectExtensions.GetChaControl(ociChar) == null)
			{
				return null;
			}
			ClothQuickTransformController controller = StudioObjectExtensions.GetChaControl(ociChar).GetComponent<ClothQuickTransformController>();
			if (controller == null)
			{
				return null;
			}
			return controller.GetData() ?? controller.CreateData(ociChar);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000058BC File Offset: 0x00003ABC
		private bool TryGetMapData(ChaControl chaCtrl, out ClothQuickTransformMapData mapData, out OCIChar ociChar)
		{
			mapData = null;
			ociChar = null;
			if (chaCtrl == null)
			{
				return false;
			}
			ociChar = StudioObjectExtensions.GetOCIChar(chaCtrl);
			if (ociChar == null)
			{
				return false;
			}
			mapData = this.GetDataAndCreate(ociChar);
			return mapData != null;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000058EC File Offset: 0x00003AEC
		private ClothQuickTransformMapData EnsureCurrentMapData()
		{
			if (this._currentOCIChar == null)
			{
				return null;
			}
			if (this._currentMapData == null || this._currentMapData.ociChar != this._currentOCIChar)
			{
				this._currentMapData = this.GetDataAndCreate(this._currentOCIChar);
			}
			return this._currentMapData;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000592C File Offset: 0x00003B2C
		protected override void OnGUI()
		{
			if (!this._loaded)
			{
				return;
			}
			if (StudioAPI.InsideStudio)
			{
				if (!this._ShowUI)
				{
					this._blockStudioCameraInput = false;
					this.ClearSelectedBoneHighlight();
					return;
				}
				OCIChar current = this.GetCurrentOCI();
				if (current != this._currentOCIChar)
				{
					this._currentOCIChar = current;
					this._currentMapData = ((current != null) ? this.GetDataAndCreate(current) : null);
					if (this._currentOCIChar != null)
					{
						this.RefreshMappingsForSelection(this._currentOCIChar);
					}
					else
					{
						this.ClearSelectedBoneHighlight();
					}
				}
				this._blockStudioCameraInput = false;
				this.ReleaseType = "Public";
				this._windowRect = GUILayout.Window(1129596500, this._windowRect, new GUI.WindowFunction(this.WindowFunc), "ClothQuickTransform_" + this.ReleaseType + " 0.9.1.0", Array.Empty<GUILayoutOption>());
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000059F8 File Offset: 0x00003BF8
		private void WindowFunc(int id)
		{
			bool guiUsingMouse = GUIUtility.hotControl != 0;
			this._blockStudioCameraInput = guiUsingMouse;
			ChaControl chaCtrl = this.GetCurrentChaControl();
			ClothQuickTransformMapData mapData = this.EnsureCurrentMapData();
			if (chaCtrl == null)
			{
				GUILayout.Label("<color=white>Nothing to select</color>", this.RichLabel, Array.Empty<GUILayoutOption>());
			}
			else
			{
				bool flag = this.IsPaidOnlySlot(this._slotIndex);
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				bool prevGuiEnabled = GUI.enabled;
				if (flag)
				{
					GUI.enabled = false;
				}
				if (GUILayout.Button("Auto Map", new GUILayoutOption[] { GUILayout.Width(120f) }))
				{
					this.AutoMap(chaCtrl);
				}
				if (GUILayout.Button("Clear", new GUILayoutOption[] { GUILayout.Width(120f) }) && mapData != null)
				{
					List<ClothQuickTransform.TransferEntry> entries = this.GetOrCreateTransferEntriesFor(chaCtrl, this._slotIndex);
					this.ClearMappings(entries, true, mapData, this._slotIndex);
				}
				GUI.enabled = prevGuiEnabled;
				GUILayout.EndHorizontal();
				this.draw_seperate();
				int slotIndex = this._slotIndex;
				this.DrawClothSlotFilter();
				if (slotIndex != this._slotIndex && mapData != null)
				{
					if (this.IsPaidOnlySlot(this._slotIndex))
					{
						if (this.GetOrCreateTransferEntriesFor(chaCtrl, this._slotIndex).Count == 0 && this.CanAutoMap(chaCtrl))
						{
							this.AutoMap(chaCtrl);
						}
						this.ClearSelectedBoneHighlight();
					}
					else
					{
						List<ClothQuickTransform.TransferEntry> entries2 = this.GetOrCreateTransferEntriesFor(chaCtrl, this._slotIndex);
						int selectedIndex2 = this.GetSelectedTransferIndex(mapData, this._slotIndex);
						if (selectedIndex2 < 0 || selectedIndex2 >= entries2.Count)
						{
							this.SetSelectedTransferIndex(mapData, this._slotIndex, (entries2.Count > 0) ? 0 : (-1));
						}
						if (entries2.Count == 0 && this.CanAutoMap(chaCtrl))
						{
							this.AutoMap(chaCtrl);
						}
						this.UpdateSelectedBoneHighlight();
					}
				}
				this.draw_seperate();
				if (mapData == null)
				{
					GUILayout.Label("<color=white>No mapper data</color>", this.RichLabel, Array.Empty<GUILayoutOption>());
				}
				else if (this.IsPaidOnlySlot(this._slotIndex))
				{
					this.ClearSelectedBoneHighlight();
				}
				else
				{
					int selectedIndex = 0;
					List<ClothQuickTransform.TransferEntry> entries3 = this.GetOrCreateTransferEntriesFor(chaCtrl, this._slotIndex);
					Vector2 scroll = this.GetTransferScroll(mapData, this._slotIndex);
					GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
					GUILayout.Label("Filter", new GUILayoutOption[] { GUILayout.Width(42f) });
					this._boneFilterText = GUILayout.TextField(this._boneFilterText ?? string.Empty, new GUILayoutOption[] { GUILayout.MinWidth(120f) });
					if (GUILayout.Button("Clear", new GUILayoutOption[] { GUILayout.Width(52f) }))
					{
						this._boneFilterText = string.Empty;
					}
					GUILayout.EndHorizontal();
					string filter = (this._boneFilterText ?? string.Empty).Trim();
					bool hasFilter = !string.IsNullOrEmpty(filter);
					scroll = GUILayout.BeginScrollView(scroll, GUI.skin.box, new GUILayoutOption[] { GUILayout.Height(180f) });
					int prevSelectedIndex = this.GetSelectedTransferIndex(mapData, this._slotIndex);
					HashSet<string> activeBoneNames = this.GetActiveClothBoneNames(chaCtrl, this._slotIndex);
					var visibleIndices = (from x in entries3.Select((ClothQuickTransform.TransferEntry entry, int index) => new { entry, index })
						where x.entry != null && !string.IsNullOrEmpty(x.entry.boneName)
						where activeBoneNames != null && activeBoneNames.Contains(this.NormalizeBoneName(x.entry.boneName))
						where this.IsAdjustableBoneName(this.NormalizeBoneName(x.entry.boneName))
						where !hasFilter || x.entry.boneName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 || this.NormalizeBoneName(x.entry.boneName).IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0
						select x).OrderBy(x => x.entry.boneName, StringComparer.OrdinalIgnoreCase).ToList();
					if (visibleIndices.Count == 0)
					{
						GUILayout.Label("<color=white>No mapped bones</color>", this.RichLabel, Array.Empty<GUILayoutOption>());
						this.SetSelectedTransferIndex(mapData, this._slotIndex, -1);
						this.ClearSelectedBoneHighlight();
					}
					else
					{
						selectedIndex = this.GetSelectedTransferIndex(mapData, this._slotIndex);
						if (!visibleIndices.Any(v => v.index == selectedIndex))
						{
							this.SetSelectedTransferIndex(mapData, this._slotIndex, visibleIndices[0].index);
						}
						foreach (var item in visibleIndices)
						{
							ClothQuickTransform.TransferEntry entry3 = item.entry;
							string label = entry3.boneName;
							bool flag2 = this.IsEntryModified(entry3);
							Color prevContentColor = GUI.contentColor;
							GUI.contentColor = (flag2 ? ClothQuickTransform.ModifiedEntryColor : ClothQuickTransform.UnmodifiedEntryColor);
							if (GUILayout.Toggle(this.GetSelectedTransferIndex(mapData, this._slotIndex) == item.index, label, GUI.skin.button, Array.Empty<GUILayoutOption>()))
							{
								this.SetSelectedTransferIndex(mapData, this._slotIndex, item.index);
							}
							GUI.contentColor = prevContentColor;
						}
					}
					GUILayout.EndScrollView();
					this.SetTransferScroll(mapData, this._slotIndex, scroll);
					if (hasFilter)
					{
						GUILayout.Label(string.Format("Shown: {0}/{1}", visibleIndices.Count, entries3.Count), this.RichLabel, Array.Empty<GUILayoutOption>());
					}
					if (prevSelectedIndex != this.GetSelectedTransferIndex(mapData, this._slotIndex))
					{
						this.UpdateSelectedBoneHighlight();
					}
					selectedIndex = this.GetSelectedTransferIndex(mapData, this._slotIndex);
					if (selectedIndex >= 0 && selectedIndex < entries3.Count)
					{
						ClothQuickTransform.TransferEntry entry2 = entries3[selectedIndex];
						if (entry2 != null && entry2.transfer != null)
						{
							string statusText = (this.IsEntryModified(entry2) ? "<color=red>Modified</color>" : "<color=#7CFC00>Unmodified</color>");
							GUILayout.Label("Status: " + statusText, this.RichLabel, Array.Empty<GUILayoutOption>());
							GUILayout.Label("<color=orange>Position</color>", this.RichLabel, Array.Empty<GUILayoutOption>());
							this.DrawStepSelector(ref this._posStepIndex, "Step");
							Vector3 pos = entry2.transfer.localPosition;
							float posStep = ClothQuickTransform.SliderStepOptions[this._posStepIndex];
							pos.x = this.SliderRow("Pos X", pos.x, -2f, 2f, 0f, posStep);
							pos.y = this.SliderRow("Pos Y", pos.y, -2f, 2f, 0f, posStep);
							pos.z = this.SliderRow("Pos Z", pos.z, -2f, 2f, 0f, posStep);
							entry2.transfer.localPosition = pos;
							GUILayout.Label("<color=orange>Rotation</color>", this.RichLabel, Array.Empty<GUILayoutOption>());
							this.DrawStepSelector(ref this._rotStepIndex, "Step");
							Vector3 rot = this.NormalizeEuler(entry2.transfer.localEulerAngles);
							float rotStep = ClothQuickTransform.SliderStepOptions[this._rotStepIndex];
							rot.x = this.SliderRow("Rot X", rot.x, -180f, 180f, 0f, rotStep);
							rot.y = this.SliderRow("Rot Y", rot.y, -180f, 180f, 0f, rotStep);
							rot.z = this.SliderRow("Rot Z", rot.z, -180f, 180f, 0f, rotStep);
							entry2.transfer.localRotation = Quaternion.Euler(rot);
							GUILayout.Label("<color=orange>Scale</color>", this.RichLabel, Array.Empty<GUILayoutOption>());
							this.DrawStepSelector(ref this._scaleStepIndex, "Step");
							Vector3 scale = entry2.transfer.localScale;
							float scaleStep = ClothQuickTransform.SliderStepOptions[this._scaleStepIndex];
							scale.x = this.SliderRow("Scale X", scale.x, 0.1f, 3f, 1f, scaleStep);
							scale.y = this.SliderRow("Scale Y", scale.y, 0.1f, 3f, 1f, scaleStep);
							scale.z = this.SliderRow("Scale Z", scale.z, 0.1f, 3f, 1f, scaleStep);
							entry2.transfer.localScale = scale;
							this.StoreAdjustmentsFor(chaCtrl, this.CaptureAdjustments(entries3), this._slotIndex);
							if (GUILayout.Button("Reset All", Array.Empty<GUILayoutOption>()))
							{
								entry2.transfer.localPosition = Vector3.zero;
								entry2.transfer.localRotation = Quaternion.identity;
								entry2.transfer.localScale = Vector3.one;
								this.StoreAdjustmentsFor(chaCtrl, this.CaptureAdjustments(entries3), this._slotIndex);
							}
						}
					}
				}
			}
			if (GUILayout.Button("Close", Array.Empty<GUILayoutOption>()))
			{
				this._ShowUI = false;
				this._blockStudioCameraInput = false;
			}
			if (!string.IsNullOrEmpty(GUI.tooltip))
			{
				Vector2 mousePos = Event.current.mousePosition;
				GUI.Label(new Rect(mousePos.x + 10f, mousePos.y + 10f, 150f, 20f), GUI.tooltip, GUI.skin.box);
			}
			GUI.DragWindow();
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000634C File Offset: 0x0000454C
		private void draw_seperate()
		{
			GUILayout.Space(5f);
			GUI.Box(GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, new GUILayoutOption[] { GUILayout.Height(0.3f) }), GUIContent.none);
			GUILayout.Space(10f);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000639C File Offset: 0x0000459C
		internal float SliderRow(string label, float value, float min, float max, float resetValue, float step)
		{
			float originalValue = value;
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(label, new GUILayoutOption[] { GUILayout.Width(60f) });
			if (GUILayout.Button("-", new GUILayoutOption[] { GUILayout.Width(22f) }))
			{
				value -= step;
			}
			value = GUILayout.HorizontalSlider(value, min, max, Array.Empty<GUILayoutOption>());
			if (GUILayout.Button("+", new GUILayoutOption[] { GUILayout.Width(22f) }))
			{
				value += step;
			}
			if (Mathf.Abs(value - originalValue) > 1E-06f)
			{
				value = this.Quantize(value, step, min, max);
			}
			GUILayout.Label(this.FormatByStep(value, step), new GUILayoutOption[] { GUILayout.Width(50f) });
			if (GUILayout.Button("Reset", new GUILayoutOption[] { GUILayout.Width(52f) }))
			{
				value = resetValue;
			}
			GUILayout.EndHorizontal();
			return value;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00006490 File Offset: 0x00004690
		private void DrawStepSelector(ref int stepIndex, string label)
		{
			if (stepIndex < 0 || stepIndex >= ClothQuickTransform.SliderStepOptions.Length)
			{
				stepIndex = 0;
			}
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(label, new GUILayoutOption[] { GUILayout.Width(60f) });
			for (int i = 0; i < ClothQuickTransform.SliderStepOptions.Length; i++)
			{
				string stepLabel = ClothQuickTransform.SliderStepOptions[i].ToString("0.###");
				if (GUILayout.Toggle(stepIndex == i, stepLabel, GUI.skin.button, new GUILayoutOption[] { GUILayout.Width(44f) }))
				{
					stepIndex = i;
				}
			}
			GUILayout.EndHorizontal();
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000652D File Offset: 0x0000472D
		private float Quantize(float value, float step, float min, float max)
		{
			if (step <= 0f)
			{
				return Mathf.Clamp(value, min, max);
			}
			return Mathf.Clamp(Mathf.Round(value / step) * step, min, max);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00006554 File Offset: 0x00004754
		private string FormatByStep(float value, float step)
		{
			int decimals = 2;
			if (step > 0f)
			{
				decimals = Mathf.Clamp(Mathf.CeilToInt(-Mathf.Log10(step)), 0, 4);
			}
			string fmt = ((decimals == 0) ? "0" : ("0." + new string('0', decimals)));
			return value.ToString(fmt, CultureInfo.InvariantCulture);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x000065AC File Offset: 0x000047AC
		private bool IsEntryModified(ClothQuickTransform.TransferEntry entry)
		{
			if (entry == null || entry.transfer == null)
			{
				return false;
			}
			Vector3 pos = entry.transfer.localPosition;
			Quaternion rot = entry.transfer.localRotation;
			Vector3 scale = entry.transfer.localScale;
			return !this.ApproximatelyVector(pos, Vector3.zero) || !this.ApproximatelyQuaternion(rot, Quaternion.identity) || !this.ApproximatelyVector(scale, Vector3.one);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00006620 File Offset: 0x00004820
		private bool ApproximatelyVector(Vector3 a, Vector3 b)
		{
			return Mathf.Abs(a.x - b.x) < 0.001f && Mathf.Abs(a.y - b.y) < 0.001f && Mathf.Abs(a.z - b.z) < 0.001f;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000667A File Offset: 0x0000487A
		private bool ApproximatelyQuaternion(Quaternion a, Quaternion b)
		{
			return Quaternion.Angle(a, b) < 0.1f;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000668A File Offset: 0x0000488A
		private Vector3 NormalizeEuler(Vector3 euler)
		{
			return new Vector3(this.NormalizeAngle(euler.x), this.NormalizeAngle(euler.y), this.NormalizeAngle(euler.z));
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000066B5 File Offset: 0x000048B5
		private float NormalizeAngle(float angle)
		{
			angle %= 360f;
			if (angle > 180f)
			{
				angle -= 360f;
			}
			else if (angle < -180f)
			{
				angle += 360f;
			}
			return angle;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x000066E8 File Offset: 0x000048E8
		private bool IsAdjustableBoneName(string normalizedBoneName)
		{
			return !string.IsNullOrEmpty(normalizedBoneName) && (normalizedBoneName.StartsWith("cf_J_", StringComparison.Ordinal) || normalizedBoneName.StartsWith("cm_J_", StringComparison.Ordinal)) && (normalizedBoneName.IndexOf("_s_", StringComparison.Ordinal) >= 0 || normalizedBoneName.EndsWith("_s", StringComparison.Ordinal));
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000673D File Offset: 0x0000493D
		internal IEnumerator AutoMapDelayed(ChaControl chaCtrl)
		{
			int slotIndex = this._slotIndex;
			yield return this.AutoMapDelayedForSlot(chaCtrl, slotIndex, true);
			yield break;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00006753 File Offset: 0x00004953
		internal IEnumerator AutoMapDelayedForSlot(ChaControl chaCtrl, int slotIndex, bool updateSelection)
		{
			int frameCount = 15;
			int num;
			for (int i = 0; i < frameCount; i = num + 1)
			{
				yield return null;
				num = i;
			}
			try
			{
				int i = 120;
				int j = 0;
				while (j < i && (!this.CanAutoMap(chaCtrl, slotIndex) || this.GetPotentialBoneCount(chaCtrl, slotIndex) <= 0))
				{
					yield return null;
					num = j;
					j = num + 1;
				}
				if (!this.CanAutoMap(chaCtrl, slotIndex))
				{
					yield break;
				}
				List<ClothQuickTransform.TransferEntry> entries = this.GetOrCreateTransferEntriesFor(chaCtrl, slotIndex);
				Dictionary<string, ClothQuickTransform.SavedAdjustment> saved = this.GetSavedFor(chaCtrl, slotIndex) ?? this.CaptureAdjustments(entries);
				bool isCurrent = this.IsCurrentChar(chaCtrl);
				ClothQuickTransformMapData md;
				OCIChar ocichar;
				ClothQuickTransformMapData mapData = (this.TryGetMapData(chaCtrl, out md, out ocichar) ? md : null);
				bool updateSelectionForSlot = updateSelection && isCurrent && this._slotIndex == slotIndex;
				this.ClearMappings(entries, updateSelectionForSlot, mapData, slotIndex);
				this.AutoMapWithSaved(chaCtrl, slotIndex, saved, entries, updateSelectionForSlot);
			}
			finally
			{
				this.UnmarkPendingAutoRemap(chaCtrl, slotIndex);
			}
			yield break;
			yield break;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00006777 File Offset: 0x00004977
		internal ChaControl GetCurrentChaControl()
		{
			if (this._currentOCIChar == null)
			{
				return null;
			}
			return StudioObjectExtensions.GetChaControl(this._currentOCIChar);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000678E File Offset: 0x0000498E
		private bool IsCurrentChar(ChaControl chaCtrl)
		{
			return !(chaCtrl == null) && this._currentOCIChar != null && StudioObjectExtensions.GetChaControl(this._currentOCIChar) == chaCtrl;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000067B4 File Offset: 0x000049B4
		private List<ClothQuickTransform.TransferEntry> GetOrCreateTransferEntriesFor(ChaControl chaCtrl, int slotIndex)
		{
			if (chaCtrl == null)
			{
				return new List<ClothQuickTransform.TransferEntry>();
			}
			ClothQuickTransformMapData mapData;
			OCIChar ocichar;
			if (!this.TryGetMapData(chaCtrl, out mapData, out ocichar))
			{
				return new List<ClothQuickTransform.TransferEntry>();
			}
			if (mapData.transferEntriesBySlot == null)
			{
				mapData.transferEntriesBySlot = new Dictionary<int, List<ClothQuickTransform.TransferEntry>>();
			}
			List<ClothQuickTransform.TransferEntry> list;
			if (!mapData.transferEntriesBySlot.TryGetValue(slotIndex, out list) || list == null)
			{
				list = new List<ClothQuickTransform.TransferEntry>();
				mapData.transferEntriesBySlot[slotIndex] = list;
			}
			return list;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00006820 File Offset: 0x00004A20
		private int GetSelectedTransferIndex(ClothQuickTransformMapData mapData, int slotIndex)
		{
			if (mapData == null || mapData.selectedTransferIndexBySlot == null)
			{
				return -1;
			}
			int idx;
			if (mapData.selectedTransferIndexBySlot.TryGetValue(slotIndex, out idx))
			{
				return idx;
			}
			return -1;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000684D File Offset: 0x00004A4D
		private void SetSelectedTransferIndex(ClothQuickTransformMapData mapData, int slotIndex, int index)
		{
			if (mapData == null)
			{
				return;
			}
			if (mapData.selectedTransferIndexBySlot == null)
			{
				mapData.selectedTransferIndexBySlot = new Dictionary<int, int>();
			}
			mapData.selectedTransferIndexBySlot[slotIndex] = index;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00006874 File Offset: 0x00004A74
		private Vector2 GetTransferScroll(ClothQuickTransformMapData mapData, int slotIndex)
		{
			if (mapData == null || mapData.transferScrollBySlot == null)
			{
				return Vector2.zero;
			}
			Vector2 scroll;
			if (mapData.transferScrollBySlot.TryGetValue(slotIndex, out scroll))
			{
				return scroll;
			}
			return Vector2.zero;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000068A9 File Offset: 0x00004AA9
		private void SetTransferScroll(ClothQuickTransformMapData mapData, int slotIndex, Vector2 scroll)
		{
			if (mapData == null)
			{
				return;
			}
			if (mapData.transferScrollBySlot == null)
			{
				mapData.transferScrollBySlot = new Dictionary<int, Vector2>();
			}
			mapData.transferScrollBySlot[slotIndex] = scroll;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000068D0 File Offset: 0x00004AD0
		private void SwitchToCharForUI(ChaControl chaCtrl)
		{
			if (chaCtrl == null)
			{
				return;
			}
			ClothQuickTransformMapData mapData;
			OCIChar ociChar;
			if (!this.TryGetMapData(chaCtrl, out mapData, out ociChar))
			{
				return;
			}
			this._currentOCIChar = ociChar;
			this._currentMapData = mapData;
			List<ClothQuickTransform.TransferEntry> entries = this.GetOrCreateTransferEntriesFor(chaCtrl, this._slotIndex);
			int selectedIndex = this.GetSelectedTransferIndex(this._currentMapData, this._slotIndex);
			if (selectedIndex < 0 || selectedIndex >= entries.Count)
			{
				this.SetSelectedTransferIndex(this._currentMapData, this._slotIndex, (entries.Count > 0) ? 0 : (-1));
			}
			this.ClearSelectedBoneHighlight();
			this.UpdateSelectedBoneHighlight();
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000695C File Offset: 0x00004B5C
		internal void RefreshMappingsForSelection(OCIChar ociChar)
		{
			if (ociChar == null)
			{
				return;
			}
			ChaControl chaCtrl = StudioObjectExtensions.GetChaControl(ociChar);
			if (chaCtrl == null)
			{
				return;
			}
			this.SwitchToCharForUI(chaCtrl);
			if (!this.CanAutoMap(chaCtrl))
			{
				return;
			}
			if (this._currentMapData == null)
			{
				return;
			}
			List<ClothQuickTransform.TransferEntry> entries = this.GetOrCreateTransferEntriesFor(chaCtrl, this._slotIndex);
			if (entries.Count > 0)
			{
				return;
			}
			Dictionary<string, ClothQuickTransform.SavedAdjustment> saved = this.GetSavedFor(chaCtrl, this._slotIndex);
			this.ClearMappings(entries, true, this._currentMapData, this._slotIndex);
			this.AutoMapWithSaved(chaCtrl, this._slotIndex, saved, entries, true);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000069E2 File Offset: 0x00004BE2
		internal bool TryMarkPendingAutoRemap(ChaControl chaCtrl)
		{
			return this.TryMarkPendingAutoRemap(chaCtrl, this._slotIndex);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000069F4 File Offset: 0x00004BF4
		internal bool TryMarkPendingAutoRemap(ChaControl chaCtrl, int slotIndex)
		{
			ClothQuickTransformMapData mapData;
			OCIChar ocichar;
			if (!this.TryGetMapData(chaCtrl, out mapData, out ocichar))
			{
				return false;
			}
			if (mapData.pendingAutoRemapSlots == null)
			{
				mapData.pendingAutoRemapSlots = new HashSet<int>();
			}
			if (mapData.pendingAutoRemapSlots.Contains(slotIndex))
			{
				return false;
			}
			mapData.pendingAutoRemapSlots.Add(slotIndex);
			return true;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00006A44 File Offset: 0x00004C44
		private void UnmarkPendingAutoRemap(ChaControl chaCtrl, int slotIndex)
		{
			ClothQuickTransformMapData mapData;
			OCIChar ocichar;
			if (this.TryGetMapData(chaCtrl, out mapData, out ocichar) && mapData.pendingAutoRemapSlots != null)
			{
				mapData.pendingAutoRemapSlots.Remove(slotIndex);
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00006A74 File Offset: 0x00004C74
		internal void AutoMap(ChaControl chaCtrl)
		{
			if (!this.CanAutoMap(chaCtrl, this._slotIndex))
			{
				if (this.TryMarkPendingAutoRemap(chaCtrl, this._slotIndex))
				{
					base.StartCoroutine(this.AutoMapDelayedForSlot(chaCtrl, this._slotIndex, true));
				}
				return;
			}
			if (this.GetPotentialBoneCount(chaCtrl, this._slotIndex) == 0)
			{
				return;
			}
			List<ClothQuickTransform.TransferEntry> entries = this.GetOrCreateTransferEntriesFor(chaCtrl, this._slotIndex);
			Dictionary<string, ClothQuickTransform.SavedAdjustment> saved = this.GetSavedFor(chaCtrl, this._slotIndex) ?? this.CaptureAdjustments(entries);
			bool isCurrent = this.IsCurrentChar(chaCtrl);
			ClothQuickTransformMapData md;
			OCIChar ocichar;
			ClothQuickTransformMapData mapData = (this.TryGetMapData(chaCtrl, out md, out ocichar) ? md : null);
			this.ClearMappings(entries, isCurrent, mapData, this._slotIndex);
			this.AutoMapWithSaved(chaCtrl, this._slotIndex, saved, entries, isCurrent);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00006B26 File Offset: 0x00004D26
		private bool TryResolveClothSlotIndex(int kind, out int slotIndex)
		{
			slotIndex = -1;
			if (kind < 0)
			{
				return false;
			}
			if (kind >= 0 && kind < ClothQuickTransform.ClothSlotLabels.Length)
			{
				slotIndex = kind;
				return true;
			}
			return false;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00006B48 File Offset: 0x00004D48
		private void ResetSlotForClothesChange(ChaControl chaCtrl, int slotIndex)
		{
			if (chaCtrl == null)
			{
				return;
			}
			ClothQuickTransformMapData mapData;
			OCIChar ocichar;
			if (!this.TryGetMapData(chaCtrl, out mapData, out ocichar))
			{
				return;
			}
			if (mapData.savedAdjustmentsBySlot != null)
			{
				mapData.savedAdjustmentsBySlot.Remove(slotIndex);
			}
			if (mapData.selectedTransferIndexBySlot != null)
			{
				mapData.selectedTransferIndexBySlot.Remove(slotIndex);
			}
			if (mapData.transferScrollBySlot != null)
			{
				mapData.transferScrollBySlot.Remove(slotIndex);
			}
			List<ClothQuickTransform.TransferEntry> entries;
			if (mapData.transferEntriesBySlot != null && mapData.transferEntriesBySlot.TryGetValue(slotIndex, out entries) && entries != null)
			{
				bool clearSelection = this.IsCurrentChar(chaCtrl) && this._slotIndex == slotIndex;
				this.ClearMappings(entries, clearSelection, mapData, slotIndex);
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00006BE8 File Offset: 0x00004DE8
		private void ResetAllMapDataForClothesChange(ChaControl chaCtrl)
		{
			if (chaCtrl == null)
			{
				return;
			}
			ClothQuickTransformMapData mapData;
			OCIChar ocichar;
			if (!this.TryGetMapData(chaCtrl, out mapData, out ocichar))
			{
				return;
			}
			if (mapData.transferEntriesBySlot != null)
			{
				foreach (int slotIndex in mapData.transferEntriesBySlot.Keys.ToList<int>())
				{
					List<ClothQuickTransform.TransferEntry> entries;
					if (mapData.transferEntriesBySlot.TryGetValue(slotIndex, out entries) && entries != null)
					{
						bool clearSelection = this.IsCurrentChar(chaCtrl) && this._slotIndex == slotIndex;
						this.ClearMappings(entries, clearSelection, mapData, slotIndex);
					}
				}
			}
			mapData.transferEntriesBySlot = new Dictionary<int, List<ClothQuickTransform.TransferEntry>>();
			mapData.selectedTransferIndexBySlot = new Dictionary<int, int>();
			mapData.savedAdjustmentsBySlot = new Dictionary<int, Dictionary<string, ClothQuickTransform.SavedAdjustment>>();
			mapData.pendingAutoRemapSlots = new HashSet<int>();
			mapData.transferScrollBySlot = new Dictionary<int, Vector2>();
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00006CCC File Offset: 0x00004ECC
		private void AutoMapWithSaved(ChaControl chaCtrl, int slotIndex, Dictionary<string, ClothQuickTransform.SavedAdjustment> saved, List<ClothQuickTransform.TransferEntry> entries, bool updateSelection)
		{
			if (chaCtrl == null)
			{
				return;
			}
			if (entries == null)
			{
				return;
			}
			if (this.GetBodyRenderer(chaCtrl) == null)
			{
				return;
			}
			Dictionary<string, Transform> bodyBonesByName = new Dictionary<string, Transform>();
			if (chaCtrl.objBody != null)
			{
				Transform[] all = chaCtrl.objBody.GetComponentsInChildren<Transform>(true);
				if (all != null)
				{
					foreach (Transform bone in all)
					{
						if (!(bone == null))
						{
							string boneName = this.NormalizeBoneName(bone.name);
							if (!string.IsNullOrEmpty(boneName) && !bodyBonesByName.ContainsKey(boneName))
							{
								bodyBonesByName.Add(boneName, bone);
							}
						}
					}
				}
			}
			List<SkinnedMeshRenderer> clothRenderers = this.GetActiveClothRenderers(chaCtrl, slotIndex);
			if (clothRenderers.Count == 0)
			{
				return;
			}
			int savedCount = ((saved != null) ? saved.Count : 0);
			if (saved != null && savedCount > 0)
			{
				saved.Keys.Take(5).ToArray<string>();
			}
			Dictionary<string, ClothQuickTransform.TransferEntry> transferByName = new Dictionary<string, ClothQuickTransform.TransferEntry>();
			int applied = 0;
			foreach (SkinnedMeshRenderer renderer in clothRenderers)
			{
				Transform[] bones = renderer.bones;
				bool changed = false;
				for (int i = 0; i < bones.Length; i++)
				{
					Transform clothBone = bones[i];
					if (!(clothBone == null))
					{
						string clothBoneName = this.NormalizeBoneName(clothBone.name);
						if (!string.IsNullOrEmpty(clothBoneName) && this.IsAdjustableBoneName(clothBoneName))
						{
							Transform bodyBone;
							if (!bodyBonesByName.TryGetValue(clothBoneName, out bodyBone))
							{
								bodyBone = clothBone;
							}
							ClothQuickTransform.TransferEntry entry;
							if (!transferByName.TryGetValue(clothBoneName, out entry))
							{
								Transform transferTr = new GameObject(clothBoneName + "_CTS").transform;
								transferTr.SetParent(bodyBone, false);
								transferTr.localPosition = Vector3.zero;
								transferTr.localRotation = Quaternion.identity;
								transferTr.localScale = Vector3.one;
								entry = new ClothQuickTransform.TransferEntry
								{
									boneName = clothBoneName,
									bodyBone = bodyBone,
									transfer = transferTr
								};
								transferByName.Add(clothBoneName, entry);
								entries.Add(entry);
							}
							if (saved != null && saved.ContainsKey(entry.boneName))
							{
								applied++;
							}
							this.ApplySavedAdjustment(entry, saved);
							entry.refs.Add(new ClothQuickTransform.RendererBoneRef
							{
								renderer = renderer,
								boneIndex = i,
								originalBone = clothBone
							});
							bones[i] = entry.transfer;
							changed = true;
						}
					}
				}
				if (changed)
				{
					renderer.bones = bones;
				}
			}
			this.StoreAdjustmentsFor(chaCtrl, this.CaptureAdjustments(entries), slotIndex);
			if (updateSelection)
			{
				ClothQuickTransformMapData mapData;
				OCIChar ocichar;
				if (this.TryGetMapData(chaCtrl, out mapData, out ocichar))
				{
					this.SetSelectedTransferIndex(mapData, slotIndex, (entries.Count > 0) ? 0 : (-1));
				}
				this.UpdateSelectedBoneHighlight();
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00006F9C File Offset: 0x0000519C
		private Dictionary<string, ClothQuickTransform.SavedAdjustment> CaptureAdjustments(List<ClothQuickTransform.TransferEntry> entries)
		{
			Dictionary<string, ClothQuickTransform.SavedAdjustment> map = new Dictionary<string, ClothQuickTransform.SavedAdjustment>();
			if (entries == null)
			{
				return map;
			}
			foreach (ClothQuickTransform.TransferEntry entry in entries)
			{
				if (entry != null && !(entry.transfer == null) && !string.IsNullOrEmpty(entry.boneName))
				{
					string name = this.NormalizeBoneName(entry.boneName);
					if (!string.IsNullOrEmpty(name))
					{
						map[name] = new ClothQuickTransform.SavedAdjustment
						{
							position = entry.transfer.localPosition,
							rotation = this.NormalizeEuler(entry.transfer.localEulerAngles),
							scale = entry.transfer.localScale
						};
					}
				}
			}
			return map;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00007078 File Offset: 0x00005278
		private void ApplySavedAdjustment(ClothQuickTransform.TransferEntry entry, Dictionary<string, ClothQuickTransform.SavedAdjustment> saved)
		{
			if (entry == null || entry.transfer == null || saved == null)
			{
				return;
			}
			ClothQuickTransform.SavedAdjustment adj;
			if (saved.TryGetValue(entry.boneName, out adj))
			{
				entry.transfer.localPosition = adj.position;
				entry.transfer.localRotation = Quaternion.Euler(adj.rotation);
				entry.transfer.localScale = adj.scale;
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000070E4 File Offset: 0x000052E4
		private void ClearMappings(List<ClothQuickTransform.TransferEntry> entries, bool clearSelection, ClothQuickTransformMapData mapData, int slotIndex)
		{
			if (entries == null)
			{
				return;
			}
			foreach (ClothQuickTransform.TransferEntry entry in entries)
			{
				if (entry != null)
				{
					foreach (ClothQuickTransform.RendererBoneRef r in entry.refs)
					{
						if (!(r.renderer == null) && !(r.originalBone == null))
						{
							Transform[] bones = r.renderer.bones;
							if (r.boneIndex >= 0 && r.boneIndex < bones.Length)
							{
								bones[r.boneIndex] = r.originalBone;
								r.renderer.bones = bones;
							}
						}
					}
					if (entry.transfer != null)
					{
						entry.transfer.SetParent(null);
						global::UnityEngine.Object.Destroy(entry.transfer.gameObject);
					}
				}
			}
			entries.Clear();
			if (clearSelection)
			{
				if (mapData != null)
				{
					this.SetSelectedTransferIndex(mapData, slotIndex, -1);
				}
				this.ClearSelectedBoneHighlight();
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00007218 File Offset: 0x00005418
		private void StoreAdjustmentsFor(ChaControl chaCtrl, Dictionary<string, ClothQuickTransform.SavedAdjustment> map, int slotIndex)
		{
			if (chaCtrl == null || map == null)
			{
				return;
			}
			ClothQuickTransformMapData mapData;
			OCIChar ocichar;
			if (this.TryGetMapData(chaCtrl, out mapData, out ocichar))
			{
				if (mapData.savedAdjustmentsBySlot == null)
				{
					mapData.savedAdjustmentsBySlot = new Dictionary<int, Dictionary<string, ClothQuickTransform.SavedAdjustment>>();
				}
				mapData.savedAdjustmentsBySlot[slotIndex] = map;
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00007260 File Offset: 0x00005460
		private Dictionary<string, ClothQuickTransform.SavedAdjustment> GetSavedFor(ChaControl chaCtrl, int slotIndex)
		{
			if (chaCtrl == null)
			{
				return null;
			}
			ClothQuickTransformMapData mapData;
			OCIChar ocichar;
			Dictionary<string, ClothQuickTransform.SavedAdjustment> map;
			if (this.TryGetMapData(chaCtrl, out mapData, out ocichar) && mapData.savedAdjustmentsBySlot != null && mapData.savedAdjustmentsBySlot.TryGetValue(slotIndex, out map))
			{
				return map;
			}
			return null;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000072A0 File Offset: 0x000054A0
		private bool CanAutoMap(ChaControl chaCtrl)
		{
			return this.CanAutoMap(chaCtrl, this._slotIndex);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000072B0 File Offset: 0x000054B0
		private bool CanAutoMap(ChaControl chaCtrl, int slotIndex)
		{
			if (chaCtrl == null)
			{
				return false;
			}
			if (this.GetBodyRenderer(chaCtrl) == null)
			{
				return false;
			}
			List<SkinnedMeshRenderer> clothRenderers = this.GetActiveClothRenderers(chaCtrl, slotIndex);
			if (clothRenderers.Count == 0)
			{
				return false;
			}
			return clothRenderers.Any((SkinnedMeshRenderer r) => r != null && r.bones != null && r.bones.Length != 0);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00007311 File Offset: 0x00005511
		private int GetPotentialBoneCount(ChaControl chaCtrl)
		{
			return this.GetPotentialBoneCount(chaCtrl, this._slotIndex);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00007320 File Offset: 0x00005520
		private int GetPotentialBoneCount(ChaControl chaCtrl, int slotIndex)
		{
			List<SkinnedMeshRenderer> activeClothRenderers = this.GetActiveClothRenderers(chaCtrl, slotIndex);
			int count = 0;
			foreach (SkinnedMeshRenderer renderer in activeClothRenderers)
			{
				if (!(renderer == null) && renderer.bones != null)
				{
					foreach (Transform bone in renderer.bones)
					{
						if (!(bone == null))
						{
							string name = this.NormalizeBoneName(bone.name);
							if (!string.IsNullOrEmpty(name) && this.IsAdjustableBoneName(name))
							{
								count++;
								if (count > 0)
								{
									return count;
								}
							}
						}
					}
				}
			}
			return count;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000073E0 File Offset: 0x000055E0
		private bool TryGetDicKey(ChaControl chaCtrl, out int dicKey)
		{
			dicKey = 0;
			if (chaCtrl == null)
			{
				return false;
			}
			foreach (KeyValuePair<int, ObjectCtrlInfo> kvp in Singleton<global::Studio.Studio>.Instance.dicObjectCtrl)
			{
				OCIChar oci = kvp.Value as OCIChar;
				if (oci != null && StudioObjectExtensions.GetChaControl(oci) == chaCtrl)
				{
					dicKey = kvp.Key;
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000746C File Offset: 0x0000566C
		private OCIChar FindOciCharByDicKey(Dictionary<int, OCIChar> map, int savedDicKey)
		{
			OCIChar oci;
			if (map.TryGetValue(savedDicKey, out oci))
			{
				return oci;
			}
			return null;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00007488 File Offset: 0x00005688
		private SkinnedMeshRenderer GetBodyRenderer(ChaControl chaCtrl)
		{
			if (chaCtrl == null || chaCtrl.objBody == null)
			{
				return null;
			}
			SkinnedMeshRenderer[] renderers = chaCtrl.objBody.GetComponentsInChildren<SkinnedMeshRenderer>();
			if (renderers == null || renderers.Length == 0)
			{
				return null;
			}
			SkinnedMeshRenderer best = null;
			int bestCount = -1;
			foreach (SkinnedMeshRenderer r in renderers)
			{
				if (!(r == null) && r.bones != null && r.bones.Length > bestCount)
				{
					best = r;
					bestCount = r.bones.Length;
				}
			}
			return best;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00007510 File Offset: 0x00005710
		private List<SkinnedMeshRenderer> GetActiveClothRenderers(ChaControl chaCtrl, int slotIndex)
		{
			List<SkinnedMeshRenderer> results = new List<SkinnedMeshRenderer>();
			GameObject[] clothes = this.GetClothesObjects(chaCtrl);
			if (clothes == null)
			{
				return results;
			}
			if (slotIndex < 0 || slotIndex >= clothes.Length)
			{
				return results;
			}
			for (int i = 0; i < clothes.Length; i++)
			{
				GameObject go = clothes[i];
				if (i == slotIndex && !(go == null))
				{
					SkinnedMeshRenderer[] renderers = go.GetComponentsInChildren<SkinnedMeshRenderer>(true);
					if (renderers != null && renderers.Length != 0)
					{
						results.AddRange(renderers);
					}
				}
			}
			return results;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000757B File Offset: 0x0000577B
		private List<SkinnedMeshRenderer> GetActiveClothRenderers(ChaControl chaCtrl)
		{
			return this.GetActiveClothRenderers(chaCtrl, this._slotIndex);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000758C File Offset: 0x0000578C
		private HashSet<string> GetActiveClothBoneNames(ChaControl chaCtrl, int slotIndex)
		{
			if (chaCtrl == null)
			{
				return null;
			}
			List<SkinnedMeshRenderer> renderers = this.GetActiveClothRenderers(chaCtrl, slotIndex);
			if (renderers == null || renderers.Count == 0)
			{
				return new HashSet<string>();
			}
			HashSet<string> names = new HashSet<string>(StringComparer.Ordinal);
			foreach (SkinnedMeshRenderer r in renderers)
			{
				if (!(r == null) && r.bones != null)
				{
					foreach (Transform bone in r.bones)
					{
						if (!(bone == null))
						{
							string name = this.NormalizeBoneName(bone.name);
							if (!string.IsNullOrEmpty(name))
							{
								names.Add(name);
							}
						}
					}
				}
			}
			return names;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00007664 File Offset: 0x00005864
		private void DrawClothSlotFilter()
		{
			GUILayout.Label("<color=#FF8C00>Cloth Slots</color>", this.RichLabel, Array.Empty<GUILayoutOption>());
			bool prevGuiEnabled = GUI.enabled;
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (GUILayout.Toggle(this._slotIndex == 0, ClothQuickTransform.ClothSlotLabels[0], GUI.skin.button, new GUILayoutOption[] { GUILayout.Width(70f) }))
			{
				this._slotIndex = 0;
			}
			if (GUILayout.Toggle(this._slotIndex == 1, ClothQuickTransform.ClothSlotLabels[1], GUI.skin.button, new GUILayoutOption[] { GUILayout.Width(70f) }))
			{
				this._slotIndex = 1;
			}
			GUI.enabled = prevGuiEnabled && !this.IsPaidOnlySlot(2);
			if (GUILayout.Toggle(this._slotIndex == 2, ClothQuickTransform.ClothSlotLabels[2], GUI.skin.button, new GUILayoutOption[] { GUILayout.Width(60f) }))
			{
				this._slotIndex = 2;
			}
			GUI.enabled = prevGuiEnabled && !this.IsPaidOnlySlot(3);
			if (GUILayout.Toggle(this._slotIndex == 3, ClothQuickTransform.ClothSlotLabels[3], GUI.skin.button, new GUILayoutOption[] { GUILayout.Width(70f) }))
			{
				this._slotIndex = 3;
			}
			GUI.enabled = prevGuiEnabled && !this.IsPaidOnlySlot(4);
			if (GUILayout.Toggle(this._slotIndex == 4, ClothQuickTransform.ClothSlotLabels[4], GUI.skin.button, new GUILayoutOption[] { GUILayout.Width(70f) }))
			{
				this._slotIndex = 4;
			}
			GUI.enabled = prevGuiEnabled;
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUI.enabled = prevGuiEnabled && !this.IsPaidOnlySlot(5);
			if (GUILayout.Toggle(this._slotIndex == 5, ClothQuickTransform.ClothSlotLabels[5], GUI.skin.button, new GUILayoutOption[] { GUILayout.Width(150f) }))
			{
				this._slotIndex = 5;
			}
			GUI.enabled = prevGuiEnabled && !this.IsPaidOnlySlot(6);
			if (GUILayout.Toggle(this._slotIndex == 6, ClothQuickTransform.ClothSlotLabels[6], GUI.skin.button, new GUILayoutOption[] { GUILayout.Width(70f) }))
			{
				this._slotIndex = 6;
			}
			GUI.enabled = prevGuiEnabled;
			GUILayout.EndHorizontal();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000078BC File Offset: 0x00005ABC
		private GameObject[] GetClothesObjects(ChaControl chaCtrl)
		{
			if (chaCtrl == null)
			{
				return null;
			}
			FieldInfo field = typeof(ChaControl).GetField("objClothes", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				return field.GetValue(chaCtrl) as GameObject[];
			}
			PropertyInfo prop = typeof(ChaControl).GetProperty("objClothes", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (prop != null)
			{
				return prop.GetValue(chaCtrl, null) as GameObject[];
			}
			return null;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00007930 File Offset: 0x00005B30
		private float ReadFloat(XmlNode node, string attrName, float fallback = 0f)
		{
			if (node == null || node.Attributes == null)
			{
				return fallback;
			}
			XmlAttribute attr = node.Attributes[attrName];
			if (attr == null)
			{
				return fallback;
			}
			float result;
			if (float.TryParse(attr.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
			{
				return result;
			}
			return fallback;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00007978 File Offset: 0x00005B78
		private string NormalizeBoneName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return name;
			}
			char[] buffer = new char[name.Length];
			int idx = 0;
			foreach (char c in name)
			{
				if (c > '\u001f' && c != '\u007f')
				{
					buffer[idx++] = c;
				}
			}
			string cleaned = new string(buffer, 0, idx).Trim();
			if (string.IsNullOrEmpty(cleaned))
			{
				return cleaned;
			}
			if (cleaned.EndsWith("_CTS", StringComparison.Ordinal))
			{
				cleaned = cleaned.Substring(0, cleaned.Length - "_CTS".Length);
			}
			int cloneIndex = cleaned.IndexOf("_CTClone_", StringComparison.Ordinal);
			if (cloneIndex >= 0)
			{
				cleaned = cleaned.Substring(0, cloneIndex);
			}
			return cleaned;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00007A2C File Offset: 0x00005C2C
		private void UpdateSelectedBoneHighlight()
		{
			ClothQuickTransformMapData mapData = this.EnsureCurrentMapData();
			if (mapData == null)
			{
				this.ClearSelectedBoneHighlight();
				return;
			}
			List<ClothQuickTransform.TransferEntry> entries = this.GetOrCreateTransferEntriesFor((mapData.ociChar != null) ? StudioObjectExtensions.GetChaControl(mapData.ociChar) : null, this._slotIndex);
			int selectedIndex = this.GetSelectedTransferIndex(mapData, this._slotIndex);
			if (selectedIndex < 0 || selectedIndex >= entries.Count)
			{
				this.ClearSelectedBoneHighlight();
				return;
			}
			ClothQuickTransform.TransferEntry entry = entries[selectedIndex];
			if (entry == null || entry.transfer == null)
			{
				this.ClearSelectedBoneHighlight();
				return;
			}
			this.EnsureSelectedBoneMarker();
			this._selectedBoneMarker.transform.SetParent(entry.transfer, false);
			this._selectedBoneMarker.transform.localPosition = Vector3.zero;
			this._selectedBoneMarker.transform.localRotation = Quaternion.identity;
			this._selectedBoneMarker.transform.localScale = Vector3.one * 1f;
			this._selectedBoneMarker.SetActive(true);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00007B24 File Offset: 0x00005D24
		private void EnsureSelectedBoneMarker()
		{
			if (this._selectedBoneMarker != null)
			{
				return;
			}
			GameObject marker = new GameObject("CTS_SelectedBoneMarker");
			marker.hideFlags = HideFlags.DontSave;
			if (this._selectedBoneMaterial == null)
			{
				this._selectedBoneMaterial = this.CreateSelectedBoneMaterial();
			}
			this.CreateWireSphere(marker.transform);
			this._selectedBoneMarker = marker;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00007B80 File Offset: 0x00005D80
		private Material CreateSelectedBoneMaterial()
		{
			Shader shader = Shader.Find("Unlit/Color");
			if (shader == null)
			{
				shader = Shader.Find("Standard");
			}
			if (shader == null)
			{
				return null;
			}
			return new Material(shader)
			{
				color = Color.green
			};
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00007BC8 File Offset: 0x00005DC8
		private void CreateWireSphere(Transform parent)
		{
			this.CreateWireCircle(parent, "Wire_XY", Vector3.forward);
			this.CreateWireCircle(parent, "Wire_XZ", Vector3.up);
			this.CreateWireCircle(parent, "Wire_YZ", Vector3.right);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00007C00 File Offset: 0x00005E00
		private void CreateWireCircle(Transform parent, string name, Vector3 normal)
		{
			GameObject gameObject = new GameObject(name);
			gameObject.hideFlags = HideFlags.DontSave;
			gameObject.transform.SetParent(parent, false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			LineRenderer lr = gameObject.AddComponent<LineRenderer>();
			lr.useWorldSpace = false;
			lr.loop = true;
			lr.positionCount = 24;
			lr.startWidth = 0.02f;
			lr.endWidth = 0.02f;
			if (this._selectedBoneMaterial != null)
			{
				lr.sharedMaterial = this._selectedBoneMaterial;
			}
			Quaternion rot = Quaternion.FromToRotation(Vector3.forward, normal);
			for (int i = 0; i < 24; i++)
			{
				float t = (float)i / 24f * 3.1415927f * 2f;
				Vector3 p = new Vector3(Mathf.Cos(t), Mathf.Sin(t), 0f);
				lr.SetPosition(i, rot * p);
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00007CF9 File Offset: 0x00005EF9
		private void ClearSelectedBoneHighlight()
		{
			if (this._selectedBoneMarker != null)
			{
				this._selectedBoneMarker.SetActive(false);
				this._selectedBoneMarker.transform.SetParent(null, false);
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00007D28 File Offset: 0x00005F28
		private void OnSceneSave(string path)
		{
			using (StringWriter stringWriter = new StringWriter())
			{
				using (XmlTextWriter xmlWriter = new XmlTextWriter(stringWriter))
				{
					xmlWriter.WriteStartElement("root");
					this.SceneWrite(path, xmlWriter);
					xmlWriter.WriteEndElement();
					ExtendedSave.SetSceneExtendedDataById("cloth_transform_slider", new PluginData
					{
						version = 0,
						data = { 
						{
							"sceneInfo",
							stringWriter.ToString()
						} }
					});
				}
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00007DBC File Offset: 0x00005FBC
		private void OnSceneLoad(string path)
		{
			PluginData data = ExtendedSave.GetSceneExtendedDataById("cloth_transform_slider");
			if (data == null)
			{
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml((string)data.data["sceneInfo"]);
			XmlNode node = xmlDocument.FirstChild;
			if (node == null)
			{
				return;
			}
			this.SceneLoad(path, node);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00007E0A File Offset: 0x0000600A
		private void OnSceneImport(string path)
		{
			ClothQuickTransform.Logger.LogMessage("Import not support");
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00007E1C File Offset: 0x0000601C
		private void SceneLoad(string path, XmlNode node)
		{
			if (node == null)
			{
				return;
			}
			this.ExecuteDelayed2(delegate
			{
				List<OCIChar> ociChars = (from kv in new SortedDictionary<int, ObjectCtrlInfo>(Singleton<global::Studio.Studio>.Instance.dicObjectCtrl).ToList<KeyValuePair<int, ObjectCtrlInfo>>()
					select kv.Value as OCIChar into c
					where c != null
					select c).ToList<OCIChar>();
				this.SceneRead(node, ociChars);
			}, 20);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00007E5C File Offset: 0x0000605C
		private void SceneRead(XmlNode node, List<OCIChar> ociChars)
		{
			Dictionary<int, OCIChar> ociCharByDicKey = new Dictionary<int, OCIChar>();
			foreach (KeyValuePair<int, ObjectCtrlInfo> kvp in Singleton<global::Studio.Studio>.Instance.dicObjectCtrl)
			{
				OCIChar oci = kvp.Value as OCIChar;
				if (oci != null)
				{
					ociCharByDicKey[kvp.Key] = oci;
				}
			}
			Dictionary<int, OCIChar> ociCharByHash = new Dictionary<int, OCIChar>();
			foreach (OCIChar oci2 in ociChars)
			{
				if (oci2 != null)
				{
					int hash = StudioObjectExtensions.GetChaControl(oci2).GetHashCode();
					if (!ociCharByHash.ContainsKey(hash))
					{
						ociCharByHash.Add(hash, oci2);
					}
				}
			}
			Dictionary<string, OCIChar> ociCharByName = new Dictionary<string, OCIChar>(StringComparer.Ordinal);
			foreach (OCIChar oci3 in ociChars)
			{
				if (oci3 != null && !(oci3.charInfo == null))
				{
					string name = oci3.charInfo.name;
					if (!string.IsNullOrEmpty(name) && !ociCharByName.ContainsKey(name))
					{
						ociCharByName.Add(name, oci3);
					}
				}
			}
			int restoredChars = 0;
			int restoredTransfers = 0;
			foreach (object obj in node.SelectNodes("character"))
			{
				XmlNode charNode = (XmlNode)obj;
				OCIChar ociChar = null;
				XmlAttribute xmlAttribute = charNode.Attributes["dicKey"];
				string dicKeyText = ((xmlAttribute != null) ? xmlAttribute.Value : null);
				int dicKeyValue;
				if (!string.IsNullOrEmpty(dicKeyText) && int.TryParse(dicKeyText, out dicKeyValue))
				{
					ociChar = this.FindOciCharByDicKey(ociCharByDicKey, dicKeyValue);
				}
				if (ociChar == null)
				{
					XmlAttribute xmlAttribute2 = charNode.Attributes["hash"];
					string hash2 = ((xmlAttribute2 != null) ? xmlAttribute2.Value : null);
					int hashValue;
					if (!string.IsNullOrEmpty(hash2) && int.TryParse(hash2, out hashValue))
					{
						ociCharByHash.TryGetValue(hashValue, out ociChar);
					}
				}
				if (ociChar == null)
				{
					XmlAttribute xmlAttribute3 = charNode.Attributes["name"];
					string name2 = ((xmlAttribute3 != null) ? xmlAttribute3.Value : null);
					if (!string.IsNullOrEmpty(name2))
					{
						ociCharByName.TryGetValue(name2, out ociChar);
					}
				}
				if (ociChar != null)
				{
					Dictionary<int, Dictionary<string, ClothQuickTransform.SavedAdjustment>> savedBySlot = new Dictionary<int, Dictionary<string, ClothQuickTransform.SavedAdjustment>>();
					foreach (object obj2 in charNode.SelectNodes("transfer"))
					{
						XmlNode transferNode = (XmlNode)obj2;
						XmlAttribute xmlAttribute4 = transferNode.Attributes["name"];
						string boneName = this.NormalizeBoneName((xmlAttribute4 != null) ? xmlAttribute4.Value : null);
						if (!string.IsNullOrEmpty(boneName))
						{
							int slotIndex = 0;
							XmlAttribute slotAttr = transferNode.Attributes["slot"];
							int slotValue;
							if (slotAttr != null && int.TryParse(slotAttr.Value, out slotValue))
							{
								slotIndex = slotValue;
							}
							ClothQuickTransform.SavedAdjustment adj = new ClothQuickTransform.SavedAdjustment
							{
								position = new Vector3(this.ReadFloat(transferNode, "posX", 0f), this.ReadFloat(transferNode, "posY", 0f), this.ReadFloat(transferNode, "posZ", 0f)),
								rotation = new Vector3(this.ReadFloat(transferNode, "rotX", 0f), this.ReadFloat(transferNode, "rotY", 0f), this.ReadFloat(transferNode, "rotZ", 0f)),
								scale = new Vector3(this.ReadFloat(transferNode, "scaleX", 1f), this.ReadFloat(transferNode, "scaleY", 1f), this.ReadFloat(transferNode, "scaleZ", 1f))
							};
							Dictionary<string, ClothQuickTransform.SavedAdjustment> slotMap;
							if (!savedBySlot.TryGetValue(slotIndex, out slotMap))
							{
								slotMap = new Dictionary<string, ClothQuickTransform.SavedAdjustment>();
								savedBySlot[slotIndex] = slotMap;
							}
							slotMap[boneName] = adj;
						}
					}
					int dicKey;
					this.TryGetDicKey(StudioObjectExtensions.GetChaControl(ociChar), out dicKey);
					int savedCount = savedBySlot.Values.Sum(delegate(Dictionary<string, ClothQuickTransform.SavedAdjustment> v)
					{
						if (v == null)
						{
							return 0;
						}
						return v.Count;
					});
					ClothQuickTransformMapData mapData = this.GetDataAndCreate(ociChar);
					if (mapData != null)
					{
						mapData.savedAdjustmentsBySlot = savedBySlot;
						mapData.transferEntriesBySlot = new Dictionary<int, List<ClothQuickTransform.TransferEntry>>();
						mapData.selectedTransferIndexBySlot = new Dictionary<int, int>();
						ChaControl chaCtrl = StudioObjectExtensions.GetChaControl(ociChar);
						if (chaCtrl != null && savedBySlot != null)
						{
							foreach (KeyValuePair<int, Dictionary<string, ClothQuickTransform.SavedAdjustment>> kv in savedBySlot)
							{
								int slotIndex2 = kv.Key;
								Dictionary<string, ClothQuickTransform.SavedAdjustment> slotMap2 = kv.Value;
								if (slotMap2 != null && slotMap2.Count != 0 && this.TryMarkPendingAutoRemap(chaCtrl, slotIndex2))
								{
									base.StartCoroutine(this.AutoMapDelayedForSlot(chaCtrl, slotIndex2, false));
								}
							}
						}
					}
					restoredChars++;
					restoredTransfers += savedCount;
				}
			}
			if (this._currentOCIChar != null)
			{
				this.RefreshMappingsForSelection(this._currentOCIChar);
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x000083F0 File Offset: 0x000065F0
		private void SceneWrite(string path, XmlTextWriter writer)
		{
			Dictionary<int, OCIChar> dictionary = new SortedDictionary<int, ObjectCtrlInfo>(Singleton<global::Studio.Studio>.Instance.dicObjectCtrl).Where((KeyValuePair<int, ObjectCtrlInfo> kv) => kv.Value is OCIChar).ToDictionary((KeyValuePair<int, ObjectCtrlInfo> kv) => kv.Key, (KeyValuePair<int, ObjectCtrlInfo> kv) => kv.Value as OCIChar);
			int count = dictionary.Count;
			int adjustmentChars = 0;
			foreach (KeyValuePair<int, OCIChar> kv2 in dictionary)
			{
				int dicKey = kv2.Key;
				OCIChar ociChar = kv2.Value;
				if (ociChar != null)
				{
					ClothQuickTransformMapData mapData = this.GetDataAndCreate(ociChar);
					if (mapData != null)
					{
						if (mapData.savedAdjustmentsBySlot == null)
						{
							mapData.savedAdjustmentsBySlot = new Dictionary<int, Dictionary<string, ClothQuickTransform.SavedAdjustment>>();
						}
						if (mapData.transferEntriesBySlot != null)
						{
							foreach (KeyValuePair<int, List<ClothQuickTransform.TransferEntry>> kvp in mapData.transferEntriesBySlot)
							{
								List<ClothQuickTransform.TransferEntry> list = kvp.Value;
								if (list != null && list.Count != 0)
								{
									mapData.savedAdjustmentsBySlot[kvp.Key] = this.CaptureAdjustments(list);
								}
							}
						}
						Dictionary<int, Dictionary<string, ClothQuickTransform.SavedAdjustment>> mapBySlot = mapData.savedAdjustmentsBySlot;
						if (mapBySlot != null && mapBySlot.Count != 0)
						{
							adjustmentChars++;
							writer.WriteStartElement("character");
							writer.WriteAttributeString("dicKey", dicKey.ToString(CultureInfo.InvariantCulture));
							writer.WriteAttributeString("hash", StudioObjectExtensions.GetChaControl(ociChar).GetHashCode().ToString(CultureInfo.InvariantCulture));
							writer.WriteAttributeString("name", (ociChar.charInfo != null) ? ociChar.charInfo.name : string.Empty);
							foreach (KeyValuePair<int, Dictionary<string, ClothQuickTransform.SavedAdjustment>> slotEntry in mapBySlot)
							{
								int slotIndex = slotEntry.Key;
								Dictionary<string, ClothQuickTransform.SavedAdjustment> map = slotEntry.Value;
								if (map != null && map.Count != 0)
								{
									foreach (KeyValuePair<string, ClothQuickTransform.SavedAdjustment> entry in map)
									{
										writer.WriteStartElement("transfer");
										writer.WriteAttributeString("slot", slotIndex.ToString(CultureInfo.InvariantCulture));
										writer.WriteAttributeString("name", entry.Key);
										string text = "posX";
										ClothQuickTransform.SavedAdjustment savedAdjustment = entry.Value;
										writer.WriteAttributeString(text, savedAdjustment.position.x.ToString(CultureInfo.InvariantCulture));
										string text2 = "posY";
										savedAdjustment = entry.Value;
										writer.WriteAttributeString(text2, savedAdjustment.position.y.ToString(CultureInfo.InvariantCulture));
										string text3 = "posZ";
										savedAdjustment = entry.Value;
										writer.WriteAttributeString(text3, savedAdjustment.position.z.ToString(CultureInfo.InvariantCulture));
										string text4 = "rotX";
										savedAdjustment = entry.Value;
										writer.WriteAttributeString(text4, savedAdjustment.rotation.x.ToString(CultureInfo.InvariantCulture));
										string text5 = "rotY";
										savedAdjustment = entry.Value;
										writer.WriteAttributeString(text5, savedAdjustment.rotation.y.ToString(CultureInfo.InvariantCulture));
										string text6 = "rotZ";
										savedAdjustment = entry.Value;
										writer.WriteAttributeString(text6, savedAdjustment.rotation.z.ToString(CultureInfo.InvariantCulture));
										string text7 = "scaleX";
										savedAdjustment = entry.Value;
										writer.WriteAttributeString(text7, savedAdjustment.scale.x.ToString(CultureInfo.InvariantCulture));
										string text8 = "scaleY";
										savedAdjustment = entry.Value;
										writer.WriteAttributeString(text8, savedAdjustment.scale.y.ToString(CultureInfo.InvariantCulture));
										string text9 = "scaleZ";
										savedAdjustment = entry.Value;
										writer.WriteAttributeString(text9, savedAdjustment.scale.z.ToString(CultureInfo.InvariantCulture));
										writer.WriteEndElement();
									}
								}
							}
							writer.WriteEndElement();
						}
					}
				}
			}
		}

		// Token: 0x04000030 RID: 48
		public const string Name = "ClothQuickTransform";

		// Token: 0x04000031 RID: 49
		public const string Version = "0.9.1.0";

		// Token: 0x04000032 RID: 50
		public const string GUID = "com.alton.illusionplugins.ClothQuickTransform";

		// Token: 0x04000033 RID: 51
		internal const string _ownerId = "Alton";

		// Token: 0x04000034 RID: 52
		internal string ReleaseType = "PayWall";

		// Token: 0x04000035 RID: 53
		private const int _saveVersion = 0;

		// Token: 0x04000036 RID: 54
		private const string _extSaveKey = "cloth_transform_slider";

		// Token: 0x04000037 RID: 55
		internal static ManualLogSource Logger;

		// Token: 0x04000038 RID: 56
		internal static ClothQuickTransform _self;

		// Token: 0x04000039 RID: 57
		private static string _assemblyLocation;

		// Token: 0x0400003A RID: 58
		internal bool _loaded;

		// Token: 0x0400003B RID: 59
		private AssetBundle _bundle;

		// Token: 0x0400003C RID: 60
		internal bool _ShowUI;

		// Token: 0x0400003D RID: 61
		private static SimpleToolbarToggle _toolbarButton;

		// Token: 0x0400003E RID: 62
		private const int _uniqueId = 1129596499;

		// Token: 0x0400003F RID: 63
		private Rect _windowRect = new Rect(140f, 10f, 340f, 10f);

		// Token: 0x04000040 RID: 64
		private bool _blockStudioCameraInput;

		// Token: 0x04000041 RID: 65
		internal OCIChar _currentOCIChar;

		// Token: 0x04000042 RID: 66
		private ClothQuickTransformMapData _currentMapData;

		// Token: 0x04000043 RID: 67
		private GameObject _selectedBoneMarker;

		// Token: 0x04000044 RID: 68
		private Material _selectedBoneMaterial;

		// Token: 0x04000045 RID: 69
		private const float _selectedBoneMarkerScale = 1f;

		// Token: 0x04000046 RID: 70
		private const int _selectedBoneMarkerSegments = 24;

		// Token: 0x04000047 RID: 71
		private const float _selectedBoneMarkerLineWidth = 0.02f;

		// Token: 0x04000048 RID: 72
		private static readonly Color ModifiedEntryColor = new Color(1f, 0f, 0f, 1f);

		// Token: 0x04000049 RID: 73
		private static readonly Color UnmodifiedEntryColor = new Color(0.75f, 0.95f, 0.75f, 1f);

		// Token: 0x0400004A RID: 74
		private const float TransformCompareEpsilon = 0.001f;

		// Token: 0x0400004B RID: 75
		private const float RotationCompareEpsilonDegrees = 0.1f;

		// Token: 0x0400004C RID: 76
		private static readonly float[] SliderStepOptions = new float[] { 1f, 0.1f, 0.01f, 0.001f };

		// Token: 0x0400004D RID: 77
		private int _posStepIndex = 1;

		// Token: 0x0400004E RID: 78
		private int _rotStepIndex = 1;

		// Token: 0x0400004F RID: 79
		private int _scaleStepIndex = 2;

		// Token: 0x04000050 RID: 80
		private int _slotIndex;

		// Token: 0x04000051 RID: 81
		private string _boneFilterText = string.Empty;

		// Token: 0x04000052 RID: 82
		private static readonly string[] ClothSlotLabels = new string[] { "Top", "Bottom", "Bra", "Pants", "Gloves", "Stockings", "Shoes" };

		// Token: 0x04000053 RID: 83
		private GUIStyle _richLabel;

		// Token: 0x02000027 RID: 39
		private enum WinkState
		{
			// Token: 0x0400007D RID: 125
			Idle,
			// Token: 0x0400007E RID: 126
			Playing
		}

		// Token: 0x02000028 RID: 40
		internal class RendererBoneRef
		{
			// Token: 0x0400007F RID: 127
			public SkinnedMeshRenderer renderer;

			// Token: 0x04000080 RID: 128
			public int boneIndex;

			// Token: 0x04000081 RID: 129
			public Transform originalBone;
		}

		// Token: 0x02000029 RID: 41
		internal class TransferEntry
		{
			// Token: 0x04000082 RID: 130
			public string boneName;

			// Token: 0x04000083 RID: 131
			public Transform bodyBone;

			// Token: 0x04000084 RID: 132
			public Transform transfer;

			// Token: 0x04000085 RID: 133
			public List<ClothQuickTransform.RendererBoneRef> refs = new List<ClothQuickTransform.RendererBoneRef>();
		}

		// Token: 0x0200002A RID: 42
		internal struct SavedAdjustment
		{
			// Token: 0x04000086 RID: 134
			public Vector3 position;

			// Token: 0x04000087 RID: 135
			public Vector3 rotation;

			// Token: 0x04000088 RID: 136
			public Vector3 scale;
		}

		// Token: 0x0200002B RID: 43
		[HarmonyPatch(typeof(global::Studio.Studio), "InitScene", new Type[] { typeof(bool) })]
		private static class Studio_InitScene_Patches
		{
			// Token: 0x06000145 RID: 325 RVA: 0x00008F4F File Offset: 0x0000714F
			private static bool Prefix(object __instance, bool _close)
			{
				ClothQuickTransform._self.SceneInit();
				return true;
			}
		}

		// Token: 0x0200002C RID: 44
		[HarmonyPatch(typeof(ChaControl), "ChangeClothes", new Type[]
		{
			typeof(int),
			typeof(int),
			typeof(bool)
		})]
		private static class ChaControl_ChangeClothes_Patches
		{
			// Token: 0x06000146 RID: 326 RVA: 0x00008F5C File Offset: 0x0000715C
			private static void Postfix(ChaControl __instance, int kind, int id, bool forceChange)
			{
				if (StudioObjectExtensions.GetOCIChar(__instance) != null)
				{
					if (ClothQuickTransform._self == null || !ClothQuickTransform._self._loaded)
					{
						return;
					}
					int slotIndex;
					if (!ClothQuickTransform._self.TryResolveClothSlotIndex(kind, out slotIndex))
					{
						return;
					}
					ClothQuickTransform._self.ResetAllMapDataForClothesChange(__instance);
					if (ClothQuickTransform._self._ShowUI && ClothQuickTransform._self.TryMarkPendingAutoRemap(__instance, slotIndex))
					{
						ClothQuickTransform._self.StartCoroutine(ClothQuickTransform._self.AutoMapDelayedForSlot(__instance, slotIndex, true));
					}
				}
			}
		}

		// Token: 0x0200002D RID: 45
		[HarmonyPatch(typeof(OCIChar), "ChangeChara", new Type[] { typeof(string) })]
		internal static class OCIChar_ChangeChara_Patches
		{
			// Token: 0x06000147 RID: 327 RVA: 0x00008FD8 File Offset: 0x000071D8
			public static void Postfix(OCIChar __instance, string _path)
			{
				if (__instance != null)
				{
					if (ClothQuickTransform._self == null || !ClothQuickTransform._self._loaded)
					{
						return;
					}
					ChaControl chaCtrl = StudioObjectExtensions.GetChaControl(__instance);
					if (chaCtrl == null)
					{
						return;
					}
					ClothQuickTransform._self.ResetAllMapDataForClothesChange(chaCtrl);
					if (ClothQuickTransform._self._ShowUI && ClothQuickTransform._self._currentOCIChar == __instance)
					{
						ClothQuickTransform._self.RefreshMappingsForSelection(__instance);
					}
				}
			}
		}

		// Token: 0x0200002E RID: 46
		[HarmonyPatch(typeof(ChaControl), "SetAccessoryStateAll", new Type[] { typeof(bool) })]
		internal static class ChaControl_SetAccessoryStateAll_Patches
		{
			// Token: 0x06000148 RID: 328 RVA: 0x00009044 File Offset: 0x00007244
			public static void Postfix(ChaControl __instance, bool show)
			{
				OCIChar ociChar = StudioObjectExtensions.GetOCIChar(__instance);
				if (ociChar != null)
				{
					if (ClothQuickTransform._self == null || !ClothQuickTransform._self._loaded)
					{
						return;
					}
					ClothQuickTransform._self.ResetAllMapDataForClothesChange(__instance);
					if (ClothQuickTransform._self._ShowUI && ClothQuickTransform._self.IsCurrentChar(__instance))
					{
						ClothQuickTransform._self.RefreshMappingsForSelection(ociChar);
						int slotIndex = ClothQuickTransform._self._slotIndex;
						List<ClothQuickTransform.TransferEntry> entries = ClothQuickTransform._self.GetOrCreateTransferEntriesFor(__instance, slotIndex);
						if ((entries == null || entries.Count == 0) && ClothQuickTransform._self.TryMarkPendingAutoRemap(__instance, slotIndex))
						{
							ClothQuickTransform._self.StartCoroutine(ClothQuickTransform._self.AutoMapDelayedForSlot(__instance, slotIndex, true));
						}
					}
				}
			}
		}

		// Token: 0x0200002F RID: 47
		[HarmonyPatch(typeof(global::Studio.CameraControl), "InputMouseProc")]
		private static class CameraControl_InputMouseProc_Patches
		{
			// Token: 0x06000149 RID: 329 RVA: 0x000090F0 File Offset: 0x000072F0
			private static bool Prefix()
			{
				return ClothQuickTransform._self == null || !ClothQuickTransform._self._loaded || !ClothQuickTransform._self._ShowUI || !ClothQuickTransform._self._blockStudioCameraInput;
			}
		}
	}
}
