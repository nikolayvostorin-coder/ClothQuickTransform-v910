using System;
using System.Xml;
using UnityEngine;

namespace ToolBox.Extensions
{
	// Token: 0x02000018 RID: 24
	internal static class XmlExtensions
	{
		// Token: 0x060000AB RID: 171 RVA: 0x00005090 File Offset: 0x00003290
		public static XmlNode FindChildNode(this XmlNode self, string name)
		{
			if (!self.HasChildNodes)
			{
				return null;
			}
			foreach (object obj in self.ChildNodes)
			{
				XmlNode childNode = (XmlNode)obj;
				if (childNode.Name.Equals(name))
				{
					return childNode;
				}
			}
			return null;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00005104 File Offset: 0x00003304
		public static int ReadInt(this XmlNode self, string label)
		{
			return XmlConvert.ToInt32(self.Attributes[label].Value);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000511C File Offset: 0x0000331C
		public static void WriteValue(this XmlTextWriter self, string label, int value)
		{
			self.WriteAttributeString(label, XmlConvert.ToString(value));
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000512B File Offset: 0x0000332B
		public static byte ReadByte(this XmlNode self, string label)
		{
			return XmlConvert.ToByte(self.Attributes[label].Value);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00005143 File Offset: 0x00003343
		public static void WriteValue(this XmlTextWriter self, string label, byte value)
		{
			self.WriteAttributeString(label, XmlConvert.ToString(value));
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00005152 File Offset: 0x00003352
		public static bool ReadBool(this XmlNode self, string label)
		{
			return XmlConvert.ToBoolean(self.Attributes[label].Value);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000516A File Offset: 0x0000336A
		public static void WriteValue(this XmlTextWriter self, string label, bool value)
		{
			self.WriteAttributeString(label, XmlConvert.ToString(value));
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00005179 File Offset: 0x00003379
		public static float ReadFloat(this XmlNode self, string label)
		{
			return XmlConvert.ToSingle(self.Attributes[label].Value);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00005191 File Offset: 0x00003391
		public static void WriteValue(this XmlTextWriter self, string label, float value)
		{
			self.WriteAttributeString(label, XmlConvert.ToString(value));
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000051A0 File Offset: 0x000033A0
		public static Vector2 ReadVector2(this XmlNode self, string prefix)
		{
			return new Vector2(XmlConvert.ToSingle(self.Attributes[prefix + "X"].Value), XmlConvert.ToSingle(self.Attributes[prefix + "Y"].Value));
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000051F2 File Offset: 0x000033F2
		public static void WriteValue(this XmlTextWriter self, string prefix, Vector2 value)
		{
			self.WriteAttributeString(prefix + "X", XmlConvert.ToString(value.x));
			self.WriteAttributeString(prefix + "Y", XmlConvert.ToString(value.y));
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000522C File Offset: 0x0000342C
		public static Vector3 ReadVector3(this XmlNode self, string prefix)
		{
			return new Vector3(XmlConvert.ToSingle(self.Attributes[prefix + "X"].Value), XmlConvert.ToSingle(self.Attributes[prefix + "Y"].Value), XmlConvert.ToSingle(self.Attributes[prefix + "Z"].Value));
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000052A0 File Offset: 0x000034A0
		public static void WriteValue(this XmlTextWriter self, string prefix, Vector3 value)
		{
			self.WriteAttributeString(prefix + "X", XmlConvert.ToString(value.x));
			self.WriteAttributeString(prefix + "Y", XmlConvert.ToString(value.y));
			self.WriteAttributeString(prefix + "Z", XmlConvert.ToString(value.z));
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00005304 File Offset: 0x00003504
		public static Vector4 ReadVector4(this XmlNode self, string prefix)
		{
			return new Vector4(XmlConvert.ToSingle(self.Attributes[prefix + "X"].Value), XmlConvert.ToSingle(self.Attributes[prefix + "Y"].Value), XmlConvert.ToSingle(self.Attributes[prefix + "Z"].Value), XmlConvert.ToSingle(self.Attributes[prefix + "W"].Value));
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005398 File Offset: 0x00003598
		public static void WriteValue(this XmlTextWriter self, string prefix, Vector4 value)
		{
			self.WriteAttributeString(prefix + "X", XmlConvert.ToString(value.x));
			self.WriteAttributeString(prefix + "Y", XmlConvert.ToString(value.y));
			self.WriteAttributeString(prefix + "Z", XmlConvert.ToString(value.z));
			self.WriteAttributeString(prefix + "W", XmlConvert.ToString(value.w));
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00005418 File Offset: 0x00003618
		public static Quaternion ReadQuaternion(this XmlNode self, string prefix)
		{
			return new Quaternion(XmlConvert.ToSingle(self.Attributes[prefix + "X"].Value), XmlConvert.ToSingle(self.Attributes[prefix + "Y"].Value), XmlConvert.ToSingle(self.Attributes[prefix + "Z"].Value), XmlConvert.ToSingle(self.Attributes[prefix + "W"].Value));
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000054AC File Offset: 0x000036AC
		public static void WriteValue(this XmlTextWriter self, string prefix, Quaternion value)
		{
			self.WriteAttributeString(prefix + "X", XmlConvert.ToString(value.x));
			self.WriteAttributeString(prefix + "Y", XmlConvert.ToString(value.y));
			self.WriteAttributeString(prefix + "Z", XmlConvert.ToString(value.z));
			self.WriteAttributeString(prefix + "W", XmlConvert.ToString(value.w));
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000552C File Offset: 0x0000372C
		public static Color ReadColor(this XmlNode self, string prefix)
		{
			return new Color(XmlConvert.ToSingle(self.Attributes[prefix + "R"].Value), XmlConvert.ToSingle(self.Attributes[prefix + "G"].Value), XmlConvert.ToSingle(self.Attributes[prefix + "B"].Value), XmlConvert.ToSingle(self.Attributes[prefix + "A"].Value));
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000055C0 File Offset: 0x000037C0
		public static void WriteValue(this XmlTextWriter self, string prefix, Color value)
		{
			self.WriteAttributeString(prefix + "R", XmlConvert.ToString(value.r));
			self.WriteAttributeString(prefix + "G", XmlConvert.ToString(value.g));
			self.WriteAttributeString(prefix + "B", XmlConvert.ToString(value.b));
			self.WriteAttributeString(prefix + "A", XmlConvert.ToString(value.a));
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000563D File Offset: 0x0000383D
		public static string XmlEscape(string unescaped)
		{
			XmlElement xmlElement = new XmlDocument().CreateElement("root");
			xmlElement.InnerText = unescaped;
			return xmlElement.InnerXml;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000565A File Offset: 0x0000385A
		public static string XmlUnescape(string escaped)
		{
			XmlElement xmlElement = new XmlDocument().CreateElement("root");
			xmlElement.InnerXml = escaped;
			return xmlElement.InnerText;
		}
	}
}
