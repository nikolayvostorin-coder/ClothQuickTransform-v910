using System;
using System.Collections.Generic;
using Studio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ToolBox.Extensions
{
	// Token: 0x0200000F RID: 15
	internal static class IMGUIExtensions
	{
		// Token: 0x0600005A RID: 90 RVA: 0x00002D68 File Offset: 0x00000F68
		public static void SetGlobalFontSize(int size)
		{
			foreach (object obj in GUI.skin)
			{
				((GUIStyle)obj).fontSize = size;
			}
			GUI.skin = GUI.skin;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002DC8 File Offset: 0x00000FC8
		public static void ResetFontSize()
		{
			IMGUIExtensions.SetGlobalFontSize(0);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002DD0 File Offset: 0x00000FD0
		public static void DrawBackground(Rect rect)
		{
			Color backgroundColor = GUI.backgroundColor;
			GUI.backgroundColor = IMGUIExtensions._backgroundColor;
			GUI.Box(rect, "", IMGUIExtensions._customBoxStyle);
			GUI.backgroundColor = backgroundColor;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002DF8 File Offset: 0x00000FF8
		public static RectTransform CreateUGUIPanelForIMGUI(bool addDisableCameraControlComponent = false)
		{
			if (IMGUIExtensions._canvas == null)
			{
				GameObject g = GameObject.Find("IMGUIBackgrounds");
				if (g != null)
				{
					IMGUIExtensions._canvas = g.GetComponent<Canvas>();
				}
				if (IMGUIExtensions._canvas == null)
				{
					GameObject gameObject = new GameObject("IMGUIBackgrounds", new Type[]
					{
						typeof(Canvas),
						typeof(CanvasScaler),
						typeof(GraphicRaycaster)
					});
					gameObject.hideFlags |= HideFlags.HideInHierarchy;
					IMGUIExtensions._canvas = gameObject.GetComponent<Canvas>();
					IMGUIExtensions._canvas.renderMode = 0;
					IMGUIExtensions._canvas.pixelPerfect = true;
					IMGUIExtensions._canvas.sortingOrder = 999;
					CanvasScaler component = gameObject.GetComponent<CanvasScaler>();
					component.uiScaleMode = 1;
					component.referencePixelsPerUnit = 100f;
					component.screenMatchMode = 1;
					GraphicRaycaster component2 = gameObject.GetComponent<GraphicRaycaster>();
					component2.ignoreReversedGraphics = true;
					component2.blockingObjects = 0;
					global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
				}
			}
			GameObject gameObject2 = new GameObject("Background", new Type[]
			{
				typeof(RectTransform),
				typeof(CanvasRenderer),
				typeof(RawImage)
			});
			gameObject2.transform.SetParent(IMGUIExtensions._canvas.transform, false);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.identity;
			gameObject2.transform.localScale = Vector3.one;
			RawImage component3 = gameObject2.GetComponent<RawImage>();
			component3.color = new Color32(127, 127, 127, 2);
			component3.raycastTarget = true;
			RectTransform rt = (RectTransform)gameObject2.transform;
			rt.anchorMin = new Vector2(0.5f, 0.5f);
			rt.anchorMax = new Vector2(0.5f, 0.5f);
			rt.pivot = new Vector2(0f, 1f);
			gameObject2.gameObject.SetActive(false);
			if (addDisableCameraControlComponent)
			{
				rt.gameObject.AddComponent<IMGUIExtensions.DisableCameraControlOnClick>();
			}
			return rt;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002FF8 File Offset: 0x000011F8
		public static void FitRectTransformToRect(RectTransform transform, Rect rect)
		{
			Vector2 min;
			Vector2 max;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)IMGUIExtensions._canvas.transform, new Vector2(rect.xMin, rect.yMax), IMGUIExtensions._canvas.worldCamera, ref min) && RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)IMGUIExtensions._canvas.transform, new Vector2(rect.xMax, rect.yMin), IMGUIExtensions._canvas.worldCamera, ref max))
			{
				transform.offsetMin = new Vector2(min.x, -min.y);
				transform.offsetMax = new Vector2(max.x, -max.y);
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000030A0 File Offset: 0x000012A0
		public static void FloatValue(string label, float value, float left, float right, string valueFormat = "", Action<float> onChanged = null)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (label != null)
			{
				GUILayout.Label(label, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
			}
			float newValue = GUILayout.HorizontalSlider(value, left, right, Array.Empty<GUILayoutOption>());
			string valueString = newValue.ToString(valueFormat);
			string newValueString = GUILayout.TextField(valueString, new GUILayoutOption[] { GUILayout.Width(50f) });
			float parseResult;
			if (newValueString != valueString && float.TryParse(newValueString, out parseResult))
			{
				newValue = parseResult;
			}
			GUILayout.EndHorizontal();
			if (onChanged != null && !Mathf.Approximately(value, newValue))
			{
				onChanged(newValue);
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003130 File Offset: 0x00001330
		public static void FloatValue(string label, float value, string valueFormat = "", Action<float> onChanged = null)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (label != null)
			{
				GUILayout.Label(label, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
			}
			string valueString = value.ToString(valueFormat);
			string newValueString = GUILayout.TextField(valueString, new GUILayoutOption[] { GUILayout.ExpandWidth(true) });
			float parseResult;
			if (newValueString != valueString && float.TryParse(newValueString, out parseResult) && onChanged != null)
			{
				onChanged(parseResult);
			}
			GUILayout.EndHorizontal();
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000031A0 File Offset: 0x000013A0
		public static void IntValue(string label, int value, int left, int right, string valueFormat = "", Action<int> onChanged = null)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (label != null)
			{
				GUILayout.Label(label, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
			}
			int newValue = Mathf.RoundToInt(GUILayout.HorizontalSlider((float)value, (float)left, (float)right, Array.Empty<GUILayoutOption>()));
			string valueString = newValue.ToString(valueFormat);
			string newValueString = GUILayout.TextField(valueString, new GUILayoutOption[] { GUILayout.Width(50f) });
			int parseResult;
			if (newValueString != valueString && int.TryParse(newValueString, out parseResult))
			{
				newValue = parseResult;
			}
			GUILayout.EndHorizontal();
			if (onChanged != null && !Mathf.Approximately((float)value, (float)newValue))
			{
				onChanged(newValue);
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000323C File Offset: 0x0000143C
		public static void IntValue(string label, int value, string valueFormat = "", Action<int> onChanged = null)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (label != null)
			{
				GUILayout.Label(label, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
			}
			string valueString = value.ToString(valueFormat);
			string newValueString = GUILayout.TextField(valueString, new GUILayoutOption[] { GUILayout.ExpandWidth(true) });
			int parseResult;
			if (newValueString != valueString && int.TryParse(newValueString, out parseResult) && onChanged != null)
			{
				onChanged(parseResult);
			}
			GUILayout.EndHorizontal();
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000032AC File Offset: 0x000014AC
		public static void ColorValue(string label, Color color, Color reset, Action<Color> onChanged, bool simplePicker = false, bool simplePickerShowAlpha = true, bool simplePickerHSV = false)
		{
			IMGUIExtensions.ColorValue(label, color, reset, "", onChanged, simplePicker, simplePickerShowAlpha, simplePickerHSV);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000032C4 File Offset: 0x000014C4
		public static void ColorValue(string label, Color color, Color reset, string tooltip, Action<Color> onChanged, bool simplePicker = false, bool simplePickerShowAlpha = true, bool simplePickerHSV = false)
		{
			if (!simplePicker)
			{
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				if (label != null)
				{
					GUILayout.Label(new GUIContent(label, tooltip), new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				}
				if (GUILayout.Button(GUIContent.none, new GUILayoutOption[] { GUILayout.Height(60f) }))
				{
					if (Singleton<global::Studio.Studio>.Instance.colorPalette.visible)
					{
						Singleton<global::Studio.Studio>.Instance.colorPalette.visible = false;
					}
					else
					{
						Singleton<global::Studio.Studio>.Instance.colorPalette.Setup(label, color, onChanged, true);
					}
				}
				Rect layoutRectangle = GUILayoutUtility.GetLastRect();
				layoutRectangle.xMin += 6f;
				layoutRectangle.xMax -= 6f;
				layoutRectangle.yMin += 6f;
				layoutRectangle.yMax -= 6f;
				IMGUIExtensions._simpleTexture.SetPixel(0, 0, color);
				IMGUIExtensions._simpleTexture.Apply(false);
				GUI.DrawTexture(layoutRectangle, IMGUIExtensions._simpleTexture, ScaleMode.StretchToFill, true);
				if (GUILayout.Button("Reset", new GUILayoutOption[] { GUILayout.ExpandWidth(false) }))
				{
					onChanged(reset);
				}
				GUILayout.EndHorizontal();
				return;
			}
			GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (label != null)
			{
				GUILayout.Label(new GUIContent(label, tooltip), new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
			}
			GUILayout.FlexibleSpace();
			bool shouldReset = GUILayout.Button("Reset", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
			GUILayout.EndHorizontal();
			Color newColor = color;
			if (simplePickerHSV)
			{
				float h;
				float s;
				float v;
				Color.RGBToHSV(color, out h, out s, out v);
				h *= 360f;
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("H", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				h = GUILayout.HorizontalSlider(h, 0f, 359.99f, Array.Empty<GUILayoutOption>());
				float newValue;
				if (float.TryParse(GUILayout.TextField(h.ToString("0.0"), new GUILayoutOption[] { GUILayout.Width(50f) }), out newValue))
				{
					h = newValue;
				}
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("S", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				s = GUILayout.HorizontalSlider(s, 0f, 1f, Array.Empty<GUILayoutOption>());
				if (float.TryParse(GUILayout.TextField(s.ToString("0.000"), new GUILayoutOption[] { GUILayout.Width(50f) }), out newValue))
				{
					s = newValue;
				}
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("V", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				v = GUILayout.HorizontalSlider(v, 0f, 1f, Array.Empty<GUILayoutOption>());
				if (float.TryParse(GUILayout.TextField(v.ToString("0.000"), new GUILayoutOption[] { GUILayout.Width(50f) }), out newValue))
				{
					v = newValue;
				}
				GUILayout.EndHorizontal();
				newColor = Color.HSVToRGB(Mathf.Clamp01(h / 360f), Mathf.Clamp01(s), v);
				newColor.a = color.a;
			}
			else
			{
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("R", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				newColor.r = GUILayout.HorizontalSlider(newColor.r, 0f, 1f, Array.Empty<GUILayoutOption>());
				float newValue2;
				if (float.TryParse(GUILayout.TextField(newColor.r.ToString("0.000"), new GUILayoutOption[] { GUILayout.Width(50f) }), out newValue2))
				{
					newColor.r = newValue2;
				}
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("G", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				newColor.g = GUILayout.HorizontalSlider(newColor.g, 0f, 1f, Array.Empty<GUILayoutOption>());
				if (float.TryParse(GUILayout.TextField(newColor.g.ToString("0.000"), new GUILayoutOption[] { GUILayout.Width(50f) }), out newValue2))
				{
					newColor.g = newValue2;
				}
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("B", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				newColor.b = GUILayout.HorizontalSlider(newColor.b, 0f, 1f, Array.Empty<GUILayoutOption>());
				if (float.TryParse(GUILayout.TextField(newColor.b.ToString("0.000"), new GUILayoutOption[] { GUILayout.Width(50f) }), out newValue2))
				{
					newColor.b = newValue2;
				}
				GUILayout.EndHorizontal();
			}
			if (simplePickerShowAlpha)
			{
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("A", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				newColor.a = GUILayout.HorizontalSlider(newColor.a, 0f, 1f, Array.Empty<GUILayoutOption>());
				float newValue3;
				if (float.TryParse(GUILayout.TextField(newColor.a.ToString("0.000"), new GUILayoutOption[] { GUILayout.Width(50f) }), out newValue3))
				{
					newColor.a = newValue3;
				}
				GUILayout.EndHorizontal();
			}
			GUILayout.Box("", new GUILayoutOption[] { GUILayout.Height(40f) });
			IMGUIExtensions._simpleTexture.SetPixel(0, 0, color);
			IMGUIExtensions._simpleTexture.Apply(false);
			GUI.DrawTexture(GUILayoutUtility.GetLastRect(), IMGUIExtensions._simpleTexture, ScaleMode.StretchToFill, true);
			if (color != newColor)
			{
				onChanged(newColor);
			}
			GUILayout.EndVertical();
			if (shouldReset)
			{
				onChanged(reset);
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003864 File Offset: 0x00001A64
		public static void ColorValue(string label, Color color, Action<Color> onChanged, bool simplePicker = false, bool simplePickerShowAlpha = true, bool simplePickerHSV = false)
		{
			if (!simplePicker)
			{
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				if (label != null)
				{
					GUILayout.Label(label, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				}
				if (GUILayout.Button(GUIContent.none, new GUILayoutOption[] { GUILayout.Height(60f) }))
				{
					if (Singleton<global::Studio.Studio>.Instance.colorPalette.visible)
					{
						Singleton<global::Studio.Studio>.Instance.colorPalette.visible = false;
					}
					else
					{
						Singleton<global::Studio.Studio>.Instance.colorPalette.Setup(label, color, onChanged, true);
					}
				}
				Rect layoutRectangle = GUILayoutUtility.GetLastRect();
				layoutRectangle.xMin += 6f;
				layoutRectangle.xMax -= 6f;
				layoutRectangle.yMin += 6f;
				layoutRectangle.yMax -= 6f;
				IMGUIExtensions._simpleTexture.SetPixel(0, 0, color);
				IMGUIExtensions._simpleTexture.Apply(false);
				GUI.DrawTexture(layoutRectangle, IMGUIExtensions._simpleTexture, ScaleMode.StretchToFill, true);
				GUILayout.EndHorizontal();
				return;
			}
			GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
			if (label != null)
			{
				GUILayout.Label(label, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
			}
			Color newColor = color;
			if (simplePickerHSV)
			{
				float h;
				float s;
				float v;
				Color.RGBToHSV(newColor, out h, out s, out v);
				h *= 360f;
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("H", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				h = GUILayout.HorizontalSlider(h, 0f, 359.99f, Array.Empty<GUILayoutOption>());
				float newValue;
				if (float.TryParse(GUILayout.TextField(h.ToString("0.0"), new GUILayoutOption[] { GUILayout.Width(50f) }), out newValue))
				{
					h = newValue;
				}
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("S", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				s = GUILayout.HorizontalSlider(s, 0f, 1f, Array.Empty<GUILayoutOption>());
				if (float.TryParse(GUILayout.TextField(s.ToString("0.000"), new GUILayoutOption[] { GUILayout.Width(50f) }), out newValue))
				{
					s = newValue;
				}
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("V", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				v = GUILayout.HorizontalSlider(v, 0f, 1f, Array.Empty<GUILayoutOption>());
				if (float.TryParse(GUILayout.TextField(v.ToString("0.000"), new GUILayoutOption[] { GUILayout.Width(50f) }), out newValue))
				{
					v = newValue;
				}
				GUILayout.EndHorizontal();
				newColor = Color.HSVToRGB(Mathf.Clamp01(h / 360f), Mathf.Clamp01(s), v);
				newColor.a = color.a;
			}
			else
			{
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("R", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				newColor.r = GUILayout.HorizontalSlider(newColor.r, 0f, 1f, Array.Empty<GUILayoutOption>());
				float newValue2;
				if (float.TryParse(GUILayout.TextField(newColor.r.ToString("0.000"), new GUILayoutOption[] { GUILayout.Width(50f) }), out newValue2))
				{
					newColor.r = newValue2;
				}
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("G", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				newColor.g = GUILayout.HorizontalSlider(newColor.g, 0f, 1f, Array.Empty<GUILayoutOption>());
				if (float.TryParse(GUILayout.TextField(newColor.g.ToString("0.000"), new GUILayoutOption[] { GUILayout.Width(50f) }), out newValue2))
				{
					newColor.g = newValue2;
				}
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("B", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				newColor.b = GUILayout.HorizontalSlider(newColor.b, 0f, 1f, Array.Empty<GUILayoutOption>());
				if (float.TryParse(GUILayout.TextField(newColor.b.ToString("0.000"), new GUILayoutOption[] { GUILayout.Width(50f) }), out newValue2))
				{
					newColor.b = newValue2;
				}
				GUILayout.EndHorizontal();
			}
			if (simplePickerShowAlpha)
			{
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("A", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				newColor.a = GUILayout.HorizontalSlider(newColor.a, 0f, 1f, Array.Empty<GUILayoutOption>());
				float newValue3;
				if (float.TryParse(GUILayout.TextField(newColor.a.ToString("0.000"), new GUILayoutOption[] { GUILayout.Width(50f) }), out newValue3))
				{
					newColor.a = newValue3;
				}
				GUILayout.EndHorizontal();
			}
			GUILayout.Box("", new GUILayoutOption[] { GUILayout.Height(40f) });
			IMGUIExtensions._simpleTexture.SetPixel(0, 0, color);
			IMGUIExtensions._simpleTexture.Apply(false);
			GUI.DrawTexture(GUILayoutUtility.GetLastRect(), IMGUIExtensions._simpleTexture, ScaleMode.StretchToFill, true);
			if (color != newColor)
			{
				onChanged(newColor);
			}
			GUILayout.EndVertical();
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003D98 File Offset: 0x00001F98
		public static void LayerMaskValue(string label, int value, int columns = 2, Action<int> onChanged = null)
		{
			if (IMGUIExtensions._layerNames == null)
			{
				IMGUIExtensions._layerNames = new SortedList<int, string>(32);
				for (int i = 0; i < 32; i++)
				{
					string name = LayerMask.LayerToName(i);
					if (!string.IsNullOrEmpty(name))
					{
						IMGUIExtensions._layerNames.Add(i, name);
					}
				}
			}
			IMGUIExtensions.LayerMaskValue(label, value, IMGUIExtensions._layerNames, columns, onChanged);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003DF0 File Offset: 0x00001FF0
		public static void LayerMaskValue(string label, int value, SortedList<int, string> layerNames, int columns = 2, Action<int> onChanged = null)
		{
			GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
			if (label != null)
			{
				GUILayout.Label(label, Array.Empty<GUILayoutOption>());
			}
			int newValue = value;
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
			int columnSize = Mathf.CeilToInt((float)layerNames.Count / (float)columns);
			int shown = 0;
			foreach (KeyValuePair<int, string> kvp in layerNames)
			{
				if (shown != 0 && shown % columnSize == 0)
				{
					GUILayout.EndVertical();
					GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
				}
				if (GUILayout.Toggle((newValue & (1 << kvp.Key)) != 0, string.Format("{0}: {1}", kvp.Key, kvp.Value), Array.Empty<GUILayoutOption>()))
				{
					newValue |= 1 << kvp.Key;
				}
				else
				{
					newValue &= ~(1 << kvp.Key);
				}
				shown++;
			}
			GUILayout.EndVertical();
			GUILayout.EndHorizontal();
			GUILayout.EndVertical();
			if (value != newValue && onChanged != null)
			{
				onChanged(newValue);
			}
		}

		// Token: 0x0400001F RID: 31
		private static readonly GUIStyle _customBoxStyle = new GUIStyle
		{
			normal = new GUIStyleState
			{
				background = Texture2D.whiteTexture
			}
		};

		// Token: 0x04000020 RID: 32
		private static readonly Color _backgroundColor = new Color(0f, 0f, 0f, 0.5f);

		// Token: 0x04000021 RID: 33
		private static readonly Texture2D _simpleTexture = new Texture2D(1, 1, TextureFormat.ARGB32, false);

		// Token: 0x04000022 RID: 34
		private static Canvas _canvas = null;

		// Token: 0x04000023 RID: 35
		private static SortedList<int, string> _layerNames;

		// Token: 0x02000020 RID: 32
		private class DisableCameraControlOnClick : UIBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IEndDragHandler
		{
			// Token: 0x0600011C RID: 284 RVA: 0x00008B16 File Offset: 0x00006D16
			public void OnPointerDown(PointerEventData eventData)
			{
				this.SetCameraControlEnabled(false);
			}

			// Token: 0x0600011D RID: 285 RVA: 0x00008B1F File Offset: 0x00006D1F
			public void OnPointerUp(PointerEventData eventData)
			{
				this.SetCameraControlEnabled(true);
			}

			// Token: 0x0600011E RID: 286 RVA: 0x00008B28 File Offset: 0x00006D28
			public void OnEndDrag(PointerEventData eventData)
			{
				this.SetCameraControlEnabled(true);
			}

			// Token: 0x0600011F RID: 287 RVA: 0x00008B34 File Offset: 0x00006D34
			private void SetCameraControlEnabled(bool e)
			{
				if (Camera.main != null)
				{
					global::CameraControl control = Camera.main.GetComponent<global::CameraControl>();
					if (control != null)
					{
						this._cameraControlEnabled = e;
						control.NoCtrlCondition = new BaseCameraControl.NoCtrlFunc(this.NoCtrlCondition);
					}
				}
			}

			// Token: 0x06000120 RID: 288 RVA: 0x00008B7B File Offset: 0x00006D7B
			private bool NoCtrlCondition()
			{
				return !this._cameraControlEnabled;
			}

			// Token: 0x06000121 RID: 289 RVA: 0x00008B88 File Offset: 0x00006D88
			public override void OnDisable()
			{
				base.OnDisable();
				if (!this._cameraControlEnabled)
				{
					Camera main = Camera.main;
					Delegate @delegate;
					if (main == null)
					{
						@delegate = null;
					}
					else
					{
						global::CameraControl component = main.GetComponent<global::CameraControl>();
						@delegate = ((component != null) ? component.NoCtrlCondition : null);
					}
					if (@delegate == new BaseCameraControl.NoCtrlFunc(this.NoCtrlCondition))
					{
						this.SetCameraControlEnabled(true);
					}
				}
			}

			// Token: 0x04000063 RID: 99
			private bool _cameraControlEnabled = true;
		}
	}
}
