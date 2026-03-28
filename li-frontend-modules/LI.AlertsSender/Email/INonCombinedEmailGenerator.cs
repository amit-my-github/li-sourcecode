using LI.AlertsSender.Common;
using System.Collections.Generic;

namespace LI.AlertsSender.Email
{
    /// <summary>
    /// Interface for the construct non combined email.
    /// </summary>
    public interface INonCombinedEmailGenerator
    {
        #region Methods

        /// <summary>
        /// Constructs the HTML from documents.
        /// </summary>
        /// <param name="nonCombinedPara">The non combined para.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// construct html content based of search result documents
        /// </returns>
        Dictionary<string, string> ConstructHtmlFromDocuments(EmailBuilderParameters nonCombinedPara, string cultureCode);

        #endregion
    }
}

