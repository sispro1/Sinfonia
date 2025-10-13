using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.IO;
using System.Xml.Serialization;

namespace Core.Extensiones
{
    public static class ArchivoMovimientoSerializador
    {
        public static string XmlStringSerialize<T>(this T serialized)
        {
            Type type = typeof(T);
            if (serialized != null && typeof(object) == type)
                type = serialized.GetType();

            using (StringWriter sw = new StringWriter())
            {
                new XmlSerializer(type).Serialize(sw, serialized);
                return sw.ToString();
            }
        }
        public static T XmlStringDeserialize<T>(this XDocument xDoc)
        {
            using (StringReader reader = new StringReader(xDoc.ToString()))
                return (T)new XmlSerializer(typeof(T)).Deserialize(reader);
        }
    }
}
