using System.IO;
using System.Reflection;
using System.Text;
using System.Xml.Linq;

namespace LI.BusinessLayer.Test.Common
{
    /// <summary>
    /// Test resource helper class
    /// </summary>
    public static class TestResourceHelper
    {
        #region Methods

        /// <summary>
        /// Gets the data.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns file data
        /// </returns>
        public static XDocument GetData(string fileName)
        {
            XDocument configData = null;
            Stream stream = null;
            try
            {
                stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("LI.BusinessLayer.Test.TestResources.Config." + fileName);
                if (stream != null)
                {
                    configData = XDocument.Load(stream);
                }
            }
            finally
            {
                if (stream != null)
                    stream.Close();
            }
            return configData;
        }
        
        /// <summary>
        /// Gets the text search auto complete suggestion data.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns JSON string.
        /// </returns>
        public static string GetFileData(string fileName)
        {
            Stream stream = null;
            var fileData = string.Empty;
            try
            {
                stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("LI.BusinessLayer.Test.TestResources." + fileName);
                if (stream != null)
                {
                    using (var sr = new StreamReader(stream, Encoding.GetEncoding("utf-8")))
                    {
                        stream = null;
                        fileData = sr.ReadToEnd();
                    }
                }
            }
            finally
            {
                stream?.Close();
            }
            return fileData;
        }
        
        #endregion
    }
}
