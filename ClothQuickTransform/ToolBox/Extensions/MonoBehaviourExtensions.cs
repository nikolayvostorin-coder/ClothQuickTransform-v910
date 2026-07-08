using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ToolBox.Extensions
{
	// Token: 0x02000010 RID: 16
	internal static class MonoBehaviourExtensions
	{
		// Token: 0x06000069 RID: 105 RVA: 0x00003F6B File Offset: 0x0000216B
		public static Coroutine ExecuteDelayed(this MonoBehaviour self, Action action, int frameCount = 1)
		{
			return self.StartCoroutine(MonoBehaviourExtensions.ExecuteDelayed_Routine(action, frameCount));
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003F7A File Offset: 0x0000217A
		public static Coroutine ExecuteDelayed2(this MonoBehaviour self, Action action, int frameCount = 1)
		{
			return self.StartCoroutine(MonoBehaviourExtensions.ExecuteDelayed_Routine(action, frameCount));
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003F89 File Offset: 0x00002189
		private static IEnumerator ExecuteDelayed_Routine(Action action, int frameCount = 1)
		{
			int num;
			for (int i = 0; i < frameCount; i = num + 1)
			{
				yield return null;
				num = i;
			}
			action();
			yield break;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003F9F File Offset: 0x0000219F
		public static Coroutine ExecuteDelayed(this MonoBehaviour self, Action action, float delay, bool timeScaled = true)
		{
			return self.StartCoroutine(MonoBehaviourExtensions.ExecuteDelayed_Routine(action, delay, timeScaled));
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003FAF File Offset: 0x000021AF
		private static IEnumerator ExecuteDelayed_Routine(Action action, float delay, bool timeScaled)
		{
			if (timeScaled)
			{
				yield return new WaitForSeconds(delay);
			}
			else
			{
				yield return new global::WaitForSecondsRealtime(delay);
			}
			action();
			yield break;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003FCC File Offset: 0x000021CC
		public static Coroutine ExecuteDelayedFixed(this MonoBehaviour self, Action action, int waitCount = 1)
		{
			return self.StartCoroutine(MonoBehaviourExtensions.ExecuteDelayedFixed_Routine(action, waitCount));
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003FDB File Offset: 0x000021DB
		private static IEnumerator ExecuteDelayedFixed_Routine(Action action, int waitCount)
		{
			int num;
			for (int i = 0; i < waitCount; i = num + 1)
			{
				yield return new WaitForFixedUpdate();
				num = i;
			}
			action();
			yield break;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003FF1 File Offset: 0x000021F1
		public static Coroutine ExecuteDelayed(this MonoBehaviour self, Func<bool> waitUntil, Action action)
		{
			return self.StartCoroutine(MonoBehaviourExtensions.ExecuteDelayed_Routine(waitUntil, action));
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00004000 File Offset: 0x00002200
		private static IEnumerator ExecuteDelayed_Routine(Func<bool> waitUntil, Action action)
		{
			yield return new WaitUntil(waitUntil);
			action();
			yield break;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004016 File Offset: 0x00002216
		public static void QueueAction(this MonoBehaviour self, Action action)
		{
			MonoBehaviourExtensions._queuedActions.AddFirst(action);
			if (MonoBehaviourExtensions._queueingCoroutine == null)
			{
				MonoBehaviourExtensions._queueingCoroutine = self.StartCoroutine(MonoBehaviourExtensions.QueueAction_Routine());
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000403B File Offset: 0x0000223B
		private static IEnumerator QueueAction_Routine()
		{
			while (MonoBehaviourExtensions._queuedActions.Count != 0)
			{
				yield return null;
				try
				{
					Action value = MonoBehaviourExtensions._queuedActions.Last.Value;
					if (value != null)
					{
						value();
					}
					MonoBehaviourExtensions._queuedActions.RemoveLast();
				}
				catch (Exception)
				{
				}
			}
			MonoBehaviourExtensions._queueingCoroutine = null;
			yield break;
		}

		// Token: 0x04000024 RID: 36
		private static readonly LinkedList<Action> _queuedActions = new LinkedList<Action>();

		// Token: 0x04000025 RID: 37
		private static Coroutine _queueingCoroutine;
	}
}
