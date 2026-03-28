using LI.Data.Entity;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Interface for awareness widget manager.
    /// </summary>
    public interface IAwarenessWidgetManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Checks the maximum limit status for awareness.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return max limit status for awareness
        /// </returns>
        string CheckMaxLimitStatusForAwareness(int userId);

        /// <summary>
        /// Gets the awareness count on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return awareness count
        /// </returns>
        int GetAwarenessCountOnHomepage(int userId);

        /// <summary>
        /// Adds the awareness on homepage.
        /// </summary>
        /// <param name="homepageAwareness">The homepage awareness.</param>
        void AddAwarenessOnHomepage(HomepageAwareness homepageAwareness);

        /// <summary>
        /// Removes the unused unpinned items.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        void RemoveUnusedUnpinnedItems(int userId, int companyId);

        /// <summary>
        /// Adds the unpinned awareness.
        /// </summary>
        /// <param name="homepageAwareness">The homepage awareness.</param>
        /// <param name="isEditAwarenessOnHomepage">if set to <c>true</c> is edit awareness on homepage.</param>
        void AddUnpinnedAwareness(HomepageAwareness homepageAwareness, bool isEditAwarenessOnHomepage);

        /// <summary>
        /// Adds the un pinned awareness on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="awarenessType">Type of the awareness.</param>
        void AddUnpinnedAwarenessOnHomepage(int userId, int awarenessId, string awarenessType);

        /// <summary>
        /// Gets the awareness to add on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns add awareness to homepage response
        /// </returns>
        AddAwarenessToHomepageResponse GetAwarenessToAddOnHomepage(int userId);

        /// <summary>
        /// Gets the awareness for homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns awareness for homepage
        /// </returns>
        ICollection<HomepageAwarenessItem> GetAwarenessForHomepage(int userId, int companyId);

        /// <summary>
        /// Adds the awareness on personal homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string AddAwarenessOnPersonalHomepage(AddAwarenessOnHomepageRequest request);

        /// <summary>
        /// Changes the awareness status on personal homepage.
        /// </summary>
        /// <param name="pinnedUnpinnedAwarenessFromHomepageRequest">The pinned unpinned awareness from homepage request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string ChangeAwarenessStatusOnPersonalHomepage(PinnedUnpinnedAwarenessFromHomepageRequest pinnedUnpinnedAwarenessFromHomepageRequest);

        /// <summary>
        /// Gets the awareness execution details.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alert execution details
        /// </returns>
        AwarenessExecutionDetails GetAwarenessExecutionDetails(int awarenessId, int userId);

        /// <summary>
        /// Gets the filters.
        /// </summary>
        /// <param name="searchInformation">The search information.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns filters
        /// </returns>
        ICollection<string> GetFilters(string searchInformation, int userId);

        /// <summary>
        /// Gets the latest view identifier for alert.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns latest viewid.
        /// </returns>
        string GetLatestViewIdForAlert(int awarenessId, int userId);

        /// <summary>
        /// Determines whether is awareness added  on homepage the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>returns response of is awareness added on home page</returns>
        AddAwarenessOnHomepageResponse CheckAwarenessAddedOnHomepage(AddAwarenessOnHomepageRequest request);

        /// <summary>
        /// Removes the awareness from homepage.
        /// </summary>
        /// <param name="removeAwarenessFromHomepageRequest">The remove awareness from homepage request.</param>
        /// <returns>
        /// Returns status for removing awareness from homepage.
        /// </returns>
        string RemoveAwarenessFromHomepage(RemoveAwarenessFromHomepageRequest removeAwarenessFromHomepageRequest);

        #endregion
    }
}
