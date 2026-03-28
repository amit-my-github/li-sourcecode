using LI.Core.Common.RegularExpressions;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// External dossier approval view model class
    /// </summary>
    public class ExternalDossierApprovalViewModel
    {

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the email domain.
        /// </summary>
        /// <value>
        /// The email domain.
        /// </value>
        [RegularExpression(DomainRegex.Default, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.AdminExternalDossierInvalidDomain))]
        public string EmailDomain { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the external dossier view model.
        /// </summary>
        /// <value>
        /// The external dossier view model.
        /// </value>
        public ExternalDossierOverviewReportViewModel ExternalDossierViewModel { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }


    }
}