using LI.Core.Database.Tables;
using LI.Resources.Localization;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel.Content
{
    /// <summary>
    /// Internal content view model
    /// </summary>
    public class InternalContentViewModel
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="InternalContentViewModel"/> class.
        /// </summary>
        public InternalContentViewModel()
        {
            Authors = new List<string>();
            LawAreas = new List<string>();
            Keywords = new List<string>();
            LawAreaOptions = new List<string>();
            DocumentRelationOptions = new List<SelectListItem>();
            LawOptions = new List<string>();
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
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        //[Mandatory]
        [InputValidation]
        [Mandatory]
        [MaximumLength(InternalContent.Title)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Title))]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        [InputValidation]
        [MaximumLength(InternalContent.DocumentType)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.InternalContentType))]
        public string DocumentType { get; set; }
        
        /// <summary>
        /// Gets or sets the category.
        /// </summary>
        /// <value>
        /// The category.
        /// </value>
        [MaximumLength(InternalContent.Topic)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.InternalContentSubtype))]
        public string Topic { get; set; }

        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        [InputValidation]
        [MaximumLength(InternalContent.PublicationDate)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.PublicationDate))]
        public string PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the enactment date.
        /// </summary>
        /// <value>
        /// The enactment date.
        /// </value>
        [InputValidation]
        [MaximumLength(InternalContent.EnactmentDate)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminInternalContentEnactment))]
        public string EnactmentDate { get; set; }

        /// <summary>
        /// Gets or sets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AuthorOptionalPluralForm))]
        public ICollection<string> Authors { get; set; }

        /// <summary>
        /// Gets or sets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LawAreaOptionalPluralForm))]
        public ICollection<string> LawAreas { get; set; }

        /// <summary>
        /// Gets or sets the law area options.
        /// </summary>
        /// <value>
        /// The law area options.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<string> LawAreaOptions { get; set; }

        /// <summary>
        /// Gets the keywords.
        /// </summary>
        /// <value>
        /// The keywords.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.KeywordOptionalPluralForm))]
        public ICollection<string> Keywords { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        [AllowHtml]
        [Mandatory]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Text))]
        public string Summary { get; set; }
        
        /// <summary>
        /// Gets or sets the type of the relation.
        /// </summary>
        /// <value>
        /// The type of the relation.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.DocumentRelation))]
        public string RelationType { get; set; }

        /// <summary>
        /// Gets the document relation options.
        /// </summary>
        /// <value>
        /// The document relation options.
        /// </value>
        public ICollection<SelectListItem> DocumentRelationOptions { get; private set; }

        /// <summary>
        /// Gets or sets the name of the law.
        /// </summary>
        /// <value>
        /// The name of the law.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Law))]
        [MaximumLength(InternalContent.Law)]
        public string LawName { get; set; }

        /// <summary>
        /// Gets the law options.
        /// </summary>
        /// <value>
        /// The law options.
        /// </value>
        public ICollection<string> LawOptions { get; private set; }

        /// <summary>
        /// Gets or sets the ecli.
        /// </summary>
        /// <value>
        /// The ecli.
        /// </value>
        [InputValidation]
        [MaximumLength(InternalContent.SearchNumber)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Ecli))]
        public string SearchNumber { get; set; }

        /// <summary>
        /// Gets or sets the issuing institution.
        /// </summary>
        /// <value>
        /// The issuing institution.
        /// </value>
        [InputValidation]
        [MaximumLength(InternalContent.Institution)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Institution))]
        public string Institution { get; set; }

        /// <summary>
        /// Gets or sets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>        
        [FileTypes("pdf,docx", nameof(TextResources.AllowedInternalContentFiles))]
        [FileSize(52428800, TextResourceKeys.InternalContentMaxSizeFileUploadMessage)]
        public HttpPostedFileBase Document { get; set; }

        /// <summary>
        /// Gets or sets the file operation.
        /// </summary>
        /// <value>
        /// The file operation.
        /// </value>
        public string FileOperation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is file uploaded.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is file uploaded; otherwise, <c>false</c>.
        /// </value>
        public bool IsFileUploaded { get; set; }

        /// <summary>
        /// Gets or sets the name of the uploaded file.
        /// </summary>
        /// <value>
        /// The name of the uploaded file.
        /// </value>
        public string UploadedFileName { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }
        
        /// <summary>
        /// Gets or sets the language.
        /// </summary>
        /// <value>
        /// The language.
        /// </value>
        [InputValidation]
        [MaximumLength(InternalContent.Language)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Language))]
        public string Language { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is open PDF document.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is open PDF document; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.DocumentOpenOption))]
        public bool IsOpenPdfDocument { get; set; }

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