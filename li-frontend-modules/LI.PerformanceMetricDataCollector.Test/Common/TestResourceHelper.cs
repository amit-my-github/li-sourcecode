using System.IO;
using System.Reflection;
using System.Text;

namespace LI.PerformanceMetricDataCollector.Test.Common
{
    /// <summary>
    /// Test resource helper class
    /// </summary>
    public static class TestResourceHelper
    {
        #region Methods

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
                stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("LI.PerformanceMetricDataCollector.Test.TestResources." + fileName);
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
