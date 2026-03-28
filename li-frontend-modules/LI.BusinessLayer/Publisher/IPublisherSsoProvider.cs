using LI.Model.BusinessModel.Publisher;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Interface for the publisher sso provider.
    /// </summary>
    public interface IPublisherSsoProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the publisher sso URL details.
        /// </summary>
        /// <returns>
        /// Returns the publisher sso URL details
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        PublisherSso GetPublisherSsoUrlDetails();

        #endregion
    }
}