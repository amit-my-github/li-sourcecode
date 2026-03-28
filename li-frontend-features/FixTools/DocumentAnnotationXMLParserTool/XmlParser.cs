using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace DocumentAnnotationXMLParserTool
{
    /// <summary>
    /// XML parser class
    /// </summary>
    public static class XmlParser
    {
        #region Methods

        /// <summary>
        /// Parses the specified XML.
        /// </summary>
        /// <typeparam name="T">Type-specific object</typeparam>
        /// <param name="xml">The XML.</param>
        /// <returns>
        /// Returns parsed data.
        /// </returns>
        public static T Parse<T>(string xml) where T : class
        {
            if (!string.IsNullOrWhiteSpace(xml))
            {
                using (var stream = new MemoryStream())
                {
                    var writer = new StreamWriter(stream);
                    writer.Write(xml);
                    writer.Flush();
                    stream.Position = 0;
                    var reader = XmlReader.Create(stream, new XmlReaderSettings { ConformanceLevel = ConformanceLevel.Document });
                    return new XmlSerializer(typeof(T)).Deserialize(reader) as T;
                }
            }
            return default(T);
        }

        #endregion

    }
}
