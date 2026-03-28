using LI.Core.Database.Tables;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Language;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SubSite;
using LI.Model.BusinessModel.User;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// News view model class.
    /// </summary>
    public class NewsViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NewsViewModel"/> class.
        /// </summary>
        public NewsViewModel()
        {
            Categories = new List<SelectListItem>();
            SecurityRoles = new List<SecurityRole>();
            AccessCodeInformation = new List<AccessCodes>();
            CustomerSegments = new List<CustomerSegment>();
            LanguageDetails = new List<LanguageDetail>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the header.
        /// </summary>
        /// <value>
        /// The header.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(News.Header)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.News))]
        public string Header { get; set; }

        /// <summary>
        /// Gets or sets the content.
        /// </summary>
        /// <value>
        /// The content.
        /// </value>
        [Mandatory]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminNewsContent))]
        public string Content { get; set; }

        /// <summary>
        /// Gets or sets the content of the editor.
        /// </summary>
        /// <value>
        /// The content of the editor.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminNewsContent))]
        [AllowHtml]
        public string EditorContent { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is archive.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is archive; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminNewsArchive))]
        public bool IsArchive { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is upload method.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is upload method; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminNewsIsUploadUsers))]
        public bool IsUploadMethod { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is re upload users.
        /// </summary>
        /// <value>
        ///   true, if this instance is re upload users; otherwise, false.
        /// </value>

        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminNewsReUploadUsers))]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Re")]
        public bool IsReUploadUsers { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is enable; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Enabled))]
        public bool IsEnable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send email.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is send email; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminNewsSendEmail))]
        public bool IsSendEmail { get; set; }

        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public int? CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the expiry days.
        /// </summary>
        /// <value>
        /// The expiry days.
        /// </value>
        public int? ExpiryDays { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Website))]
        public int? SubSiteId { get; set; }
        
        /// <summary>
        /// Gets or sets the type of the company.
        /// </summary>
        /// <value>
        /// The type of the company.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminNewsCustomerType))]
        public int? CompanyType { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the date added.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminNewsCreatedDate))]
        public string DateAdded { get; set; }

        /// <summary>
        /// Gets or sets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Property has no require as read-only with collection in viewmodel. because when use post data is not bind without public setter.")]
        public List<SubSiteInformation> SubSiteInformation { get; set; }

        /// <summary>
        /// Gets or sets the company type information.
        /// </summary>
        /// <value>
        /// The company type information.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Property has no require as read-only with collection in viewmodel. because when use post data is not bind without public setter.")]
        public Dictionary<int, string> CompanyTypeInformation { get; set; }

        /// <summary>
        /// Gets or sets the access code information.
        /// </summary>
        /// <value>
        /// The access code information.
        /// </value>
        public ICollection<AccessCodes> AccessCodeInformation { get; private set; }

        /// <summary>
        /// Gets the language details.
        /// </summary>
        /// <value>
        /// The language details.
        /// </value>
        public ICollection<LanguageDetail> LanguageDetails { get; private set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the upload file.
        /// </summary>
        /// <value>
        /// The upload file.
        /// </value>
        public HttpPostedFileBase File { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is news expired.
        /// </summary>
        /// <value>
        /// Returns true if news is expired otherwise false.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Status))]
        public bool IsExpired { get; set; }

        /// <summary>
        /// Gets or sets the category.
        /// </summary>
        /// <value>
        /// The category.
        /// </value>
        [Mandatory]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Category))]
        public string Category { get; set; }

        /// <summary>
        /// Gets the categories.
        /// </summary>
        /// <value>
        /// The categories.
        /// </value>
        public ICollection<SelectListItem> Categories { get; private set; }

        /// <summary>
        /// Gets or sets the selected roles.
        /// </summary>
        /// <value>
        /// The selected roles.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Property has no require as read-only with collection in viewmodel. because when use post data is not bind without public setter.")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminNewsSelectedRoles))]
        public ICollection<string> SelectedRoles { get; set; }

        /// <summary>
        /// Gets or sets the security roles.
        /// </summary>
        /// <value>
        /// The security roles.
        /// </value>
        public ICollection<SecurityRole> SecurityRoles { get; private set; }

        /// <summary>
        /// Gets the selected access codes.
        /// </summary>
        /// <value>
        /// The selected access codes.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Property has no require as read-only with collection in viewmodel. because when use post data is not bind without public setter.")]
        [Display(ResourceType = typeof(TextResources), Name =  nameof(TextResources.AccessCode))]
        public ICollection<int> SelectedAccessCodes { get; set; }

        /// <summary>
        /// Gets or sets the selected customer segment.
        /// </summary>
        /// <value>
        /// The selected customer segment.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CustomerSegment))]
        public ICollection<long> SelectedCustomerSegments { get; set; }

        /// <summary>
        /// Gets or sets the selected language codes.
        /// </summary>
        /// <value>
        /// The selected language codes.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LanguageAccess))]
        public ICollection<long> SelectedLanguageCodes { get; set; }

        /// <summary>
        /// Gets the customer segments.
        /// </summary>
        /// <value>
        /// The customer segments.
        /// </value>
        public ICollection<CustomerSegment> CustomerSegments { get; private set; }

        #endregion
    }
}