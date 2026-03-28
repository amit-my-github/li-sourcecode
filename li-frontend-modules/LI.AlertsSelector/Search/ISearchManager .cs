using LI.Model.BusinessModel.Awareness;

namespace LI.AlertsSelector.Search
{
    /// <summary>
    /// Interface for the search manger.
    /// </summary>
    public interface ISearchManager
    {
        #region Property

        /// <summary>
        /// Gets or sets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        Alert AlertInfo { get; set; }

        /// <summary>
        /// Gets or sets the sub site code.
        /// </summary>
        /// <value>
        /// The sub site code.
        /// </value>
        string SubSiteCode { get; set; }
        
        /// <summary>
        /// Gets or sets the search request.
        /// </summary>
        /// <value>
        /// The search request.
        /// </value>
        Model.BusinessModel.SearchV2.SearchRequest SearchRequest { get; set; }
        
        #endregion

        #region Methods

        /// <summary>
        /// Process specified alerts.
        /// </summary>
        void Process();

        #endregion
    }
}