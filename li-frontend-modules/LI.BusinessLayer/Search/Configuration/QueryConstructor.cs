using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Configuration
{
    /// <summary>
    /// Query constructor class
    /// </summary>
    public class QueryConstructor
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryConstructor"/> class.
        /// </summary>
        public QueryConstructor()
        {
            QueryParameters = new List<KeyValuePair<string, string>>();
            HighlightParameters = new List<KeyValuePair<string, string>>();
            SpellcheckParameters = new List<KeyValuePair<string, string>>();
            MoreLikeThisParameters = new List<KeyValuePair<string, string>>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public string Query { get; set; }

        /// <summary>
        /// Gets the query parameters.
        /// </summary>
        /// <value>
        /// The query parameters.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public ICollection<KeyValuePair<string, string>> QueryParameters { get; private set; }

        /// <summary>
        /// Gets the highlight parameters.
        /// </summary>
        /// <value>
        /// The highlight parameters.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public ICollection<KeyValuePair<string, string>> HighlightParameters { get; private set; }

        /// <summary>
        /// Gets the spell check parameters.
        /// </summary>
        /// <value>
        /// The spell check parameters.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public ICollection<KeyValuePair<string, string>> SpellcheckParameters { get; private set; }

        /// <summary>
        /// Gets the more like this parameters.
        /// </summary>
        /// <value>
        /// The more like this parameters.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public ICollection<KeyValuePair<string, string>> MoreLikeThisParameters { get; private set; }

        #endregion
    }
}
