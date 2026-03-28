using LI.Model.BusinessModel.Awareness;
using System.Collections.Generic;

namespace LI.AlertsSelector
{
    /// <summary>
    /// Interface for the awareness box manger.
    /// </summary>
    public interface IAwarenessBoxManager
    {
        #region Methods

        /// <summary>
        /// Updates the specified alert information.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="resultDocuments">The documents.</param>
        /// <param name="source">The source.</param>
        /// <param name="siteCode">The site code.</param>
        /// <param name="isCollection">if set to <c>true</c> is collection.</param>
        void Update(Alert alertInfo, ICollection<Model.BusinessModel.SearchV2.Document> resultDocuments, string source, string siteCode, bool isCollection);

        #endregion
    }
}