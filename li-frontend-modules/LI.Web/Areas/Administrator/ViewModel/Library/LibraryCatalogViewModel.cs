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

namespace LI.Web.Areas.Administrator.ViewModel.Library
{
    /// <summary>
    /// Library catalog view model class
    /// </summary>
    public class LibraryCatalogViewModel
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogViewModel"/> class.
        /// </summary>
        public LibraryCatalogViewModel()
        {
            LibraryCatalogUrls = new List<LibraryCatalogUrlViewModel>();
            TopicList = new List<string>();
            LawAreas = new List<string>();
            LawAreaList = new List<string>();
            Topics = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long? Id { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(LibraryCatalog.Title)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Title))]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogAuthorName))]
        public ICollection<string> Authors { get; set; }

        /// <summary>
        /// Gets or sets the edition.
        /// </summary>
        /// <value>
        /// The edition.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryCatalog.Edition)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Edition))]
        public string Edition { get; set; }
        
        /// <summary>
        /// Gets or sets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<SelectListItem> Publishers { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        [Mandatory]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Publisher))]
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        [RegularExpression(DateRegex.Date, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.LibraryBookPublicationDateValidationMessage))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.PublicationDate))]
        public string PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogLawArea))]
        public ICollection<string> LawAreas { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [InputValidation]
        [MaximumLength(LibraryCatalog.Isbn)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogIsbnLabel))]
        public string Isbn { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [InputValidation]
        [MaximumLength(LibraryCatalog.Isbn)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogIsbnLabel))]
        public string IsbnSearch { get; set; }

        /// <summary>
        /// Gets or sets the document types.
        /// </summary>
        /// <value>
        /// The document types.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<SelectListItem> DocumentTypes { get; set; }

        /// <summary>
        /// Gets or sets the type of the document.
        /// </summary>
        /// <value>
        /// The type of the document.
        /// </value>
        [Mandatory]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Type))]
        public string DocumentType { get; set; }

        /// <summary>
        /// Gets or sets the topics.
        /// </summary>
        /// <value>
        /// The topics.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Topic))]
        public ICollection<string> Topics { get; set; }

        /// <summary>
        /// Gets or sets the remark.
        /// </summary>
        /// <value>
        /// The remark.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryCatalog.Remark)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogRemark))]
        public string Remark { get; set; }

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        [AllowHtml]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Summary))]
        public string Summary { get; set; }

        /// <summary>
        /// Gets or sets the cover image.
        /// </summary>
        /// <value>
        /// The cover image.
        /// </value>
        [FileTypes("jpg,jpeg,png", TextResourceKeys.AllowedImageFiles)]
        [FileSize(2097152, TextResourceKeys.LibraryCatalogCoverImageSize)]
        public HttpPostedFileBase CoverImage { get; set; }

        /// <summary>
        /// Gets or sets the cover image file.
        /// </summary>
        /// <value>
        /// The cover image file.
        /// </value>
        public string CoverImageFile { get; set; }

        /// <summary>
        /// Gets or sets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        [FileTypes("pdf", nameof(TextResources.AllowedInternalContentFiles))]
        public HttpPostedFileBase Document { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the name of the series.
        /// </summary>
        /// <value>
        /// The name of the series.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryCatalog.SeriesName)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogSeriesName))]
        public string SeriesName { get; set; }

        /// <summary>
        /// Gets or sets the series number.
        /// </summary>
        /// <value>
        /// The series number.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryCatalog.SeriesNumber)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogSeriesNumber))]
        public string SeriesNumber { get; set; }

        /// <summary>
        /// Gets or sets the publication number.
        /// </summary>
        /// <value>
        /// The publication number.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryCatalog.PublicationNumber)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogPublicationNumber))]
        public string PublicationNumber { get; set; }

        /// <summary>
        /// Gets or sets the issue year.
        /// </summary>
        /// <value>
        /// The issue year.
        /// </value>
        [InputValidation]
        [StringLength(LibraryCatalog.IssueYear, MinimumLength = LibraryCatalog.IssueYear, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = "LibraryCatalogIssueYearValidationMessage")]
        [RegularExpression(NumericRegex.Digit, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.ValidationOnlyNumericValueAllowedMessage))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogIssueYear))]
        public string IssueYear { get; set; }
        
        /// <summary>
        /// Gets or sets the other publisher.
        /// </summary>
        /// <value>
        /// The other publisher.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryCatalog.OtherPublisher)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogOtherPublisher))]
        public string OtherPublisher { get; set; }

        /// <summary>
        /// Gets or sets the place of publication.
        /// </summary>
        /// <value>
        /// The place of publication.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryCatalog.PlaceOfPublication)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogPlaceOfPublication))]
        public string PlaceOfPublication { get; set; }

        /// <summary>
        /// Gets or sets the number of pages.
        /// </summary>
        /// <value>
        /// The number of pages.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryCatalog.NumberOfPages)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogNumberOfPages))]
        public string NumberOfPages { get; set; }

        /// <summary>
        /// Gets or sets the language.
        /// </summary>
        /// <value>
        /// The language.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryCatalog.Language)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogLanguage))]
        public string Language { get; set; }

        /// <summary>
        /// Gets or sets the annotation.
        /// </summary>
        /// <value>
        /// The annotation.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryCatalog.Annotation)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogAnnotation))]
        public string Annotation { get; set; }

        /// <summary>
        /// Gets the keywords.
        /// </summary>
        /// <value>
        /// The keywords.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogKeyword))]
        public ICollection<string> Keywords { get; set; }

        /// <summary>
        /// Gets the library catalog urls.
        /// </summary>
        /// <value>
        /// The library catalog urls.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.WebsiteText))]
        public ICollection<LibraryCatalogUrlViewModel> LibraryCatalogUrls { get; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is save cover image.
        /// </summary>
        /// <value>
        /// True if save cover image; otherwise, False.
        /// </value>
        public bool IsLibraryBookCoverImage { get; set; }

        /// <summary>
        /// Gets or sets the topics.
        /// </summary>
        /// <value>
        /// The topics.
        /// </value>
        public ICollection<string> TopicList { get; private set; }

        /// <summary>
        /// Gets or sets the law area list.
        /// </summary>
        /// <value>
        /// The law area list.
        /// </value>
        public ICollection<string> LawAreaList { get; private set; }

        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is document file uploaded.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is document file uploaded; otherwise, <c>false</c>.
        /// </value>
        public bool IsDocumentFileUploaded { get; set; }

        /// <summary>
        /// Gets or sets the file operation.
        /// </summary>
        /// <value>
        /// The file operation.
        /// </value>
        public string FileOperation { get; set; }

        /// <summary>
        /// Gets or sets the cover image operation.
        /// </summary>
        /// <value>
        /// The cover image operation.
        /// </value>
        public string CoverImageOperation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is cover image uploaded.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is cover image uploaded; otherwise, <c>false</c>.
        /// </value>
        public bool IsCoverImageUploaded { get; set; }

        /// <summary>
        /// Gets or sets the PDF document URL.
        /// </summary>
        /// <value>
        /// The PDF document URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string PdfDocumentUrl { get; set; }

        #endregion
    }
}