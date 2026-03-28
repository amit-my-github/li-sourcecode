using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Iinterface for homepage template source processor
    /// </summary>
    public interface IHomepageTemplateSourceProcessor : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Apply the changes for source.
        /// </summary>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        void ApplyChangesForSource(List<int> userIdList, int homepageTemplateId);

        #endregion
    }
}
