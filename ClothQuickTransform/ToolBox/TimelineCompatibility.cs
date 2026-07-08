using System;
using System.Reflection;
using System.Xml;
using Studio;
using ToolBox.Extensions;
using UnityEngine;

namespace ToolBox
{
	// Token: 0x02000009 RID: 9
	internal class TimelineCompatibility
	{
		// Token: 0x0600002D RID: 45 RVA: 0x0000251C File Offset: 0x0000071C
		public static bool Init()
		{
			try
			{
				Type timelineType = Type.GetType("Timeline.Timeline,Timeline");
				if (timelineType != null)
				{
					TimelineCompatibility._getPlaybackTime = (Func<float>)Delegate.CreateDelegate(typeof(Func<float>), timelineType.GetProperty("playbackTime", BindingFlags.Static | BindingFlags.Public).GetGetMethod());
					TimelineCompatibility._getDuration = (Func<float>)Delegate.CreateDelegate(typeof(Func<float>), timelineType.GetProperty("duration", BindingFlags.Static | BindingFlags.Public).GetGetMethod());
					TimelineCompatibility._getIsPlaying = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), timelineType.GetProperty("isPlaying", BindingFlags.Static | BindingFlags.Public).GetGetMethod());
					TimelineCompatibility._play = (Action)Delegate.CreateDelegate(typeof(Action), timelineType.GetMethod("Play", BindingFlags.Static | BindingFlags.Public));
					TimelineCompatibility._stop = (Action)Delegate.CreateDelegate(typeof(Action), timelineType.GetMethod("Stop", BindingFlags.Static | BindingFlags.Public));
					TimelineCompatibility._addInterpolableModelStatic = timelineType.GetMethod("AddInterpolableModelStatic", BindingFlags.Static | BindingFlags.Public);
					TimelineCompatibility._addInterpolableModelDynamic = timelineType.GetMethod("AddInterpolableModelDynamic", BindingFlags.Static | BindingFlags.Public);
					TimelineCompatibility._refreshInterpolablesList = (Action)Delegate.CreateDelegate(typeof(Action), timelineType.GetMethod("RefreshInterpolablesList", BindingFlags.Static | BindingFlags.Public));
					TimelineCompatibility._estimateRealDuration = timelineType.GetMethod("EstimateRealDuration", BindingFlags.Static | BindingFlags.Public);
					TimelineCompatibility._interpolableDelegate = Type.GetType("Timeline.InterpolableDelegate,Timeline");
					return true;
				}
			}
			catch (Exception e)
			{
				string text = "Exception caught when trying to find Timeline: ";
				Exception ex = e;
				global::UnityEngine.Debug.LogError(text + ((ex != null) ? ex.ToString() : null));
			}
			return false;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000026BC File Offset: 0x000008BC
		public static float GetPlaybackTime()
		{
			return TimelineCompatibility._getPlaybackTime();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000026C8 File Offset: 0x000008C8
		public static float GetDuration()
		{
			return TimelineCompatibility._getDuration();
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000026D4 File Offset: 0x000008D4
		public static bool GetIsPlaying()
		{
			return TimelineCompatibility._getIsPlaying();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000026E0 File Offset: 0x000008E0
		public static void Play()
		{
			TimelineCompatibility._play();
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000026EC File Offset: 0x000008EC
		public static void Stop()
		{
			TimelineCompatibility._stop();
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000026F8 File Offset: 0x000008F8
		public static void AddInterpolableModelStatic(string owner, string id, object parameter, string name, ToolBox.Extensions.Action<ObjectCtrlInfo, object, object, object, float> interpolateBefore, ToolBox.Extensions.Action<ObjectCtrlInfo, object, object, object, float> interpolateAfter, Func<ObjectCtrlInfo, bool> isCompatibleWithTarget, Func<ObjectCtrlInfo, object, object> getValue, Func<object, XmlNode, object> readValueFromXml, Action<object, XmlTextWriter, object> writeValueToXml, Func<ObjectCtrlInfo, XmlNode, object> readParameterFromXml = null, Action<ObjectCtrlInfo, XmlTextWriter, object> writeParameterToXml = null, Func<ObjectCtrlInfo, object, object, object, bool> checkIntegrity = null, bool useOciInHash = true, Func<string, ObjectCtrlInfo, object, string> getFinalName = null, Func<ObjectCtrlInfo, object, bool> shouldShow = null)
		{
			Delegate ib = null;
			if (interpolateBefore != null)
			{
				ib = Delegate.CreateDelegate(TimelineCompatibility._interpolableDelegate, interpolateBefore.Target, interpolateBefore.Method);
			}
			Delegate ia = null;
			if (interpolateAfter != null)
			{
				ia = Delegate.CreateDelegate(TimelineCompatibility._interpolableDelegate, interpolateAfter.Target, interpolateAfter.Method);
			}
			TimelineCompatibility._addInterpolableModelStatic.Invoke(null, new object[]
			{
				owner, id, parameter, name, ib, ia, isCompatibleWithTarget, getValue, readValueFromXml, writeValueToXml,
				readParameterFromXml, writeParameterToXml, checkIntegrity, useOciInHash, getFinalName, shouldShow
			});
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000027AC File Offset: 0x000009AC
		public static void AddInterpolableModelDynamic(string owner, string id, string name, ToolBox.Extensions.Action<ObjectCtrlInfo, object, object, object, float> interpolateBefore, ToolBox.Extensions.Action<ObjectCtrlInfo, object, object, object, float> interpolateAfter, Func<ObjectCtrlInfo, bool> isCompatibleWithTarget, Func<ObjectCtrlInfo, object, object> getValue, Func<object, XmlNode, object> readValueFromXml, Action<object, XmlTextWriter, object> writeValueToXml, Func<ObjectCtrlInfo, object> getParameter, Func<ObjectCtrlInfo, XmlNode, object> readParameterFromXml = null, Action<ObjectCtrlInfo, XmlTextWriter, object> writeParameterToXml = null, Func<ObjectCtrlInfo, object, object, object, bool> checkIntegrity = null, bool useOciInHash = true, Func<string, ObjectCtrlInfo, object, string> getFinalName = null, Func<ObjectCtrlInfo, object, bool> shouldShow = null)
		{
			Delegate ib = null;
			if (interpolateBefore != null)
			{
				ib = Delegate.CreateDelegate(TimelineCompatibility._interpolableDelegate, interpolateBefore.Target, interpolateBefore.Method);
			}
			Delegate ia = null;
			if (interpolateAfter != null)
			{
				ia = Delegate.CreateDelegate(TimelineCompatibility._interpolableDelegate, interpolateAfter.Target, interpolateAfter.Method);
			}
			TimelineCompatibility._addInterpolableModelDynamic.Invoke(null, new object[]
			{
				owner, id, name, ib, ia, isCompatibleWithTarget, getValue, readValueFromXml, writeValueToXml, getParameter,
				readParameterFromXml, writeParameterToXml, checkIntegrity, useOciInHash, getFinalName, shouldShow
			});
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000285E File Offset: 0x00000A5E
		public static float EstimateRealDuration()
		{
			if (TimelineCompatibility._estimateRealDuration != null)
			{
				return (float)TimelineCompatibility._estimateRealDuration.Invoke(null, null);
			}
			return TimelineCompatibility._getDuration();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002889 File Offset: 0x00000A89
		public static void RefreshInterpolablesList()
		{
			if (TimelineCompatibility._refreshInterpolablesList != null)
			{
				TimelineCompatibility._refreshInterpolablesList();
			}
		}

		// Token: 0x04000012 RID: 18
		private static Func<float> _getPlaybackTime;

		// Token: 0x04000013 RID: 19
		private static Func<float> _getDuration;

		// Token: 0x04000014 RID: 20
		private static Func<bool> _getIsPlaying;

		// Token: 0x04000015 RID: 21
		private static Action _play;

		// Token: 0x04000016 RID: 22
		private static Action _stop;

		// Token: 0x04000017 RID: 23
		private static MethodInfo _addInterpolableModelStatic;

		// Token: 0x04000018 RID: 24
		private static MethodInfo _addInterpolableModelDynamic;

		// Token: 0x04000019 RID: 25
		private static Action _refreshInterpolablesList;

		// Token: 0x0400001A RID: 26
		private static MethodInfo _estimateRealDuration;

		// Token: 0x0400001B RID: 27
		private static Type _interpolableDelegate;
	}
}
