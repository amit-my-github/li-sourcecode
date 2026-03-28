using System.Collections.Generic;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Publisher;

namespace LI.Web.Areas.Administrator.ViewModel.Digibieb
{
    /// <summary>
    /// Save access right view model class
    /// </summary>
    public class LibraryAccessRightRequestViewModel
    {
        /// <summary>
        /// Gets or sets the company access codes.
        /// </summary>
        /// <value>
        /// The company access codes.
        /// </value>
        public ICollection<Models.CompanyAccessCode> CompanyAccessCodes { get; set; }
     
        /// <summary>
        /// Gets or sets the access code ids.
        /// </summary>
        /// <value>
        /// The access code ids.
        /// </value>
        public ICollection<string> InvalidAccessCodes { get; set; }

        /// <summary>
        /// Gets or sets the book licenses.
        /// </summary>
        /// <value>
        /// The books licenses.
        /// </value>
        public ICollection<Models.Library.BookLicense> BookLicenses { get; set; }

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

        /// <summary>
        /// Gets or sets the access code ids.
        /// </summary>
        /// <value>
        /// The access code ids.
        /// </value>
        public ICollection<int> AccessCodeIds { get; set; }
    }
}