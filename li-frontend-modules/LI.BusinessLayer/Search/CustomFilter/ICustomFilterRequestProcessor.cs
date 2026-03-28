using LI.Model.BusinessModel.Search;
using LI.SolrClient.Query;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.CustomFilter
{
    /// <summary>
    /// Interface for the custom filter request processor.
    /// </summary>
    public interface ICustomFilterRequestProcessor : IBusinessBase
    {
        #region Properties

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
        /// Gets or sets the key prefix.
        /// </summary>
        /// <value>
        /// The key prefix.
        /// </value>
        string KeyPrefix { get; set; }

        /// <summary>
        /// Gets or sets the filter query.
        /// </summary>
        /// <value>
        /// The filter query.
        /// </value>
        ISolrQuery FilterQuery { get; set; }

        /// <summary>
        /// Gets or sets the applied custom filters.
        /// </summary>
        /// <value>
        /// The applied custom filters.
        /// </value>
        ICollection<CustomFilterDetail> AppliedCustomFilters { get; }

        /// <summary>
        /// Gets or sets the query fields.
        /// </summary>
        /// <value>
        /// The query fields.
        /// </value>
        ICollection<string> QueryFields { get; }

        /// <summary>
        /// Gets the query parameters.
        /// </summary>
        /// <value>
        /// The query parameters.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        ICollection<KeyValuePair<string, string>> QueryParameters { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Processes this instance.
        /// </summary>
        /// <param name="customFilterIds">The custom filter ids.</param>
        void Process(ICollection<int> customFilterIds);

        /// <summary>
        /// Processes the specified past profile data.
        /// </summary>
        /// <param name="pastProfileData">The past profile data.</param>
        /// <param name="isExternalCustomFilterUsed">if set to <c>true</c> if external custom filter used.</param>
        void Process(string pastProfileData, bool isExternalCustomFilterUsed);

        /// <summary>
        /// Gets the advance filter query.
        /// </summary>
        /// <param name="advanceFilters">The advance filters.</param>
        /// <returns>Returns solr query</returns>
        ISolrQuery GetAdvanceFilterQuery(ICollection<AdvanceFilter> advanceFilters);

        #endregion
    }
}