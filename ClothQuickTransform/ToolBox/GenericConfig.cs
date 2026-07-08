using System;
using System.IO;
using BepInEx;
using BepInEx.Configuration;

namespace ToolBox
{
	// Token: 0x02000006 RID: 6
	public class GenericConfig
	{
		// Token: 0x06000014 RID: 20 RVA: 0x000022E0 File Offset: 0x000004E0
		public GenericConfig(string name, GenericPlugin plugin = null)
		{
			this._name = name;
			if (plugin != null && plugin.Config != null)
			{
				this._configFile = plugin.Config;
				return;
			}
			this._configFile = new ConfigFile(Path.Combine(Paths.ConfigPath, this._name + ".cfg"), true);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002340 File Offset: 0x00000540
		private ConfigEntry<T> GetOrAddEntry<T>(string key, T defaultValue, string description = null)
		{
			ConfigEntry<T> entry;
			if (!this._configFile.TryGetEntry<T>(this._name, key, ref entry))
			{
				if (description == null)
				{
					entry = this._configFile.Bind<T>(this._name, key, defaultValue, new ConfigDescription("", null, new object[] { "Advanced" }));
				}
				else
				{
					entry = this._configFile.Bind<T>(this._name, key, defaultValue, new ConfigDescription(description, null, Array.Empty<object>()));
				}
			}
			return entry;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000023B8 File Offset: 0x000005B8
		private ConfigEntry<T> GetEntry<T>(string key)
		{
			ConfigEntry<T> entry;
			if (this._configFile.TryGetEntry<T>(this._name, key, ref entry))
			{
				return entry;
			}
			return null;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000023DE File Offset: 0x000005DE
		public string AddString(string key, string defaultValue, bool autoSave, string description = null)
		{
			return this.GetOrAddEntry<string>(key, defaultValue, description).Value;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000023EF File Offset: 0x000005EF
		public void SetString(string key, string value)
		{
			this.GetEntry<string>(key).Value = value;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000023FE File Offset: 0x000005FE
		public int AddInt(string key, int defaultValue, bool autoSave, string description = null)
		{
			return this.GetOrAddEntry<int>(key, defaultValue, description).Value;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000240F File Offset: 0x0000060F
		public void SetInt(string key, int value)
		{
			this.GetEntry<int>(key).Value = value;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000241E File Offset: 0x0000061E
		public bool AddBool(string key, bool defaultValue, bool autoSave, string description = null)
		{
			return this.GetOrAddEntry<bool>(key, defaultValue, description).Value;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000242F File Offset: 0x0000062F
		public void SetBool(string key, bool value)
		{
			this.GetEntry<bool>(key).Value = value;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000243E File Offset: 0x0000063E
		public float AddFloat(string key, float defaultValue, bool autoSave, string description = null)
		{
			return this.GetOrAddEntry<float>(key, defaultValue, description).Value;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000244F File Offset: 0x0000064F
		public void SetFloat(string key, float value)
		{
			this.GetEntry<float>(key).Value = value;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000245E File Offset: 0x0000065E
		public void Save()
		{
			this._configFile.Save();
		}

		// Token: 0x0400000B RID: 11
		private readonly string _name;

		// Token: 0x0400000C RID: 12
		private readonly ConfigFile _configFile;
	}
}
