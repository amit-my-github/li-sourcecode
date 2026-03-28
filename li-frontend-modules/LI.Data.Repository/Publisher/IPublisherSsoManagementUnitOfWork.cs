namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the publisher sso management unit of work.
    /// </summary>
    public interface IPublisherSsoManagementUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the sso detail repository.
        /// </summary>
        /// <value>
        /// The sso detail repository.
        /// </value>
        ISsoDetailRepository SsoDetailRepository { get; }

        /// <summary>
        /// Gets the publisher sso URL prefix repository.
        /// </summary>
        /// <value>
        /// The publisher sso URL prefix repository.
        /// </value>
        IPublisherSsoUrlPrefixRepository PublisherSsoUrlPrefixRepository { get; }

        #endregion
    }
}
