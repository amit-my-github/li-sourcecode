using System.Collections.Generic;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Group class
    /// </summary>
    public class Group
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Group"/> class.
        /// </summary>
        public Group()
        {
            Documents = new List<SolrDocument>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// The groupvalue for this group of documents
        /// </summary>
        /// <value>
        /// The group value.
        /// </value>
        public string GroupValue { get; set; }

        /// <summary>
        /// Returns the number of matching documents that are found for this groupValue
        /// </summary>
        /// <value>
        /// The number found.
        /// </value>
        public int NumberFound { get; set; }

        /// <summary>
        /// The actual documents in the group.
        /// You can control the amount of documents in this collection by using the Limit property of the GroupingParameters
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<SolrDocument> Documents { get; set; }

        #endregion
    }
}
