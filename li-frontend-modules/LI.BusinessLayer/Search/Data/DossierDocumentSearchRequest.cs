using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Dossier document search request class.
    /// </summary>
    public class DossierDocumentSearchRequest
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierDocumentSearchRequest"/> class.
        /// </summary>
        public DossierDocumentSearchRequest()
        {
            Filters= new List<string>();
            Documents = new List<Model.BusinessModel.SearchV2.Document>();
            DocumentFilter = new List<string>();
            IncludedTags = new List<ICollection<long>>();
            ExcludedTags = new List<long>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is export dossier call.
        /// </summary>
        /// <value>
        /// True, if this instance is export dossier call; otherwise, false.
        /// </value>
        public bool IsExportDossierCall { get; set; }

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<string> Filters { get; private set; }

        /// <summary>
        /// Gets or sets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        public ICollection<Model.BusinessModel.SearchV2.Document> Documents { get; private set; }

        /// <summary>
        /// Gets or sets the last search date.
        /// </summary>
        /// <value>
        /// The last search date.
        /// </value>
        public DateTime? LastSearchDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is time check.
        /// </summary>
        /// <value>
        /// True, if time check required otherwise, False.
        /// </value>
        public bool IsTimeCheck { get; set; }

        /// <summary>
        /// Gets or sets the document filter.
        /// </summary>
        /// <value>
        /// The document filter.
        /// </value>
        public ICollection<string> DocumentFilter { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is replay alert call.
        /// </summary>
        /// <value>
        /// True, if this instance is replay alert call; otherwise, false.
        /// </value>
        public bool IsReplayAlertCall { get; set; }

        /// <summary>
        /// Gets or sets the included tags.
        /// </summary>
        /// <value>
        /// The included tags.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public ICollection<ICollection<long>> IncludedTags { get; private set; }

        /// <summary>
        /// Gets the excluded tags.
        /// </summary>
        /// <value>
        /// The excluded tags.
        /// </value>
        public ICollection<long> ExcludedTags { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is alert executor call.
        /// </summary>
        /// <value>
        /// True, if this instance is alert executor call; otherwise, false.
        /// </value>
        public bool IsAlertExecutorCall { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send newsletter call.
        /// </summary>
        /// <value>
        /// True, if this instance is send newsletter call; otherwise, false.
        /// </value>
        public bool IsSendNewsletterCall { get; set; }

        /// <summary>
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string SortBy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is export sub dossier call.
        /// </summary>
        /// <value>
        /// If this instance is export sub dossier call; otherwise,false.
        /// </value>
        public bool IsExportSubDossierCall { get; set; }
        
        /// <summary>
        /// Gets or sets the is alert selector call.
        /// </summary>
        /// <value>
        /// The is alert selector call.
        /// </value>
        public bool IsAlertSelectorCall { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is request for catalog documents.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is request for catalog documents; otherwise, <c>false</c>.
        /// </value>
        public bool IsRequestForCatalogDocuments { get; set; }

        #endregion
    }
}