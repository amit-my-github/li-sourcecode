using LI.Data.Repository.Company;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the publisher sso authentication unit of work.
    /// </summary>
    public interface IPublisherSsoAuthenticationUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the company sso repository.
        /// </summary>
        /// <value>
        /// The company sso repository.
        /// </value>
        ICompanySsoRepository CompanySsoRepository { get; }

        /// <summary>
        /// Gets the company sso saml data repository.
        /// </summary>
        /// <value>
        /// The company sso saml data repository.
        /// </value>
        ICompanySsoSamlDataRepository CompanySsoSamlDataRepository { get; }

        /// <summary>
        /// Gets the sso saml data repository.
        /// </summary>
        /// <value>
        /// The sso saml data repository.
        /// </value>
        ISsoSamlDataRepository SsoSamlDataRepository { get; }

        /// <summary>
        /// Sets the database connection string.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        void SetDatabaseConnectionString(string connectionString);

        #endregion
    }
}
