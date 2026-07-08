using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml;

namespace ToolBox
{
	// Token: 0x0200000A RID: 10
	public class TranslationDictionary<T> where T : struct, IConvertible
	{
		// Token: 0x06000038 RID: 56 RVA: 0x000028A4 File Offset: 0x00000AA4
		public TranslationDictionary(string resourceDictionary)
		{
			if (!typeof(T).IsEnum)
			{
				throw new ArgumentException("T must be an enumerated type");
			}
			using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceDictionary))
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(stream);
				Type enumType = typeof(T);
				foreach (object obj in xmlDocument.FirstChild)
				{
					XmlNode node = (XmlNode)obj;
					try
					{
						if (node.Name == "string")
						{
							string key = node.Attributes["key"].Value;
							string value = node.Attributes["value"].Value;
							T e = (T)((object)Enum.Parse(enumType, key));
							this._strings.Add(e, value);
						}
					}
					catch (Exception)
					{
					}
				}
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000029D0 File Offset: 0x00000BD0
		public string GetString(T key)
		{
			string res;
			if (!this._strings.TryGetValue(key, out res))
			{
				res = "";
			}
			return res;
		}

		// Token: 0x0400001C RID: 28
		private readonly Dictionary<T, string> _strings = new Dictionary<T, string>();
	}
}
