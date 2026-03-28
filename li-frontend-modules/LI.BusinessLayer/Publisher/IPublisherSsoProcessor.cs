namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Interface for the publisher sso processor.
    /// </summary>
    public interface IPublisherSsoProcessor : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Applies the sso.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return publisher SSO response</returns>
        PublisherSsoProcessResponse ApplySso(PublisherSsoProcessRequest request);

        #endregion
    }
}