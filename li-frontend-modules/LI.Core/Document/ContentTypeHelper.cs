using LI.Core.Common.Constants;
using System.Collections.Generic;
using System.Globalization;

namespace LI.Core.Document
{
    /// <summary>
    /// Content type helper class.
    /// </summary>
    public static class ContentTypeHelper
    {
        #region Member variables

        /// <summary>
        /// The extensions
        /// </summary>
        private static readonly Dictionary<string, string> Extensions = new Dictionary<string, string>
        {
            {ContentType.Pdf, ".pdf"},
            {ContentType.Html, ".html"},
            {ContentType.Xml, ".xml"},
            {ContentType.Text, ".txt"},
            {ContentType.Csv, ".csv"},
            {ContentType.Excel2003, ".xls"},
            {ContentType.Excel, ".xlsx"},
            {ContentType.Word2003, ".doc"},
            {ContentType.Word, ".docx"},
            {ContentType.PowerPoint2003, ".ppt"},
            {ContentType.PowerPoint, ".pptx"},
            {ContentType.Rtf, ".rtf"},
            {ContentType.Gif, ".gif"},
            {ContentType.Png, ".png"},
            {ContentType.Jpeg, ".jpeg"},
            {ContentType.Bmp, ".bmp"}
        };

        #endregion

        #region Methods

        /// <summary>
        /// Gets the extension.
        /// </summary>
        /// <param name="contentType">Type of the content.</param>
        /// <returns>
        /// Returns extension
        /// </returns>
        public static string GetExtension(string contentType)
        {
            if (!string.IsNullOrWhiteSpace(contentType) && Extensions.ContainsKey(contentType.ToLower(CultureInfo.CurrentCulture)))
            {
                return Extensions[contentType.ToLower(CultureInfo.CurrentCulture)];
            }
            return string.Empty;
        }

        #endregion

    }
}
