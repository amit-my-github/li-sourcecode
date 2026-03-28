using LI.Data.Entity;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Source;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Interface for source widget manager.
    /// </summary>
    public interface ISourceWidgetManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Checks the maximum limit status to add source on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return max limit status
        /// </returns>
        string CheckMaxLimitStatusToAddSourceOnHomepage(int userId);

        /// <summary>
        /// Determines whether source already exist with the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceIds">The source identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Return true if source exist else return false
        /// </returns>
        ICollection<int> CheckSourcesAlreadyExist(int userId, ICollection<int> sourceIds, int siteId);

        /// <summary>
        /// Determines whether is added source on homepage the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>returns response of Is added sources on home page response</returns>
        AddSourceOnHomepageResponse CheckSourcesAddOnHomepage(HomepageSourceRequest request);

        /// <summary>
        /// Adds the source on homepage.
        /// </summary>
        /// <param name="sourceData">The source data.</param>
        void AddSourceOnHomepage(HomepageBronnen sourceData);

        /// <summary>
        /// Gets the added source on homepage count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Return source count which are added to personal home page
        /// </returns>
        int GetAddedSourceOnHomepageCount(int userId, int siteId);

        /// <summary>
        /// Gets the sources added on homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns sources added on homepage
        /// </returns>
        ICollection<HomepageSourceResponse> GetHomepageSources(HomepageSourceListRequest requestData);

        /// <summary>
        /// Changes the pinned source status of personal homepage.
        /// </summary>
        /// <param name="homepageSourceChangePinnedRequest">The pinned unpinned source from homepage request.</param>
        /// <returns>Returns the status of action.</returns>
        string ChangePinnedSourceStatusOfPersonalHomepage(PinnedUnpinnedSourceFromHomepageRequest homepageSourceChangePinnedRequest);
        
        /// <summary>
        /// Adds the un pinned source.
        /// </summary>
        /// <param name="sourceData">The source data.</param>
        void AddUnpinnedSource(HomepageBronnen sourceData);

        /// <summary>
        /// Adds the unpinned source on homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        void AddUnpinnedSourceOnHomepage(AddUnpinnedSourceRequest request);

        /// <summary>
        /// Saves the source on homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status for save source on homepage
        /// </returns>
        string SaveSourceOnHomepage(HomepageSourceRequest request);

        /// <summary>
        /// Removes the selected source from homepage.
        /// </summary>
        /// <param name="removeSourceFromHomepageRequest">The remove source from homepage request.</param>
        /// <returns>Returns status for removing selected source from homepage.</returns>
        string RemoveSelectedSourceFromHomepage(RemoveSourceFromHomepageRequest removeSourceFromHomepageRequest);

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
        /// Returns newly added source documents.
        /// </returns>
        SourceNewDocumentsResponse GetNewSourceDocumentsCount(SourceNewDocumentsRequest request);

        #endregion
    }
}
