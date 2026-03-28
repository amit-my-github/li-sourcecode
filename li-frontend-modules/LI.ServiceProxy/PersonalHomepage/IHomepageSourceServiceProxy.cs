using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Source;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Interface for the homepage source service proxy.
    /// </summary>
    public interface IHomepageSourceServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Saves the source on homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string SaveSourceOnHomepage(HomepageSourceRequest requestData);

        /// <summary>
        /// Determines whether is added source on homepage the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>return response of is added source on homepage</returns>
        AddSourceOnHomepageResponse CheckSourcesAddOnHomepage(HomepageSourceRequest requestData);

        /// <summary>
        /// Gets the sources for homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns List of homepage source response
        /// </returns>
        List<HomepageSourceResponse> GetSourcesForHomepage(HomepageSourceListRequest requestData);
        
        /// <summary>
        /// Checks the maximum limit reach to add source on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return status
        /// </returns>
        string CheckMaxLimitReachToAddSourceOnHomepage(int userId);

        /// <summary>
        /// Changes the pinned source status of personal homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        string ChangePinnedSourceStatusOfPersonalHomepage(PinnedUnpinnedSourceFromHomepageRequest requestData);

        /// <summary>
        /// Adds the unpinned source.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        void AddUnpinnedSource(AddUnpinnedSourceRequest requestData);

        /// <summary>
        /// Removes the selected source from homepage.
        /// </summary>
        /// <param name="removeSourceFromHomepage">The remove source from homepage.</param>
        /// <returns>Return status for removing selected source from homepage.</returns>
        string RemoveSelectedSourceFromHomepage(RemoveSourceFromHomepageRequest removeSourceFromHomepage);

        /// <summary>
        /// Updates the last search date.
        /// </summary>
        /// <param name="visitedSourceUpdateRequest">The visited source update request.</param>
        void UpdateLastSearchDate(VisitedSourceUpdateRequest visitedSourceUpdateRequest);

        /// <summary>
        /// Gets the new source documents count.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns newly added documents count
        /// </returns>
        SourceNewDocumentsResponse GetNewSourceDocumentsCount(SourceNewDocumentsRequest request);

        #endregion
    }
}