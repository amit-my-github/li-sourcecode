using System.Data;

namespace LibraryBookPurchaseDataMigrationTool
{
    /// <summary>
    /// Application usage log processor interface.
    /// </summary>
    public interface IApplicationUsageLogProcessor
    {
        #region Methods

        /// <summary>
        /// Processes the specified library book purchase details.
        /// </summary>
        /// <param name="libraryBookPurchaseDetails">The library book purchase details.</param>
        /// <param name="fetchedRecords">The fetched records.</param>
        /// <param name="totalRecords">The total records.</param>
        void Process(DataSet libraryBookPurchaseDetails, int fetchedRecords, int totalRecords);

        /// <summary>
        /// Gets or sets a value indicating whether this instance is solr commit.
        /// </summary>
        /// <value>
        ///  true if this instance is solr commit otherwise false.
        /// </value>
        bool IsSolrCommit { get; set; }

        /// <summary>
        /// Gets or sets the invalid licenses.
        /// </summary>
        /// <value>
        /// The invalid licenses.
        /// </value>
        int InvalidLicenses { get; set; }

        #endregion
    }
}
