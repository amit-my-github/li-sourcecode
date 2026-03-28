using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Interface for homepage knowhow service proxy.
    /// </summary>
    public interface IHomepageKnowhowServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the user knowhow filters.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns knowhow filters</returns>
        ICollection<HomepageKnowhowFilterGroup> GetUserKnowhowFilters(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest);

        /// <summary>
        /// Gets the knowhow filters.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns knowhow filters</returns>
        ICollection<KnowhowNavigationGroup> GetKnowhowFilters(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest);

        /// <summary>
        /// Saves the filter.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns status of saving filter.</returns>
        string SaveFilter(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest);

        /// <summary>
        /// Gets the newly added document count.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns total number of newly added document count.</returns>
        KnowhowFilterNewDocumentsResponse GetNewlyAddedDocumentCount(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest);

        /// <summary>
        /// Deletes the filter.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns status after deleting the filter.</returns>
        bool DeleteFilter(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest);

        /// <summary>
        /// Updates the visited date.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns status after updating visited date.</returns>
        bool UpdateVisitedDate(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest);

        /// <summary>
        /// Gets the total document count by filter.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns total number of documents by filter.</returns>
        int? GetTotalDocumentCountByFilter(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest);

        #endregion
    }
}