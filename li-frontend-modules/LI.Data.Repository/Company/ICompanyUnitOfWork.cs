using LI.Data.Repository.Awareness;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Settings;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the remove company unit of work.
    /// </summary>
    public interface ICompanyUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the company access repository.
        /// </summary>
        /// <value>
        /// The company access repository.
        /// </value>
        ICompanyAccessRepository CompanyAccessRepository { get; }

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        ICompanyRepository CompanyRepository { get; }
        
        /// <summary>
        /// Gets the company sso saml data repository.
        /// </summary>
        /// <value>
        /// The company sso saml data repository.
        /// </value>
        ICompanySsoSamlDataRepository CompanySsoSamlDataRepository { get; }

        /// <summary>
        /// Gets the customer email suffix repository.
        /// </summary>
        /// <value>
        /// The customer email suffix repository.
        /// </value>
        ICustomerEmailSuffixRepository CustomerEmailSuffixRepository { get; }

        /// <summary>
        /// Gets the customer ip repository.
        /// </summary>
        /// <value>
        /// The customer ip repository.
        /// </value>
        ICustomerIpRepository CustomerIpRepository { get; }

        /// <summary>
        /// Gets the self service email suffix repository.
        /// </summary>
        /// <value>
        /// The self service email suffix repository.
        /// </value>
        ISelfServiceEmailSuffixRepository SelfServiceEmailSuffixRepository { get; }

        /// <summary>
        /// Gets the recently viewed company repository.
        /// </summary>
        /// <value>
        /// The recently viewed company repository.
        /// </value>
        IRecentlyViewedCompanyRepository RecentlyViewedCompanyRepository { get; }

        /// <summary>
        /// Gets the pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The pre selection profiles repository.
        /// </value>
        IPreSelectionProfilesRepository PreSelectionProfilesRepository { get; }

        /// <summary>
        /// Gets the shared dossier repository.
        /// </summary>
        /// <value>
        /// The shared dossier repository.
        /// </value>
        ISharedDossierRepository SharedDossierRepository { get; }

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
        /// Gets the homepage template awareness repository.
        /// </summary>
        /// <value>
        /// The homepage template awareness repository.
        /// </value>
        IHomepageTemplateAwarenessRepository HomepageTemplateAwarenessRepository { get; }

        /// <summary>
        /// Gets the homepage template dossier repository.
        /// </summary>
        /// <value>
        /// The homepage template dossier repository.
        /// </value>
        IHomepageTemplateDossierRepository HomepageTemplateDossierRepository { get; }

        /// <summary>
        /// Gets the homepage template repository.
        /// </summary>
        /// <value>
        /// The homepage template repository.
        /// </value>
        IHomepageTemplateRepository HomepageTemplateRepository { get; }

        /// <summary>
        /// Gets the homepage template source repository.
        /// </summary>
        /// <value>
        /// The homepage template source repository.
        /// </value>
        IHomepageTemplateSourceRepository HomepageTemplateSourceRepository { get; }

        /// <summary>
        /// Gets the share homepage template department repository.
        /// </summary>
        /// <value>
        /// The share homepage template department repository.
        /// </value>
        IShareHomepageTemplateDepartmentRepository ShareHomepageTemplateDepartmentRepository { get; }

        /// <summary>
        /// Gets the share homepage template individual repository.
        /// </summary>
        /// <value>
        /// The share homepage template individual repository.
        /// </value>
        IShareHomepageTemplateIndividualRepository ShareHomepageTemplateIndividualRepository { get; }

        /// <summary>
        /// Gets the access rights details repository.
        /// </summary>
        /// <value>
        /// The access rights details repository.
        /// </value>
        IAccessRightsDetailsRepository AccessRightsDetailsRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the recent search repository.
        /// </summary>
        /// <value>
        /// The recent search repository.
        /// </value>
        IRecentSearchRepository RecentSearchRepository { get; }

        /// <summary>
        /// Gets the user access repository.
        /// </summary>
        /// <value>
        /// The user access repository.
        /// </value>
        IUserAccessRepository UserAccessRepository { get; }
        
        /// <summary>
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

        /// <summary>
        /// Gets the customer sso details repository.
        /// </summary>
        /// <value>
        /// The customer sso details repository.
        /// </value>
        ICustomerSsoDetailsRepository CustomerSsoDetailsRepository { get; }

        /// <summary>
        /// Gets the feature user access repository.
        /// </summary>
        /// <value>
        /// The feature user access repository.
        /// </value>
        IFeatureUserAccessRepository FeatureUserAccessRepository { get; }

        /// <summary>
        /// Gets the feature role access repository.
        /// </summary>
        /// <value>
        /// The feature role access repository.
        /// </value>
        IFeatureRoleAccessRepository FeatureRoleAccessRepository { get; }

        /// <summary>
        /// Gets the homepage widget position repository.
        /// </summary>
        /// <value>
        /// The homepage widget position repository.
        /// </value>
        IHomepageWidgetPositionRepository HomepageWidgetPositionRepository { get; }

        /// <summary>
        /// Gets the homepage template widget position repository.
        /// </summary>
        /// <value>
        /// The homepage template widget position repository.
        /// </value>
        IHomepageTemplateWidgetPositionRepository HomepageTemplateWidgetPositionRepository { get; }

        /// <summary>
        /// Gets the homepage RSS feed repository.
        /// </summary>
        /// <value>
        /// The homepage RSS feed repository.
        /// </value>
        IHomepageRssFeedRepository HomepageRssFeedRepository { get; }

        /// <summary>
        /// Gets the homepage RSS feed repository.
        /// </summary>
        /// <value>
        /// The homepage RSS feed repository.
        /// </value>
        IHomepageTemplateRssRepository HomepageTemplateRssRepository { get; }

        /// <summary>
        /// Gets the homepage bronnen repository.
        /// </summary>
        /// <value>
        /// The homepage bronnen repository.
        /// </value>
        IHomepageBronnenRepository HomepageBronnenRepository { get; }

        /// <summary>
        /// Gets the custom link repository.
        /// </summary>
        /// <value>
        /// The custom link repository.
        /// </value>
        IHomepageCustomLinkRepository CustomLinkRepository { get; }

        /// <summary>
        /// Gets the custom link repository.
        /// </summary>
        /// <value>
        /// The custom link repository.
        /// </value>
        IHomepageTemplateCustomLinkRepository HomepageTemplateCustomLinkRepository { get; }
        
        /// <summary>
        /// Gets the publisher repository.
        /// </summary>
        /// <value>
        /// The user preferred publisher repository.
        /// </value>
        IPublisherRepository PublisherRepository { get; }

        /// <summary>
        /// Gets the homepage knowhow filter repository.
        /// </summary>
        /// <value>
        /// The homepage knowhow filter repository.
        /// </value>
        IHomepageKnowhowFilterRepository HomepageKnowhowFilterRepository { get; }

        /// <summary>
        /// Gets the source access rights change repository.
        /// </summary>
        /// <value>
        /// The source access rights change repository.
        /// </value>
        ISourceAccessRightsChangeRepository SourceAccessRightsChangeRepository { get; }

        /// <summary>
        /// Gets the application user role repository.
        /// </summary>
        /// <value>
        /// The application user role repository.
        /// </value>
        IAppUserRoleRepository AppUserRoleRepository { get; }

        /// <summary>
        /// The knowhowCustomer IntegrationRepository
        /// </summary>
        IKnowhowCustomerIntegrationRepository KnowhowCustomerIntegrationRepository { get; }

        /// <summary>
        /// The customer segment repository
        /// </summary>
        ICustomerSegmentRepository CustomerSegmentRepository { get; }

        /// <summary>
        /// Gets the homepage library catalog repository.
        /// </summary>
        /// <value>
        /// The homepage library catalog repository.
        /// </value>
        IHomepageLibraryCatalogRepository HomepageLibraryCatalogRepository { get; }

        /// <summary>
        /// Gets the company language access repository.
        /// </summary>
        /// <value>
        /// The company language access repository.
        /// </value>
        ICompanyLanguageAccessRepository CompanyLanguageAccessRepository { get; }

        #endregion
    }
}