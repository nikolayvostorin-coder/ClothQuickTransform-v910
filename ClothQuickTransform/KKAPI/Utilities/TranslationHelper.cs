using System;
using System.Reflection;
using HarmonyLib;

namespace KKAPI.Utilities
{
	// Token: 0x02000003 RID: 3
	public static class TranslationHelper
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x0000216A File Offset: 0x0000036A
		public static bool AutoTranslatorInstalled { get; }

		// Token: 0x06000008 RID: 8 RVA: 0x00002174 File Offset: 0x00000374
		static TranslationHelper()
		{
			Type xua = Type.GetType("XUnity.AutoTranslator.Plugin.Core.ITranslator, XUnity.AutoTranslator.Plugin.Core", false);
			if (xua != null)
			{
				MethodInfo tlM = AccessTools.Method(xua, "TryTranslate", new Type[]
				{
					typeof(string),
					typeof(string).MakeByRefType()
				}, null);
				if (tlM != null)
				{
					object inst = AccessTools.Property(Type.GetType("XUnity.AutoTranslator.Plugin.Core.AutoTranslator, XUnity.AutoTranslator.Plugin.Core"), "Default").GetValue(null, null);
					if (inst != null)
					{
						object[] argarr = new object[2];
						TranslationHelper._tryTranslateCallback = delegate(string s)
						{
							argarr[0] = s;
							argarr[1] = null;
							tlM.Invoke(inst, argarr);
							return argarr[1] as string;
						};
						TranslationHelper.AutoTranslatorInstalled = 1;
						return;
					}
				}
			}
			TranslationHelper._tryTranslateCallback = null;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002237 File Offset: 0x00000437
		public static bool TryTranslate(string untranslatedText, out string translatedText)
		{
			if (string.IsNullOrEmpty(untranslatedText) || TranslationHelper._tryTranslateCallback == null)
			{
				translatedText = null;
				return false;
			}
			translatedText = TranslationHelper._tryTranslateCallback(untranslatedText);
			return translatedText != null;
		}

		// Token: 0x04000003 RID: 3
		private static readonly Func<string, string> _tryTranslateCallback;
	}
}
