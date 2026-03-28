using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.General;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Save company access right request class
    /// </summary>
    public class SaveCompanyAccessRightRequest
    {
        /// <summary>
        /// Initializes a new instance of the SaveCompanyAccessRightRequest class.
        /// </summary>
        public SaveCompanyAccessRightRequest()
        {
            BookLicenses = new List<BookLicense>();
            BookAccess = new List<DigibiebBookAccess>();
            BookContracts = new List<BookContract>();
            AccessCodes = new List<CompanyAccessCode>();
            AccessCodeIds = new List<int>();
            PublisherIds = new List<int>();
        }

        /// <summary>
        /// Gets or sets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        public ICollection<CompanyAccessCode> AccessCodes { get; private set; }

        /// <summary>
        /// Gets or sets the access code ids.
        /// </summary>
        /// <value>
        /// The access code ids.
        /// </value>
        public ICollection<int> AccessCodeIds { get; private set; }

        /// <summary>
        /// Gets or sets the publisher ids.
        /// </summary>
        /// <value>
        /// The publisher ids.
        /// </value>
        public ICollection<int> PublisherIds { get; private set; }

        /// <summary>
        /// Gets or sets the company admin identifier.
        /// </summary>
        /// <value>
        /// The company admin identifier.
        /// </value>
        public int CompanyAdminId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the customer company.
        /// </summary>
        /// <value>
        /// The name of the customer company.
        /// </value>
        public string CustomerCompanyName { get; set; }

        /// <summary>
        /// Gets or sets the book licenses.
        /// </summary>
        /// <value>
        /// The books licenses.
        /// </value>
        public ICollection<BookLicense> BookLicenses { get; private set; }

        /// <summary>
        /// Gets or sets the book access.
        /// </summary>
        /// <value>
        /// The book access contain all visible rows of digibieb access right page.
        /// irrespective of checked box checked or not.
        /// </value>
        public ICollection<DigibiebBookAccess> BookAccess { get; private set; }

        /// <summary>
        /// Gets or sets the added from.
        /// </summary>
        /// <value>
        /// The added from.
        /// </value>
        public string AddedFrom { get; set; }

        /// <summary>
        /// Gets or sets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        public EmailTemplate EmailTemplateData { get; set; }

        /// <summary>
        /// Gets or sets the is send mail.
        /// </summary>
        /// <value>
        /// The is send mail.
        /// </value>
        public bool IsSendMail { get; set; }

        /// <summary>
        /// Gets the book contracts.
        /// </summary>
        /// <value>
        /// The book contracts.
        /// </value>
        public ICollection<BookContract> BookContracts { get; private set; }

        /// <summary>
        /// Gets or sets the credit used.
        /// </summary>
        /// <value>
        /// The credit used.
        /// </value>
        public decimal? CreditUsed { get; set; }


        /// <summary>
        /// Gets or sets the is prevent access remove.
        /// </summary>
        /// <value>
        /// The is prevent access remove.
        /// </value>
        public bool IsPreventAccessRemove { get; set; }

        /// <summary>
        /// Gets or sets the is service call.
        /// </summary>
        /// <value>
        /// The is service call.
        /// </value>
        public bool IsServiceCall { get; set; }
    }
}