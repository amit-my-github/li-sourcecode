using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Search;
using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.TextSearch
{
    /// <summary>
    ///  Logger interface.
    /// </summary>
    public interface ILogger : IBusinessBase
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the name of the application.
        /// </summary>
        /// <value>
        /// The name of the application.
        /// </value>
        string ApplicationName { get; set; }

        /// <summary>
        /// Gets or sets the search action.
        /// </summary>
        /// <value>
        /// The search action.
        /// </value>
        string SearchAction { get; set; }
        
        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        string SearchType { get; set; }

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
        /// Gets or sets the navigation filters.
        /// </summary>
        /// <value>
        /// The navigation filters.
        /// </value>
        ICollection<string> NavigationFilters { get; }

        /// <summary>
        /// Gets or sets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        AppUserDTO UserData { get; set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        int TotalResult { get; set; }

        /// <summary>
        /// Gets or sets the advance search.
        /// </summary>
        /// <value>
        /// The advance search.
        /// </value>
        AdvanceSearch AdvanceSearch { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        string DocumentId { get; set; }
        
        /// <summary>
        /// Gets or sets the name of the special feature.
        /// </summary>
        /// <value>
        /// The name of the special feature.
        /// </value>
        string SpecialFeatureName { get; set; }

        /// <summary>
        /// Gets or sets the response time.
        /// </summary>
        /// <value>
        /// The response time.
        /// </value>
        int? ResponseTime { get; set; }

        /// <summary>
        /// Gets or sets the search request identifier.
        /// </summary>
        /// <value>
        /// The search request identifier.
        /// </value>
        string SearchRequestId { get; set; }

        /// <summary>
        /// Gets or sets the automatic click response time.
        /// </summary>
        /// <value>
        /// The automatic click response time.
        /// </value>
        int? AutoClickResponseTime { get; set; }

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        ICollection<string> LawAreas { get; }

        /// <summary>
        /// Gets or sets the similar case search.
        /// </summary>
        /// <value>
        /// The similar case search.
        /// </value>
        SimilarCaseSearch SimilarCaseSearch { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Logs the usage.
        /// </summary>
        void LogUsage();
        
        /// <summary>
        /// Logs the response.
        /// </summary>
        /// <param name="result">The result.</param>
        void LogResponse(SolrResult result);
        
        #endregion
    }
}
