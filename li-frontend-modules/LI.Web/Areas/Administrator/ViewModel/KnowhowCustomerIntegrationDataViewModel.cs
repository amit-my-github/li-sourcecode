using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{

    /// <summary>
    /// Knowhow customer integration data view model class
    /// </summary>
    public class KnowhowCustomerIntegrationDataViewModel
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the knowhow customer identifier.
        /// </summary>
        /// <value>
        /// The knowhow customer identifier.
        /// </value>
        public int KnowhowCustomerId { get; set; }

        /// <summary>
        /// Gets or sets the knowhow library system identifier.
        /// </summary>
        /// <value>
        /// The knowhow library system identifier.
        /// </value>
        public int KnowhowLibrarySystemId { get; set; }

        /// <summary>
        /// Gets or sets the name of the library system.
        /// </summary>
        /// <value>
        /// The name of the library system.
        /// </value>
        public string LibrarySystemName { get; set; }

        /// <summary>
        /// Gets or sets the name of the account.
        /// </summary>
        /// <value>
        /// The name of the account.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(KnowhowCustomerIntegration.AccountName)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.KnowhowAccountName))]
        public string AccountName { get; set; }

        /// <summary>
        /// Gets or sets the account password.
        /// </summary>
        /// <value>
        /// The account password.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.KnowhowAccountPassword))]
        [InputValidation]
        [MaximumLength(KnowhowCustomerIntegration.AccountPassword)]
        public string AccountPassword { get; set; }

        /// <summary>
        /// Gets or sets the remote path.
        /// </summary>
        /// <value>
        /// The remote path.
        /// </value>
        [Mandatory]
        [MaximumLength(KnowhowCustomerIntegration.RemotePath)]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.KnowhowRemotePath))]
        public string RemotePath { get; set; }

        /// <summary>
        /// Gets or sets the customer base URL.
        /// </summary>
        /// <value>
        /// The customer base URL.
        /// </value>

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.KnowhowCustomerBaseUrl))]
        [MaximumLength(KnowhowCustomerIntegration.CustomerBaseUrl)]
        public string CustomerBaseUrl { get; set; }

        /// <summary>
        /// Gets or sets the priority.
        /// </summary>
        /// <value>
        /// The priority.
        /// </value>
        public short Priority { get; set; }

        /// <summary>
        /// Gets or sets the threshold.
        /// </summary>
        /// <value>
        /// The threshold.
        /// </value>
        public int? Threshold { get; set; }

        /// <summary>
        /// Gets or sets the access code.
        /// </summary>
        /// <value>
        /// The access code.
        /// </value>
        [MaximumLength(KnowhowCustomerIntegration.AccessCode)]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AccessCode))]
        public string AccessCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is active.
        /// </summary>
        /// <value>
        ///  true if active; otherwise false.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Active))]
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the operation.
        /// </summary>
        /// <value>
        /// The operation.
        /// </value>
        public string Operation { get; set; }

    }
}
