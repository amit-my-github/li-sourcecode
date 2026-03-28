using System.Xml.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Class for pre-selection profile data xml.
    /// </summary>
    public static class PastPreSelectionProfileDataXml
    {
        #region Methods

        /// <summary>
        /// Generates the past pre-selection profile data XML.
        /// </summary>
        /// <param name="metaFilterData">The meta filter data.</param>
        /// <param name="textFilterData">The text filter data.</param>
        /// <returns>Returns xml for preselection profile data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static string Generate(string metaFilterData, string textFilterData)
        {
            var profileXml = string.Empty;
            if (!string.IsNullOrWhiteSpace(metaFilterData) || !string.IsNullOrWhiteSpace(textFilterData))
            {
                var preselectionProfileDataNode = new XElement("PreselectionProfileData");
                if (!string.IsNullOrWhiteSpace(metaFilterData))
                {
                    preselectionProfileDataNode.Add(new XElement("MetaFilterData", new XCData(metaFilterData)));
                }
                if (!string.IsNullOrWhiteSpace(textFilterData))
                {
                    preselectionProfileDataNode.Add(new XElement("TextFilterData", new XCData(textFilterData)));
                }
                profileXml = preselectionProfileDataNode.ToString(SaveOptions.DisableFormatting);
            }
            return profileXml;
        }

        #endregion

    }
}
