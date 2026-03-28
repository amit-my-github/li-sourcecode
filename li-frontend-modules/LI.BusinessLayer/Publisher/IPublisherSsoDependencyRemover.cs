namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Interface for the publisher sso dependency remover.
    /// </summary>
    public interface IPublisherSsoDependencyRemover : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Removes the publisher sso by identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        void RemovePublisherSsoById(long ssoId);

        #endregion
    }
}
