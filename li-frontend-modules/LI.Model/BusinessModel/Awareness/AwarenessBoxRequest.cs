using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Awareness box request class
    /// </summary>
    public class AwarenessBoxRequest
    {
       #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public List<string> Source { get; set; }

        /// <summary>
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string SortBy { get; set; }

        /// <summary>
        /// Gets or sets the maximum result threshold.
        /// </summary>
        /// <value>
        /// The maximum result threshold.
        /// </value>
        public int MaxResultThreshold { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is collection.
        /// </summary>
        /// <value>
        /// true instance determine that it is a collection dossier otherwise not
        /// </value>
        public bool IsCollection { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is catalog request.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is catalog request; otherwise, <c>false</c>.
        /// </value>
        public bool IsCatalogRequest { get; set; }

        #endregion
    }
}