using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Save access right view model class
    /// </summary>
    public class SaveAccessRightRequestViewModel
    {
        /// <summary>
        /// Gets or sets the user access codes.
        /// </summary>
        /// <value>
        /// The user access codes.
        /// </value>
        public ICollection<UserAccessCode> UserAccessCodes { get; set; }

        /// <summary>
        /// Gets or sets the company access codes.
        /// </summary>
        /// <value>
        /// The company access codes.
        /// </value>
        public ICollection<CompanyAccessCode> CompanyAccessCodes { get; set; }

        /// <summary>
        /// Gets or sets the publisher ids.
        /// </summary>
        /// <value>
        /// The publisher ids.
        /// </value>
        public ICollection<int> PublisherIds { get; set; }

        /// <summary>
        /// Gets or sets the invoices.
        /// </summary>
        /// <value>
        /// The invoices.
        /// </value>
        public ICollection<AccessRightDetails> Invoices { get; set; }

        /// <summary>
        /// Gets or sets the access code ids.
        /// </summary>
        /// <value>
        /// The access code ids.
        /// </value>
        public ICollection<int> AccessCodeIds { get; set; }

        /// <summary>
        /// Gets or sets the access code ids.
        /// </summary>
        /// <value>
        /// The access code ids.
        /// </value>
        public ICollection<string> InvalidAccessCodes { get; set; }

        /// <summary>
        /// Gets or sets the selected publisher ids.
        /// </summary>
        /// <value>
        /// The selected publisher ids.
        /// </value>
        public ICollection<int> SelectedPublisherIds { get; set; }

        /// <summary>
        /// Gets or sets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        public ICollection<AccessRightPublicationViewModel> Publishers { get; set; }

        /// <summary>
        /// Gets or sets the book licenses.
        /// </summary>
        /// <value>
        /// The books licenses.
        /// </value>
        public ICollection<BookLicense> BookLicenses { get; set; }

        /// <summary>
        /// Gets or sets the book purchases.
        /// </summary>
        /// <value>
        /// The book purchases.
        /// </value>
        public ICollection<BookPurchase> BookPurchases { get; set; }

        /// <summary>
        /// Gets or sets the book access.
        /// </summary>
        /// <value>
        /// The book access.
        /// </value>
        public ICollection<DigibiebBookAccess> BookAccess { get; set; }

        /// <summary>
        /// Gets or sets the book contracts.
        /// </summary>
        /// <value>
        /// The book contracts.
        /// </value>
        public ICollection<BookContractViewModel> BookContracts { get; set; }
    }
}