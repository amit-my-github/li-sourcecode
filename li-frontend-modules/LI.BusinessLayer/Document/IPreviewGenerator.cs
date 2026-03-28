using LI.Model.BusinessModel.Documents;
using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the preview generator.
    /// </summary>
    public interface IPreviewGenerator : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the meta fields.
        /// </summary>
        /// <value>
        /// The meta fields.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        ICollection<KeyValuePair<string, string>> MetaFields { get; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        int UserId { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        long? DossierId { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is group document call.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is group document call; otherwise, <c>false</c>.
        /// </value>
        bool IsGroupDocumentCall { get; set; }

        /// <summary>
        /// Gets or sets the type of the document group.
        /// </summary>
        /// <value>
        /// The type of the document group.
        /// </value>
        string DocumentGroupType { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Generates the specified document.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <returns>Returns preview data</returns>
        PreviewResponse Generate(SolrDocument document);

        #endregion
    }
}
