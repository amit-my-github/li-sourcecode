using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Resources.Localization;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel.Digibieb
{
    /// <summary>
    /// Library book upload view model class
    /// </summary>
    public class LibraryBookUploadViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryBookUploadViewModel"/> class.
        /// </summary>
        public LibraryBookUploadViewModel()
        {
            Authors = new List<string>();
            PublishingStatusOptions = new List<SelectListItem>();
            LawAreaOptions = new List<SelectListItem>();
            LibraryCollectionNames = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the series number.
        /// </summary>
        /// <value>
        /// The series number.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryBook.SeriesNumber)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookSeriesNumber))]
        public string SeriesNumber { get; set; }

        /// <summary>
        /// Gets or sets the title text of series.
        /// </summary>
        /// <value>
        /// The title text of series.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryBook.TitleTextOfSeries)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookTitleTextOfSeries))]
        public string TitleTextOfSeries { get; set; }

        /// <summary>
        /// Gets or sets the title text of book.
        /// </summary>
        /// <value>
        /// The title text of book.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(LibraryBook.TitleTextOfBook)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookTitleTextOfBook))]
        public string TitleTextOfBook { get; set; }

        /// <summary>
        /// Gets or sets the subtitle text of book.
        /// </summary>
        /// <value>
        /// The subtitle text of book.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryBook.SubtitleTextOfBook)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookSubtitleTextOfBook))]
        public string SubtitleTextOfBook { get; set; }

        /// <summary>
        /// Gets or sets the edition number.
        /// </summary>
        /// <value>
        /// The edition number.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryBook.EditionNumber)]
        [RegularExpression(NumericRegex.Digit, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.LibraryBookExpectedDigits))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookEditionNumber))]
        public string EditionNumber { get; set; }

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        [Mandatory]
        [AllowHtml]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookSummary))]
        public string Summary { get; set; }

        /// <summary>
        /// Gets or sets the sku.
        /// </summary>
        /// <value>
        /// The sku.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sku")]
        [MaximumLength(LibraryBook.Sku)]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookProductNumberSku))]
        public string Sku { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [Mandatory]
        [MaximumLength(LibraryBook.Isbn)]
        [RegularExpression(NumericRegex.IsbnNumber, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.LibraryBookIsbnLengthValidationMessage))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookIsbn))]
        public string Isbn { get; set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        [MaximumLength(LibraryBook.PublisherName)]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookPublisherName))]
        public string PublisherName { get; set; }

        /// <summary>
        /// Gets or sets the issue year.
        /// </summary>
        /// <value>
        /// The issue year.
        /// </value>
        [Mandatory]
        [InputValidation]
        [StringLength(LibraryBook.IssueYear, MinimumLength = LibraryBook.IssueYear, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = "LibraryBookPublicationYearValidationMessage")]
        [RegularExpression(NumericRegex.Digit, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.LibraryBookExpectedDigits))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookIssueYear))]
        public string IssueYear { get; set; }

        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        [Mandatory]
        [InputValidation]
        [RegularExpression(DateRegex.Date, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.LibraryBookPublicationDateValidationMessage))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookPublicationDate))]
        public string PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the city of publication.
        /// </summary>
        /// <value>
        /// The city of publication.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(LibraryBook.CityOfPublication)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookCityOfPublication))]
        public string CityOfPublication { get; set; }

        /// <summary>
        /// Gets or sets the law area.
        /// </summary>
        /// <value>
        /// The law area.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(LibraryBook.LawArea)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookLawArea))]
        public string LawArea { get; set; }

        /// <summary>
        /// Gets or sets the publishing status.
        /// </summary>
        /// <value>
        /// The publishing status.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(LibraryBook.PublishingStatus)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookPublishingStatus))]
        public string PublishingStatus { get; set; }

        /// <summary>
        /// Gets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookAuthors))]
        public ICollection<string> Authors { get; }

        /// <summary>
        /// Gets or sets the cover image.
        /// </summary>
        /// <value>
        /// The cover image.
        /// </value>
        [Mandatory]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookCoverImage))]
        [FileSize(2101546, TextResourceKeys.LibraryBookUploadCoverImageSize)]
        public HttpPostedFileBase CoverImage { get; set; }

        /// <summary>
        /// Gets or sets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        [Mandatory]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookDocument))]
        public HttpPostedFileBase Document { get; set; }

        /// <summary>
        /// Gets or sets the pages.
        /// </summary>
        /// <value>
        /// The pages.
        /// </value>
        [RegularExpression(NumericRegex.Digit, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.LibraryBookExpectedDigits))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookPages))]
        [Range(1, int.MaxValue)]
        public int? Pages { get; set; }

        /// <summary>
        /// Gets or sets the price.
        /// </summary>
        /// <value>
        /// The price.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryBookPrice))]
        [RegularExpression(NumericRegex.DecimalWithFiveDigitInIntegralPart, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.LibraryBookFillValidBookPrice))]
        public string Price { get; set; }

        /// <summary>
        /// Gets or sets the publishing status options.
        /// </summary>
        /// <value>
        /// The publishing status options.
        /// </value>
        public ICollection<SelectListItem> PublishingStatusOptions { get; }

        /// <summary>
        /// Gets the law area options.
        /// </summary>
        /// <value>
        /// The law area options.
        /// </value>
        public ICollection<SelectListItem> LawAreaOptions { get; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has valid knowhow configuration.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance has valid knowhow configuration; otherwise, <c>false</c>.
        /// </value>
        public bool HasValidKnowhowConfiguration { get; set; }

        /// <summary>
        /// Gets or sets the name of the collection.
        /// </summary>
        /// <value>
        /// The name of the collection.
        /// </value>
        [MaximumLength(LibraryBook.CollectionName)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CollectionLabel))]
        public string CollectionName { get; set; }

        /// <summary>
        /// Gets the library collections names.
        /// </summary>
        /// <value>
        /// The library collections names.
        /// </value>
        public ICollection<SelectListItem> LibraryCollectionNames { get; private set; }

        #endregion
    }
}