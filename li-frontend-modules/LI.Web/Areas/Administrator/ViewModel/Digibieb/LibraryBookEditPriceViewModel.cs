using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel.Digibieb
{
    /// <summary>
    /// Library book edit price viewModel class
    /// </summary>
    public class LibraryBookEditPriceViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryBookEditPriceViewModel"/> class.
        /// </summary>
        public LibraryBookEditPriceViewModel()
        {
            PublishingStatusOptions = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the price.
        /// </summary>
        /// <value>
        /// The price.
        /// </value>
        [Mandatory]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookPriceLabel))]
        [RegularExpression(NumericRegex.DecimalWithFiveDigitInIntegralPart, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.LibraryBookFillValidBookPrice))]
        public string Price { get; set; }

        /// <summary>
        /// Gets or sets the book title.
        /// </summary>
        /// <value>
        /// The book title.
        /// </value>
        public string BookTitle { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets the publishing status options.
        /// </summary>
        /// <value>
        /// The publishing status options.
        /// </value>
        public ICollection<SelectListItem> PublishingStatusOptions { get; private set; }

        /// <summary>
        /// Gets or sets the publishing status.
        /// </summary>
        /// <value>
        /// The publishing status.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryBook.PublishingStatus)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookPublishingStatus))]
        public string PublishingStatus { get; set; }

        #endregion
    }
}