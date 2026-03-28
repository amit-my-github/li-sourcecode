using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Publisher;
using LI.Model.BusinessModel.Reports;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Reports;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using StructureMap;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Publication access controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator }, RestrictCompanyAdmin = true)]
    public class PublicationAccessController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The publication access report service
        /// </summary>
        private IPublicationAccessProxy _publicationAccessReportService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the publication access report service.
        /// </summary>
        /// <value>
        /// The publication access report service.
        /// </value>
        public IPublicationAccessProxy PublicationAccessReportService
        {
            get { return _publicationAccessReportService ?? (_publicationAccessReportService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublicationAccessProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _publicationAccessReportService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Default action method for publication access report page.
        /// </summary>
        /// <returns>Returns Action result</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var publishers = new List<PublisherData>();
            if (IsPublisherAdmin())
            {
                publishers.Add(PublicationAccessReportService.GetPublisher(SessionManager.UserId ?? 0));
            }
            else
            {
                publishers.AddRange(PublicationAccessReportService.GetAllPublishers());
            }
            return View(publishers);
        }

        /// <summary>
        /// Exports the specified publisher identifier.
        /// </summary>
        /// <param name="id">The publisher identifier.</param>
        /// <returns>Returns excel report</returns>
        [HttpGet]
        public FileResult Export(int id)
        {
            var isPublisherAdmin = IsPublisherAdmin();
            var request = new PublicationAccessExportRequest { PublisherId = isPublisherAdmin ? (int?)null : id, UserId = SessionManager.UserId ?? 0, IsPublisherAdmin = isPublisherAdmin };
            var response = PublicationAccessReportService.Export(request);
            return File(response, Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), string.Format(CultureInfo.InvariantCulture, "{0}{1}", "Document_Access", ".xlsx"));
        }

        /// <summary>
        /// Determines whether user is publisher admin.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if user is publisher admin; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsPublisherAdmin()
        {
            return SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator) && SessionManager.IsPublisherLogOn.HasValue && SessionManager.IsPublisherLogOn.Value;
        }

        #endregion
    }
}