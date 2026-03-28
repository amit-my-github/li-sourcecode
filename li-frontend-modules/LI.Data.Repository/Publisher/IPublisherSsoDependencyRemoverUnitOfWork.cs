using LI.Data.Repository.Company;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the publisher sso dependency remover unit of work.
    /// </summary>
    public interface IPublisherSsoDependencyRemoverUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the company sso saml data repository.
        /// </summary>
        /// <value>
        /// The company sso saml data repository.
        /// </value>
        ICompanySsoSamlDataRepository CompanySsoSamlDataRepository { get; }

        /// <summary>
        /// Gets the saml data repository.
        /// </summary>
        /// <value>
        /// The saml data repository.
        /// </value>
        ISsoSamlDataRepository SamlDataRepository { get; }

        /// <summary>
        /// Gets the publisher sso URL prefix repository.
        /// </summary>
        /// <value>
        /// The publisher sso URL prefix repository.
        /// </value>
        IPublisherSsoUrlPrefixRepository PublisherSsoUrlPrefixRepository { get; }

        /// <summary>
        /// Gets the company sso repository.
        /// </summary>
        /// <value>
        /// The company sso repository.
        /// </value>
        ICompanySsoRepository CompanySsoRepository { get; }

        #endregion
    }
}
