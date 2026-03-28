using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using System;
using static System.FormattableString;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier note display property provider class
    /// </summary>
    public class DossierNoteDisplayPropertyProvider : BusinessBase, IDossierNoteDisplayPropertyProvider
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the DossierNoteDisplayPropertyProvider class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public DossierNoteDisplayPropertyProvider(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the dossier note sub title.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="dateUpdated">The date updated.</param>
        /// <param name="checkForMaxLength">Is required to check maximum length for dossier note subtitle.</param>
        /// <returns>
        /// Returns dossier note subtitle
        /// </returns>
        public string GetDossierNoteSubtitle(string text, DateTime dateUpdated, bool checkForMaxLength)
        {
            var subTitleText = text.RemoveHtml();
            subTitleText = !string.IsNullOrWhiteSpace(subTitleText) ? subTitleText : string.Empty;
            if (dateUpdated != DateTime.MinValue)
            {
                subTitleText = CultureHelper.GetShortDate(UiCultureCode, dateUpdated) + (!string.IsNullOrWhiteSpace(subTitleText) ? " - " + subTitleText : string.Empty);
            }
            if (checkForMaxLength)
            {
                var maxLength = ConfigurationParameter.DossierNoteSubtitleMaxLength;
                subTitleText = subTitleText.Length > maxLength ? subTitleText.Substring(0, maxLength) + " " + TextSymbol.MoreDots : subTitleText;
            }
            return DossierNoteField.DossierNoteTitleTextPrefix + subTitleText;
        }

        /// <summary>
        /// Gets the dossier note summary.
        /// </summary>
        /// <param name="summary">The summary.</param>
        /// <param name="dateUpdated">The date updated.</param>
        /// <param name="checkForMaxLength">Is required to check maximum length for dossier note summary.</param>
        /// <returns>
        /// Returns dossier note summary.
        /// </returns>
        public string GetDossierNoteSummary(string summary, DateTime dateUpdated, bool checkForMaxLength)
        {
            summary = !string.IsNullOrWhiteSpace(summary) ? summary : string.Empty;
            if (dateUpdated != DateTime.MinValue)
            {
                summary = Invariant($"{CultureHelper.GetShortDate(UiCultureCode, dateUpdated)} - {(!string.IsNullOrWhiteSpace(summary) ? summary : string.Empty)}");
            }

            if (!checkForMaxLength) return summary;
            const int maxLength = ConfigurationParameter.DossierNoteSubtitleMaxLength;
            summary = summary.Length > maxLength ? summary.Substring(0, maxLength) + " " + TextSymbol.MoreDots : summary;
            return summary;
        }

        #endregion
    }
}
