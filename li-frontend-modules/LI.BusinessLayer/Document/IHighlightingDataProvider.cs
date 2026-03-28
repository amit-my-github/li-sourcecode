using LI.Model.BusinessModel.Documents;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the highlighting data provider.
    /// </summary>
    public interface IHighlightingDataProvider : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether boolean wildcard search.
        /// </summary>
        /// <value>
        /// true indicate wildcard search otherwise not.
        /// </value>
        bool BooleanWildcardSearch { get; set; }

        /// <summary>
        /// Gets or sets the document ids.
        /// </summary>
        /// <value>
        /// The document ids.
        /// </value>
        ICollection<string> DocumentIds { get; set; }

        /// <summary>
        /// Gets or sets the excluded filters.
        /// </summary>
        /// <value>
        /// The excluded filters.
        /// </value>
        ICollection<string> ExcludedFilters { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Executes this instance.
        /// </summary>
        /// <returns>
        /// Returns highlighted data
        /// </returns>
        ICollection<DocumentSnippet> Execute();

        /// <summary>
        /// Gets the snippets.
        /// </summary>
        /// <returns>
        /// Returns collection of document snippets
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<DocumentSnippet> GetSnippets();

        /// <summary>
        /// Gets the document snippets.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns documentSnippets
        /// </returns>
        ICollection<DocumentSnippet> GetDocumentSnippets(DocumentSnippetsRequest request);

        /// <summary>
        /// Checks the eligibility for highlighting document.
        /// </summary>
        /// <param name="documentUrl">The document URL.</param>
        /// <returns>Return true, if eligible highlight for document else return, false  </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        bool CheckEligibilityForHighlightingDocument(Uri documentUrl);

        #endregion
    }
}