using System;
using System.Collections.Generic;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Dossier document criteria class
    /// </summary>
    public class DossierDocumentCriteria
    {
        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the last search date.
        /// </summary>
        /// <value>
        /// The last search date.
        /// </value>
        public DateTime? LastSearchDate { get; set; }

        /// <summary>
        /// Gets or sets the minimum sorting priority.
        /// </summary>
        /// <value>
        /// The minimum sorting priority.
        /// </value>
        public int? MinSortingPriority { get; set; }

        /// <summary>
        /// Gets or sets the maximum sorting priority.
        /// </summary>
        /// <value>
        /// The maximum sorting priority.
        /// </value>
        public int? MaxSortingPriority { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is time check.
        /// </summary>
        /// <value>
        /// true if this instance is time check; otherwise, false.
        /// </value>
        public bool IsTimeCheck { get; set; }

        /// <summary>
        /// Gets or sets the document ids.
        /// </summary>
        /// <value>
        /// The document ids.
        /// </value>
        public ICollection<string> DocumentIds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send newsletter call.
        /// </summary>
        /// <value>
        /// true if this instance is send newsletter call; otherwise, false.
        /// </value>
        public bool IsSendNewsletterCall { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is request for catalog documents.
        /// </summary>
        /// <value>
        /// true if this instance is request for catalog documents; otherwise, false.
        /// </value>
        public bool IsRequestForCatalogDocuments { get; set; }

        /// <summary>
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string SortBy { get; set; }
    }
}
