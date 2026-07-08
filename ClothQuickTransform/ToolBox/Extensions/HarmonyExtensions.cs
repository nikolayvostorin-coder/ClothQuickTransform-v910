using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;

namespace ToolBox.Extensions
{
	// Token: 0x0200000E RID: 14
	internal static class HarmonyExtensions
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00002C27 File Offset: 0x00000E27
		public static Harmony CreateInstance(string guid)
		{
			return new Harmony(guid);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002C30 File Offset: 0x00000E30
		public static IEnumerable<CodeInstruction> ReplaceCodePattern(IEnumerable<CodeInstruction> instructions, IList<HarmonyExtensions.Replacement> replacements)
		{
			List<CodeInstruction> codeInstructions = instructions.ToList<CodeInstruction>();
			foreach (HarmonyExtensions.Replacement replacement in replacements)
			{
				for (int i = 0; i < codeInstructions.Count; i++)
				{
					int j = 0;
					while (j < replacement.pattern.Length && i + j < codeInstructions.Count && HarmonyExtensions.CompareCodeInstructions(codeInstructions[i + j], replacement.pattern[j]))
					{
						j++;
					}
					if (j == replacement.pattern.Length)
					{
						for (int k = 0; k < replacement.replacer.Length; k++)
						{
							int finalIndex = i + k;
							codeInstructions[finalIndex].opcode = replacement.replacer[k].opcode;
							codeInstructions[finalIndex].operand = replacement.replacer[k].operand;
						}
						i += replacement.replacer.Length;
					}
				}
			}
			return codeInstructions;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002D40 File Offset: 0x00000F40
		private static bool CompareCodeInstructions(CodeInstruction first, CodeInstruction second)
		{
			return first.opcode == second.opcode && first.operand == second.operand;
		}

		// Token: 0x0200001F RID: 31
		public class Replacement
		{
			// Token: 0x04000061 RID: 97
			public CodeInstruction[] pattern;

			// Token: 0x04000062 RID: 98
			public CodeInstruction[] replacer;
		}
	}
}
