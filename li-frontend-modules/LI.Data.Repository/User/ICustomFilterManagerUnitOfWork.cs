using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the custom filter manager unit of work.
    /// </summary>
    public interface ICustomFilterManagerUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the homepage awareness repository.
        /// </summary>
        /// <value>
        /// The homepage awareness repository.
        /// </value>
        IHomepageAwarenessRepository HomepageAwarenessRepository { get; }

        /// <summary>
        /// Gets the homepage template awareness repository.
        /// </summary>
        /// <value>
        /// The homepage template awareness repository.
        /// </value>
        IHomepageTemplateAwarenessRepository HomepageTemplateAwarenessRepository { get; }

        /// <summary>
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

        /// <summary>
        /// Gets the pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The pre selection profiles repository.
        /// </value>
        IPreSelectionProfilesRepository PreSelectionProfilesRepository { get; }

        /// <summary>
        /// Gets the alert repository.
        /// </summary>
        /// <value>
        /// The alert repository.
        /// </value>
        IAlertRepository AlertRepository { get; }

        /// <summary>
        /// Gets the share pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The share pre selection profiles repository.
        /// </value>
        ISharePreSelectionProfilesRepository SharePreSelectionProfilesRepository { get; }

        /// <summary>
        /// Gets the share pre selection profile department repository.
        /// </summary>
        /// <value>
        /// The share pre selection profile department repository.
        /// </value>
        ISharePreSelectionProfileDepartmentRepository SharePreSelectionProfileDepartmentRepository { get; }

        /// <summary>
        /// Gets the alert pre selection profile mapping repository.
        /// </summary>
        /// <value>
        /// The alert pre selection profile mapping repository.
        /// </value>
        IAlertPreSelectionProfileMappingRepository AlertPreSelectionProfileMappingRepository { get; }

        /// <summary>
        /// The share pre selection profile repository
        /// </summary>
        ISharePreSelectionProfileRepository SharePreSelectionProfileRepository { get; }

        /// <summary>
        /// The company repository
        /// </summary>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// The application user repository
        /// </summary>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the pre selection profile group repository.
        /// </summary>
        /// <value>
        /// The pre selection profile group repository.
        /// </value>
        IPreSelectionProfileGroupRepository PreSelectionProfileGroupRepository { get; }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        IUserPreferencesRepository UserPreferencesRepository { get; }

        #endregion
    }
}
