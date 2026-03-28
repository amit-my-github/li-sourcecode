using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for homepage template source manager
    /// </summary>
    public interface IHomepageTemplateSourceManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Adds the homepage template source.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns add event status for homepage template source
        /// </returns>
        string AddHomepageTemplateSource(AddHomepageTemplateSourceRequest requestData);

        /// <summary>
        /// Deletes the homepage template source.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        void DeleteHomepageTemplateSource(DeleteHomepageTemplateSourceRequest requestData);

        /// <summary>
        /// Gets the homepage template source list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return list of Homepage template source 
        /// </returns>
        ICollection<HomepageTemplateSourceListResponse> GetHomepageTemplateSourceList(HomepageTemplateSourceRequest requestData);

        /// <summary>
        /// Determines whether maximum limit to add source on homepage template reached.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns true if max limit to add source reached else false 
        /// </returns>
        bool IsMaxLimitToAddSourceOnHomepageTemplateReached(int homepageTemplateId);
        
        #endregion
    }
}
