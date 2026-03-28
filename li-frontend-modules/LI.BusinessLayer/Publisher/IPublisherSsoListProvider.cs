using LI.Model.BusinessModel.Publisher;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Interface for the publisher sso list provider.
    /// </summary>
    public interface IPublisherSsoListProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the publisher sso list.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <returns>
        /// Returns Publisher sso list response
        /// </returns>
        PublisherSsoListResponse GetPublisherSsoList(int startOffset);

        #endregion
    }
}
