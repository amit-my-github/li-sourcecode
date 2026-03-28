using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for the source information provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISourceInformationProvider : IBusinessBase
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
        int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent access code filter.
        /// </summary>
        /// <value>
        /// Returns <c>true</c> if prevent access code filter; otherwise, <c>false</c>.
        /// </value>
        bool PreventAccessCodeFilter { get; set; }

        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        ICollection<string> Sources { get; }

        /// <summary>
        /// Gets or sets the publication title ids.
        /// </summary>
        /// <value>
        /// The publication title ids.
        /// </value>
        ICollection<int> PublicationTitleIds { get; }

        /// <summary>
        /// Gets or sets the filter queries.
        /// </summary>
        /// <value>
        /// The filter queries.
        /// </value>
        ICollection<ISolrQuery> FilterQueries { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the source information by access right check.
        /// </summary>
        /// <returns>
        /// Returns source informations
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        List<SourceItem> GetSourceInformation();

        /// <summary>
        /// Gets the source identifier.
        /// </summary>
        /// <returns>
        /// Returns source identifier
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        int GetSourceId();

        /// <summary>
        /// Gets the source by code or publisher.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns Solr document
        /// </returns>
        SolrDocument GetSourceByCodeOrPublisher(string source, string publisher);

        /// <summary>
        /// Gets the sources by access rights.
        /// </summary>
        /// <param name="sourceAccessRequest">The source access request.</param>
        /// <returns>Returns sources accoridng to access rights.</returns>
        ICollection<string> GetSourcesByAccessRights(SourceAccessRequest sourceAccessRequest);

        #endregion
    }
}