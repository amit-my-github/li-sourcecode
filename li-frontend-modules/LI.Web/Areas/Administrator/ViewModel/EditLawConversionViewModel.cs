using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Edit law conversion view model class
    /// </summary>
    public class EditLawConversionViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="EditLawConversionViewModel"/> class.
        /// </summary>
        public EditLawConversionViewModel()
        {
            FromSearchNumber = string.Empty;
            ToSearchNumber = string.Empty;
            FromLawName = string.Empty;
            FromLabel = string.Empty;
            FromType = string.Empty;
            ToLawName = string.Empty;
            ToLabel = string.Empty;
            ToType = string.Empty;
            Subject = string.Empty;
            Comment = string.Empty;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets from search number.
        /// </summary>
        /// <value>
        /// From search number.
        /// </value>
        [Mandatory]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminLawConversionFromSearchNumber))]
        public string FromSearchNumber { get; set; }

        /// <summary>
        /// Gets or sets to search number.
        /// </summary>
        /// <value>
        /// To search number.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminLawConversionToSearchNumber))]
        public string ToSearchNumber { get; set; }

        /// <summary>
        /// Gets or sets from label.
        /// </summary>
        /// <value>
        /// From label.
        /// </value>
        [Mandatory]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminLawConversionFromLabel))]
        public string FromLabel { get; set; }

        /// <summary>
        /// Converts to label.
        /// </summary>
        /// <value>
        /// To label.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminLawConversionToLabel))]
        public string ToLabel { get; set; }

        /// <summary>
        /// Gets or sets the name of from law.
        /// </summary>
        /// <value>
        /// The name of from law.
        /// </value>
        [Mandatory]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminLawConversionFromLawName))]
        public string FromLawName { get; set; }

        /// <summary>
        /// Converts to law name.
        /// </summary>
        /// <value>
        /// The name of to law.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminLawConversionToLawName))]
        public string ToLawName { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets from type.
        /// </summary>
        /// <value>
        /// From type.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminLawConversionFromType))]
        public string FromType { get; set; }

        /// <summary>
        /// Converts to type.
        /// </summary>
        /// <value>
        /// To type.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminLawConversionToType))]
        public string ToType { get; set; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LawConversionTableSubject))]
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the comment.
        /// </summary>
        /// <value>
        /// The comment.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LawConversionTableComment))]
        public string Comment { get; set; }

        #endregion
    }
}