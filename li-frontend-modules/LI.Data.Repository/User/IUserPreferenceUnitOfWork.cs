using LI.Data.Repository.Company;
using LI.Data.Repository.Content;
using LI.Data.Repository.PersonalHomepage;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for user preference unit of work.
    /// </summary>
    public interface IUserPreferenceUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        IUserPreferencesRepository UserPreferencesRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the content repository.
        /// </summary>
        /// <value>
        /// The content repository.
        /// </value>
        IContentRepository ContentRepository { get; }

        /// <summary>
        /// Gets the customer sso details repository.
        /// </summary>
        /// <value>
        /// The customer sso details repository.
        /// </value>
        ICustomerSsoDetailsRepository CustomerSsoDetailsRepository { get; }

        /// <summary>
        /// Gets the customer email suffix repository.
        /// </summary>
        /// <value>
        /// The customer email suffix repository.
        /// </value>
        ICustomerEmailSuffixRepository CustomerEmailSuffixRepository { get; }

        /// <summary>
        /// Gets the homepage awareness repository.
        /// </summary>
        /// <value>
        /// The homepage awareness repository.
        /// </value>
        IHomepageAwarenessRepository HomepageAwarenessRepository { get; }

        /// <summary>
        /// Gets the homepage dossier repository.
        /// </summary>
        /// <value>
        /// The homepage dossier repository.
        /// </value>
        IHomepageDossierRepository HomepageDossierRepository { get; }

        /// <summary>
        /// Gets the homepage bronnen repository.
        /// </summary>
        /// <value>
        /// The homepage bronnen repository.
        /// </value>
        IHomepageBronnenRepository HomepageBronnenRepository { get; }
        
        #endregion
    }
}