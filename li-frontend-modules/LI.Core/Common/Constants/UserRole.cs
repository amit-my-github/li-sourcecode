using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace LI.Core.Common.Constants
{
    /// <summary>
    /// User role class
    /// </summary>
    public static class UserRole
    {
        #region Member variables

        /// <summary>
        /// The legal intelligence administrator
        /// </summary>
        public const string LegalIntelligenceAdministrator = "ROLE_LI_ADMIN";
        
        /// <summary>
        /// The company administrator
        /// </summary>
        public const string CompanyAdministrator = "ROLE_COMPANY_ADMIN";

        /// <summary>
        /// The internal content administrator
        /// </summary>
        public const string InternalContentAdministrator = "ROLE_COMPANY_CONTENT";

        /// <summary>
        /// The company employee
        /// </summary>
        public const string CompanyEmployee = "ROLE_COMPANY_EMPLOYEE";

        /// <summary>
        /// The external content manager
        /// </summary>
        public const string ExternalContentManager = "ROLE_EXTERNAL_CONTENT_MANAGER";

        /// <summary>
        /// The digibieb shop administrator
        /// </summary>
        public const string DigibiebShopAdministrator = "ROLE_COMPANY_SHOP_USER";

        /// <summary>
        /// The library catalog administrator
        /// </summary>
        public const string LibraryCatalogAdministrator = "ROLE_COMPANY_LIBRARY_CATALOG";

        /// <summary>
        /// The publisher shop administrator
        /// </summary>
        public const string PublisherShopAdministrator = "ROLE_PUBLISHER_SHOP_USER";

        /// <summary>
        /// The content API user
        /// </summary>
        public const string ContentApiUser = "ROLE_CONTENT_API_USER";

        /// <summary>
        /// The library catalog public page administrator
        /// </summary>
        public const string LibraryCatalogPublicPageAdministrator = "ROLE_CATALOG_PUBLIC_PAGE_ADMIN";

        /// <summary>
        /// The legal intelligence developer
        /// </summary>
        public const string LegalIntelligenceDeveloper = "ROLE_LI_DEVELOPER";

        /// <summary>
        /// The sales administrator
        /// </summary>
        public const string SalesAdministrator = "ROLE_SALES_USER";

        /// <summary>
        /// The academic e-bookshop administrator
        /// </summary>
        public const string AcademicEBookshopAdministrator = "ROLE_ACADEMIC_EBOOKSHOP_ADMIN";

        /// <summary>
        /// The sso administrator
        /// </summary>
        public const string SsoAdministrator = "ROLE_SSO_ADMIN";

        #endregion

        #region Properties

        /// <summary>
        /// Gets the super administrators.
        /// </summary>
        /// <value>
        /// The super administrators.
        /// </value>
        [ExcludeFromCodeCoverage]
        public static IList<string> SuperAdministrators => new List<string>(new[]
        {
            LegalIntelligenceAdministrator,
        });

        /// <summary>
        /// Gets the company administrators.
        /// </summary>
        /// <value>
        /// The company administrators.
        /// </value>
        [ExcludeFromCodeCoverage]
        public static IList<string> CompanyAdministrators => new List<string>(new[]
        {
            CompanyAdministrator,
            InternalContentAdministrator,
            DigibiebShopAdministrator,
            LibraryCatalogAdministrator,
            PublisherShopAdministrator
        });

        /// <summary>
        /// Gets the company admin allowed roles.
        /// </summary>
        /// <value>
        /// The company admin allowed roles.
        /// </value>
        [ExcludeFromCodeCoverage]
        public static IList<string> CompanyAdminAllowedRoles => new List<string>(new[]
        {
            CompanyAdministrator,
            InternalContentAdministrator,
            LibraryCatalogAdministrator,
            ContentApiUser
        });

        #endregion
    }
}
