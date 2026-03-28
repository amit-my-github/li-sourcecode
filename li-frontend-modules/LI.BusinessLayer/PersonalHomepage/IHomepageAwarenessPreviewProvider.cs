using LI.Model.BusinessModel.PersonalHomepage;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Homepage awareness preive provide interface
    /// </summary>
    public interface IHomepageAwarenessPreviewProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns> 
        /// Returns homepage awareness preview
        /// </returns>
        HomepageAwarenessPreview GetPreview(int alertId, int userId);
    }
}
