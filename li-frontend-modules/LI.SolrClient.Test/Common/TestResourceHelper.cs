using System.IO;
using System.Reflection;
using System.Text;

namespace LI.SolrClient.Test.Common
{
    /// <summary>
    /// Test resource helper class
    /// </summary>
    public static class TestResourceHelper
    {
        /// <summary>
        /// Gets the data.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns data
        /// </returns>
        public static string GetData(string fileName)
        {
            Stream stream = null;
            var fileData = string.Empty;
            try
            {
                stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("LI.SolrClient.Test.TestResources." + fileName);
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
                if (stream != null)
                    stream.Close();
            }
            return fileData;
        }
    }
}
