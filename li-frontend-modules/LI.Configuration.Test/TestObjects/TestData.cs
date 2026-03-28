using System.Collections.Generic;
using System.Xml.Linq;

namespace LI.Configuration.Test.TestObjects
{
    /// <summary>
    /// Test data class
    /// </summary>
    public static class TestData
    {
        #region Methods

        /// <summary>
        /// Gets the website directories.
        /// </summary><returns>
        /// Returns String)
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<string> GetWebsiteDirectories()
        {
            var list = new List<string> {"TI"};
            return list;
        }

        /// <summary>
        /// Gets the config document.
        /// </summary>
        /// <returns>
        /// Returns X document
        /// </returns>

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static XDocument GetConfigDocument()
        {
            XDocument xmlDoc;
            using (System.IO.Stream stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("LI.Configuration.Test.TestObjects.Config.xml"))
            {
                xmlDoc = XDocument.Load(stream);
            }      
            return xmlDoc;
        }

        /// <summary>
        /// Gets the TI config document.
        /// </summary>
        /// <returns>
        /// Returns X document
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static XDocument GetTIConfigDocument()
        {
            XDocument xmlDoc;
            using (System.IO.Stream stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("LI.Configuration.Test.TestObjects.Config_TI.xml"))
            {
                xmlDoc = XDocument.Load(stream);
            }
            return xmlDoc;
        }
        /// <summary>
        /// Gets the placeholder document.
        /// </summary>
        /// <returns>
        /// Returns X document
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static XDocument GetPlaceholderDocument()
        {
            XDocument xmlDoc;
            using (System.IO.Stream stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("LI.Configuration.Test.TestObjects.Placeholder.xml"))
            {
                xmlDoc = XDocument.Load(stream);
            }
            return xmlDoc;
        }

        #endregion
    }
}
